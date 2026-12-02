using Microsoft.AspNetCore.DataProtection;
using Vafadar.Dastan.Data;
using Vafadar.Dastan.Store;
using Vafadar.Dastan.Studio.Components;
using Vafadar.Dastan.Studio.Site;
using Vafadar.Dastan.Studio.Site.Assistance;
using Vafadar.Web;

// Started with "--probe" the program is not the tool: it asks the tool of this machine whether it is alive and
// ends with the answer. A container has no other tool to ask with (docs/operations.md).
if (args is ["--probe"])
{
    return await StudioHealth.Probe();
}

var builder = WebApplication.CreateBuilder(args);

// Pages are rendered on the server for every request, without a connection that stays open and without a script,
// as the pages of the site are (ADR 0003).
builder.Services.AddRazorComponents();
builder.Services.AddLocalization();
builder.Services.AddHttpContextAccessor();

// The cookie of the forms is Secure when the editor came by https, as the other cookies of the tool are.
builder.Services.AddAntiforgery(options => options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest);

builder.Services.AddSiteLanguages("en", "fa");
builder.Services.Configure<SiteLanguageOptions>(options =>
{
    options.UnlocalizedPaths.Add("/preferences");
    options.UnlocalizedPaths.Add(StudioAccess.SignOutPath);
    options.UnlocalizedPaths.Add(StudioHealth.Address);
    options.UnlocalizedPaths.Add(PictureDrafts.Address);
});

builder.Services.Configure<StudioOptions>(builder.Configuration.GetSection("Studio"));

// A file an editor brings in (step 13.7) is as long as the longest video, and a little more for its form.
const long LongestRequest = MediaIntake.VideoLimit + (1024 * 1024);
builder.WebHost.ConfigureKestrel(server => server.Limits.MaxRequestBodySize = LongestRequest);
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(form => form.MultipartBodyLengthLimit = LongestRequest);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<StudioStore>();

// The store is opened for a request and closed with it: its database is one file, and nothing is held between
// two requests.
builder.Services.AddScoped<EditorialStore>(services => services.GetRequiredService<StudioStore>().Open());
builder.Services.AddScoped<Editor>();

// The assistance (D-125, ADR 0034): Claude and the pictures of OpenAI, with the keys the owner gives in the
// settings. A request is sent only when an editor asks for one; nothing it brings back is kept without them.
builder.Services.AddHttpClient(AssistantClient.OpenAiClient, client => client.Timeout = AssistantClient.Patience);
builder.Services.AddHttpClient(AssistantClient.AnthropicClientName, client => client.Timeout = AssistantClient.Patience);
builder.Services.AddSingleton<IAssistantClient, AssistantClient>();
builder.Services.AddSingleton<PictureDrafts>();
builder.Services.AddScoped<AssistantDesk>();

// With accounts the tool answers other machines and knows who an editor is (step 11.7); without them it stays
// on the machine it runs on.
var accounts = builder.Configuration.GetValue<bool>("Studio:Accounts");
if (accounts)
{
    builder.AddStudioAccounts();
}
else if (builder.Configuration["Studio:Keys"] is { Length: > 0 } keys)
{
    // The keys of the services of assistance are encrypted with these keys: named, they outlive the process.
    builder.Services.AddDataProtection().SetApplicationName("dastan-studio").PersistKeysToFileSystem(new DirectoryInfo(keys));
}

var app = builder.Build();

// The store is opened now, and brought to the form this program knows: a tool that cannot open its store stops
// with the reason instead of failing for the first page.
app.Services.GetRequiredService<StudioStore>();

if (accounts)
{
    // The tool knows who asks: it answers who signed in, and only over an encrypted connection.
    app.UseEncryptedOnly();
}
else
{
    // The tool shows what is not published and does not know who asks: it answers this machine and nobody else.
    app.UseOnlyThisMachine();
}

app.UseSecurityHeaders();
app.Use((context, next) =>
{
    // No page of the tool is for a search engine, and none is kept by a browser or a cache: what a page shows
    // is the store at the moment it was asked.
    context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
    context.Response.OnStarting(() =>
    {
        if (context.Response.ContentType?.StartsWith("text/html", StringComparison.OrdinalIgnoreCase) == true && context.Response.Headers.CacheControl.Count == 0)
        {
            context.Response.Headers.CacheControl = "no-store";
        }

        return Task.CompletedTask;
    });
    return next(context);
});

app.UseSiteLanguage();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
}

app.UseWhen(
    context => HttpMethods.IsGet(context.Request.Method) || HttpMethods.IsHead(context.Request.Method),
    pages => pages.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true));

app.UseRouting();
if (accounts)
{
    app.UseSignedInOnly();
}

app.UseAntiforgery();

app.MapStaticAssets();
app.MapThemePreference();
app.MapStudioHealth();
if (accounts)
{
    app.MapSignOut();
}

// A picture that was made waits here for the editor who asked for it, never for the site (D-125).
app.MapGet(PictureDrafts.Address + "/{name}", (string name, PictureDrafts drafts) =>
    drafts.FileOf(name) is { } file ? Results.File(file, "image/jpeg") : Results.NotFound());

app.MapRazorComponents<App>();

app.Run();
return 0;

/// <summary>The entry point of the tool of the editors; public so that tests can start it.</summary>
public partial class Program;
