using System.Globalization;

namespace Vafadar.Dastan.Web.Site;

/// <summary>
/// The answer to "is the site alive?" (docs/operations.md): an address for whoever runs the site – a container,
/// a proxy, a monitor – and the question itself, for a container that has no tool to ask with. The answer says
/// that the process answers and that the collection was read, which the site does before it answers anything;
/// it says nothing about the collection and nothing about a visitor.
/// </summary>
public static class SiteHealth
{
    /// <summary>The address of the answer. It has no language: nobody reads it.</summary>
    public const string Address = "/health";

    /// <summary>The answer of a site that is alive.</summary>
    public const string Alive = "ok";

    /// <summary>Adds the address to the site.</summary>
    public static IEndpointRouteBuilder MapSiteHealth(this IEndpointRouteBuilder endpoints)
    {
        ArgumentNullException.ThrowIfNull(endpoints);
        endpoints.MapGet(Address, (HttpContext context) =>
        {
            // Asked again every time, and never a page of the site for a search engine.
            context.Response.Headers.CacheControl = "no-store";
            context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
            return Results.Text(Alive, "text/plain");
        });

        // Ready (review of 2026-11-28, prompt 04): whether what a visitor writes – an account, a relationship, a
        // photograph – can be kept now. The public pages do not depend on it: the collections are in memory from the
        // start, and a site whose database is away still serves them, so a proxy keeps sending readers to a site that
        // is alive and only an operator is told that writing is not possible. Mail is not part of it: a message waits
        // in the database and is sent later, and the operator asks `mail` for how many wait or were given up. The answer
        // is one word; why is not said to whoever asks.
        endpoints.MapGet(Ready, async (HttpContext context, Microsoft.Extensions.Options.IOptions<DastanOptions> options, CancellationToken cancel) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
            return await CanWrite(options.Value, cancel).ConfigureAwait(false)
                ? Results.Text(ReadyAnswer, "text/plain")
                : Results.Text(NotReadyAnswer, "text/plain", statusCode: StatusCodes.Status503ServiceUnavailable);
        });
        return endpoints;
    }

    /// <summary>The address of the answer to "can what visitors write be kept now?".</summary>
    public const string Ready = "/health/ready";

    /// <summary>The answer of a site that can keep what visitors write, or has nothing to keep.</summary>
    public const string ReadyAnswer = "ready";

    /// <summary>The answer of a site that cannot keep what visitors write now.</summary>
    public const string NotReadyAnswer = "not ready";

    // A site without accounts has nothing to keep. With them, the database answers within two seconds, and the folder
    // of the photographs, where there is one, is there.
    private static async Task<bool> CanWrite(DastanOptions options, CancellationToken cancel)
    {
        if (string.IsNullOrWhiteSpace(options.Database))
        {
            return true;
        }

        if (!string.IsNullOrWhiteSpace(options.Photos) && !Directory.Exists(options.Photos))
        {
            return false;
        }

        try
        {
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancel);
            limit.CancelAfter(TimeSpan.FromSeconds(2));
            await using var connection = new Npgsql.NpgsqlConnection(new Npgsql.NpgsqlConnectionStringBuilder(options.Database) { Timeout = 2 }.ConnectionString);
            await connection.OpenAsync(limit.Token).ConfigureAwait(false);
            await using var command = new Npgsql.NpgsqlCommand("select 1", connection);
            return await command.ExecuteScalarAsync(limit.Token).ConfigureAwait(false) is not null;
        }
        catch (Exception refused) when (refused is Npgsql.NpgsqlException or OperationCanceledException or TimeoutException or System.Net.Sockets.SocketException or InvalidOperationException)
        {
            return false;
        }
    }

    /// <summary>
    /// Asks the site of this machine whether it is alive: 0 when it answers as a site that is, 1 otherwise. The
    /// port is the one the site was told to listen on (<c>ASPNETCORE_HTTP_PORTS</c>), 8080 when nothing was said.
    /// </summary>
    public static async Task<int> Probe()
    {
        var port = Environment.GetEnvironmentVariable("ASPNETCORE_HTTP_PORTS")?.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).FirstOrDefault();
        var address = new Uri(string.Create(CultureInfo.InvariantCulture, $"http://127.0.0.1:{port ?? "8080"}{Address}"));
        try
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
            var answer = await client.GetStringAsync(address).ConfigureAwait(false);
            return answer == Alive ? 0 : 1;
        }
        catch (Exception refused) when (refused is HttpRequestException or TaskCanceledException)
        {
            return 1;
        }
    }
}
