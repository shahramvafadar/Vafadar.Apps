using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Vafadar.Dastan.Core;
using Vafadar.Dastan.Web.Components;
using Vafadar.Dastan.Web.Site;
using Vafadar.Web;

// Started with "--probe" the program is not the site: it asks the site of this machine whether it is alive and
// ends with the answer. A container has no other tool to ask with (docs/operations.md).
if (args is ["--probe"])
{
    return await SiteHealth.Probe();
}

var builder = WebApplication.CreateBuilder(args);

// Pages are rendered on the server for every request. No page keeps a connection open and none needs a script
// (ADR 0003), so nothing of one visitor can reach another.
builder.Services.AddRazorComponents();
builder.Services.AddLocalization();
builder.Services.AddHttpContextAccessor();
// The cookie of the forms is sent by https only wherever the visitor came by https, like every other cookie.
builder.Services.AddAntiforgery(options => options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest);

// English and Persian (Directory.Build.props: VafadarLanguages). The first language is used when nothing else decides.
builder.Services.AddSiteLanguages("en", "fa");
builder.Services.Configure<SiteLanguageOptions>(options =>
{
    options.UnlocalizedPaths.Add("/preferences");
    options.UnlocalizedPaths.Add(MediaAddress.Root);
    options.UnlocalizedPaths.Add(SiteHealth.Address);
    options.UnlocalizedPaths.Add(ReportDesk.Address);
    options.UnlocalizedPaths.Add(PhotoEndpoints.File);
    options.UnlocalizedPaths.Add("/signin-google");
    options.UnlocalizedPaths.Add("/signin-microsoft");
    options.UnlocalizedPaths.Add(PreviewPicture.Address);
    options.UnlocalizedPaths.Add(SearchEngineFiles.Robots);
    options.UnlocalizedPaths.Add(SearchEngineFiles.Sitemap);
});

builder.Services.Configure<DastanOptions>(builder.Configuration.GetSection("Dastan"));
builder.Services.Configure<OperatorOptions>(builder.Configuration.GetSection("Dastan:Operator"));
builder.Services.AddSingleton<DastanLibrary>();

// The collection of a request is the one its address names (step 14.10).
builder.Services.AddScoped(services => services.GetRequiredService<DastanLibrary>().Of(services.GetRequiredService<IHttpContextAccessor>().HttpContext!));
builder.Services.TryAddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ReportDesk>();
builder.Services.AddSingleton<ProposalDesk>();

// The accounts of the visitors (step 16.1): there are some only where the site was told its database.
builder.Services.AddVisitorAccounts(builder.Configuration);
builder.Services.AddSingleton<LegalTexts>();

// The mail of the site (ADR 0016) is sent by a service of its own, where the site was told a server for it
// and has the database the mail waits in. A site told a server and no address to send from does not start.
if (builder.Configuration["Dastan:Mail:Host"] is { Length: > 0 })
{
    var mail = builder.Configuration.GetSection("Dastan:Mail").Get<Vafadar.Dastan.Data.MailOptions>()!;
    if (!mail.CanSend)
    {
        throw new InvalidOperationException("Dastan:Mail:Host names a server for mail, and Dastan:Mail:From is no address to send from.");
    }

    if (string.IsNullOrWhiteSpace(builder.Configuration["Dastan:Database"]))
    {
        throw new InvalidOperationException("Mail waits in the database of the site before it is sent, and no database is named: set Dastan:Database.");
    }

    if (Vafadar.Dastan.Data.Delivery.Missing(builder.Configuration["Dastan:Database"]!) is { } missing)
    {
        throw new InvalidOperationException(missing);
    }

    builder.Services.AddSingleton<MailPump>();
    builder.Services.AddHostedService(services => services.GetRequiredService<MailPump>());
}
builder.Services.AddSingleton<NoticeDesk>();

// The language of a visitor is kept on the device when the visitor chose it, not whenever a page is opened
// (§ 25 TDDDG: only what the service a visitor asked for cannot do without).
builder.Services.Configure<SiteLanguageOptions>(options => options.RememberOnlyChoice = true);

// The keys of the forms outlive the process only where a folder for them is named (docs/operations.md).
if (builder.Configuration["Dastan:Keys"] is { Length: > 0 } keys)
{
    builder.Services.AddDataProtection().SetApplicationName("dastan").PersistKeysToFileSystem(new DirectoryInfo(keys));
}
builder.Services.AddScoped<Visitor>();

// Behind a proxy that holds the certificate, the site learns from the proxy how the visitor came – by https, and
// from which address. It believes only the proxies it was told to (docs/operations.md): what anybody else says
// about that is not heard. Told nothing, it believes nobody.
var proxies = builder.Configuration.GetSection("Dastan:TrustedProxies").Get<string[]>() ?? [];
if (proxies.Length > 0)
{
    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        foreach (var proxy in proxies)
        {
            if (proxy.Contains('/', StringComparison.Ordinal))
            {
                options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(proxy));
            }
            else
            {
                options.KnownProxies.Add(System.Net.IPAddress.Parse(proxy));
            }
        }
    });
}

var app = builder.Build();

// The collection is read now: a collection that cannot be used stops the app with the list of what is wrong,
// instead of failing for the first visitor.
var site = app.Services.GetRequiredService<DastanLibrary>();

// The store of the accounts is asked now too, whether it is of the form this program knows: a database that is
// behind stops the site before anybody is served. Asked by the first request instead (found on 2026-11-29), a
// database that was away at that moment failed every page – also the public ones, which need no database.
app.Services.GetRequiredService<AccountDesk>();

if (proxies.Length > 0)
{
    app.UseForwardedHeaders();
}

// Only what the site itself serves – and, for pictures alone, what the page made itself: the graph (ADR 0020)
// draws the picture it saves from a drawing it holds in memory ("blob:"), and the control behind it uses an
// empty picture written into its script ("data:"). Nothing of another host, for pictures either.
app.UseSecurityHeaders(headers => headers.ContentSecurityPolicy += "; img-src 'self' blob: data:");
app.UseFreshPages();
if (site.Audience != Audience.Public)
{
    // A demonstration is not for search engines: no answer of it is to be indexed or followed.
    app.Use((context, next) =>
    {
        context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
        return next(context);
    });
}
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

// The language comes first, so that the pages for "not found" and for an error are in the language of the address.
app.UseSiteLanguage();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
}

// An address that leads nowhere gets the page for "not found" in its language. Only for a visitor who asks for a
// page: a form that is refused answers with its status and nothing else.
app.UseWhen(
    context => HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method),
    pages => pages.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true));

// A form that is refused leads to a page that says so.
app.UseRefusedFormPage();

// Routes are matched after the language was taken out of the path.
app.UseRouting();
app.UseAuthentication();

// A public page may be kept by the device of who read it, for a time without a connection (D-064).
app.UseKeptOffline();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapThemePreference();
app.MapCalendarPreference();
app.MapReadingPreference();
app.MapMediaFiles();
app.MapSiteHealth();
app.MapSearchEngineFiles();
app.MapPreviewPicture();
app.MapDeviceStorage();
NoticeDesk.MapContentNotices(app);
app.MapVisitorReports();
app.MapSavedList();
app.MapVisitorAccounts();
app.MapPeople();
app.MapAffiliations();
app.MapProfileData();
app.MapGraphData();
app.MapTrees();
app.MapPhotos();
app.MapRazorComponents<App>();

await app.RunAsync();
return 0;

/// <summary>The entry point of the website; public so that tests can start the app.</summary>
public partial class Program;
