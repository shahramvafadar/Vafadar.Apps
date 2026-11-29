using System.Net;
using Npgsql;
using Vafadar.Dastan.Tests;
using Vafadar.Dastan.Web.Site;

namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// Alive and ready are two answers (prompt 04 of the review): while the database of the accounts is away, the site
/// is still alive and still serves its public pages, and only "ready" says that what visitors write cannot be kept
/// now; when the database is back, ready says so again. The database is the test's own and is only renamed away and
/// back. A site without accounts has nothing to keep and is always ready.
/// </summary>
public sealed class ReadinessTests : IDisposable
{
    private readonly AccountsSite _site = new();

    public void Dispose() => _site.Dispose();

    // Renames the database of the site, closing what is connected to it.
    private static void Rename(string from, string to)
    {
        using var admin = new NpgsqlConnection(TestDatabase.Server);
        admin.Open();
        using (var close = new NpgsqlCommand($"SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname = '{from}' AND pid <> pg_backend_pid()", admin))
        {
            close.ExecuteNonQuery();
        }

        using var rename = new NpgsqlCommand($"ALTER DATABASE \"{from}\" RENAME TO \"{to}\"", admin);
        rename.ExecuteNonQuery();
    }

    [Fact]
    public async Task Without_its_database_the_site_is_alive_and_reads_but_is_not_ready_until_the_database_is_back()
    {
        var visitor = _site.Visitor();
        Assert.Equal(SiteHealth.ReadyAnswer, (await visitor.Get(SiteHealth.Ready)).Html);

        // A visitor who signed in before reads the public pages too while the database is away.
        var mina = _site.Visitor();
        await mina.Post("/preferences/account/register", "/en/account", ("name", "Mina"), ("age", "on"), ("terms", "on"), ("password", "a long pass phrase"), ("again", "a long pass phrase"), ("website", string.Empty), ("returnUrl", "/en/account"));
        Assert.Contains("/preferences/account/sign-out", (await mina.Get("/en/account")).Html, StringComparison.Ordinal);
        var name = new NpgsqlConnectionStringBuilder(TestDatabase.For(_site.File)).Database!;

        NpgsqlConnection.ClearAllPools();
        Rename(name, name + "_away");
        try
        {
            var ready = await visitor.Get(SiteHealth.Ready);
            Assert.Equal(HttpStatusCode.ServiceUnavailable, ready.Status);
            Assert.Equal(SiteHealth.NotReadyAnswer, ready.Html);
            Assert.Equal(SiteHealth.Alive, (await visitor.Get(SiteHealth.Address)).Html);
            Assert.Equal(HttpStatusCode.OK, (await visitor.Get("/en/story-rostam-sohrab")).Status);
            Assert.Equal(HttpStatusCode.OK, (await mina.Get("/en/story-rostam-sohrab")).Status);
        }
        finally
        {
            NpgsqlConnection.ClearAllPools();
            Rename(name + "_away", name);
        }

        Assert.Equal(SiteHealth.ReadyAnswer, (await visitor.Get(SiteHealth.Ready)).Html);

        // The sign-in was kept: with the database back, it holds again.
        Assert.Contains("/preferences/account/sign-out", (await mina.Get("/en/account")).Html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_site_without_accounts_is_ready()
    {
        using var site = new DemoSite();
        var answer = await site.Visitor().Get(SiteHealth.Ready);

        Assert.Equal(HttpStatusCode.OK, answer.Status);
        Assert.Equal(SiteHealth.ReadyAnswer, answer.Html);
        Assert.Equal("no-store", answer.Response.Headers.CacheControl!.ToString());
    }
}
