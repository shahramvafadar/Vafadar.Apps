using System.Diagnostics;
using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;
using Npgsql;
using Vafadar.Dastan.Core.Personal;
using Vafadar.Dastan.People;
using Vafadar.Dastan.Store;
using Vafadar.Dastan.Tests;

namespace Vafadar.Dastan.Web.Tests;

/// <summary>
/// The restore drill of the runbook (docs/operations.md, "Backup and restore"; prompt 04 of the review), run with the
/// runbook's own commands: pg_dump in the PostgreSQL container of the tests, tar for the folder of the photographs and
/// the keys, SHA-256 for every piece – into a database and a folder that did not exist before. Everything is made up
/// for the drill and removed afterwards. What it shows: accounts sign in and stay confirmed; relationships, circles,
/// trees and the audience of a photograph survive; an objection still holds a photograph back; the editors' draft,
/// the released revision and its text are the same; the keys open what they protected; and a missing or damaged
/// piece fails where it is noticed. It needs the container <c>test-postgres-1</c> of the Compose project <c>test</c>;
/// without it the drill is skipped, and said so, never passed.
/// </summary>
public sealed class RestoreDrillTests : IDisposable
{
    private const string Password = "a long pass phrase";
    private const string Container = "test-postgres-1";
    private static readonly DateOnly Today = new(2026, 11, 29);
    private static readonly string Pilot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "..", "..", "src", "Apps", "Dastan", "content", "samples", "shahnameh-pilot.json"));

    private readonly string _folder = Path.Combine(Path.GetTempPath(), "dastan-drill-" + Guid.NewGuid().ToString("N"));
    private readonly List<string> _made = [];

    public void Dispose()
    {
        NpgsqlConnection.ClearAllPools();
        foreach (var database in _made)
        {
            Admin($"DROP DATABASE IF EXISTS \"{database}\" WITH (FORCE)");
        }

        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    private static void Admin(string sql)
    {
        using var admin = new NpgsqlConnection(TestDatabase.Server);
        admin.Open();
        using var command = new NpgsqlCommand(sql, admin);
        command.ExecuteNonQuery();
    }

    // Runs a program; what it writes goes to a file, what it reads comes from one. Returns its exit code.
    private static int Run(string program, string arguments, string? output = null, string? input = null)
    {
        var start = new ProcessStartInfo(program, arguments)
        {
            RedirectStandardOutput = output is not null,
            RedirectStandardInput = input is not null,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        using var process = Process.Start(start)!;
        var copied = output is null ? Task.CompletedTask : Task.Run(() =>
        {
            using var file = File.Create(output);
            process.StandardOutput.BaseStream.CopyTo(file);
        });
        if (input is not null)
        {
            using var file = File.OpenRead(input);
            file.CopyTo(process.StandardInput.BaseStream);
            process.StandardInput.Close();
        }

        _ = process.StandardError.ReadToEnd();
        process.WaitForExit();
        copied.Wait();
        return process.ExitCode;
    }

    private static bool ContainerIsThere()
    {
        try
        {
            return Run("docker", $"exec {Container} pg_dump --version") == 0;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return false;
        }
    }

    private static string Sha(string file) => Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(file)));

    [Fact]
    public void A_backup_restores_into_a_fresh_database_and_folder_with_its_meaning_intact()
    {
        Assert.SkipUnless(ContainerIsThere(), $"The restore drill needs the container {Container} of the Compose project test; it was not run.");

        // --- What the site keeps: a database, the folder of the photographs, the folder of the keys. ---
        var source = TestDatabase.For(Path.Combine(_folder, "source", "people.db"));
        _made.Add(new NpgsqlConnectionStringBuilder(source).Database!);
        var files = Path.Combine(_folder, "source", "data");
        Directory.CreateDirectory(Path.Combine(files, "photos", "media"));
        Directory.CreateDirectory(Path.Combine(files, "keys"));

        string mina, sara, dara, tree, photo;
        long circle;
        var photoBytes = RandomNumberGenerator.GetBytes(4096);
        using (var people = PeopleStore.Open(source))
        {
            mina = people.Register("Mina", Password).Session!.Id;
            sara = people.Register("Sara", Password).Session!.Id;
            dara = people.Register("Dara", Password).Session!.Id;
            Assert.Equal("asked", people.Ask(mina, "Sara", "friend"));
            Assert.True(people.Answer(sara, people.Relationships(sara).Single().Id, accept: true));
            circle = people.AddCircle(mina, "Close")!.Value;
            Assert.True(people.SetCircle(mina, circle, [sara]));
            tree = people.AddTree(mina, "The Rad family")!;
            Assert.NotNull(people.AddPerson(mina, tree, "Grandmother Rad", null, null, deceased: true));
            photo = "drill0001";
            File.WriteAllBytes(Path.Combine(files, "photos", "media", "drill0001.jpg"), photoBytes);
            Assert.True(people.AddPhoto(mina, photo, new PhotoFile("drill0001.jpg", "image/jpeg", 64, 64, photoBytes.Length), "At the sea", null, ScopeKind.Public));
            Assert.True(people.ObjectToPhoto(dara, photo));
            Assert.Null(people.Photo(null, photo));
        }

        string released, collection;
        int draftStatements;
        using (var editors = EditorialStore.Open(source))
        {
            var imported = editors.Import(Pilot, "an editor");
            Assert.Empty(imported.Problems);
            collection = imported.CollectionId!;
            foreach (var statement in editors.Statements(collection))
            {
                editors.Review(collection, statement.Statement, ReviewAct.Reviewed, "a reviewer", Today, "Read for the drill.");
            }

            var published = editors.Publish(collection, Today, "an editor", "The drill.");
            Assert.Empty(published.Problems);
            Assert.Null(editors.Release(collection, published.Number, "an editor"));
            // What still waits for review – none here – must wait the same after the restore.
            draftStatements = editors.Statements(collection, waitingOnly: true).Length;
            released = editors.Revision(collection, published.Number)!.Json;
        }

        var keys = DataProtectionProvider.Create(new DirectoryInfo(Path.Combine(files, "keys")), builder => builder.SetApplicationName("dastan"));
        var sealedWord = keys.CreateProtector("drill").Protect("a word for the drill");

        // --- Backup, as the runbook says: the site is stopped (nothing writes here), then the database and the files. ---
        var backup = Path.Combine(_folder, "backup");
        Directory.CreateDirectory(backup);
        var dump = Path.Combine(backup, "dastan.dump");
        var archive = Path.Combine(backup, "dastan-files.tgz");
        NpgsqlConnection.ClearAllPools();
        Assert.Equal(0, Run("docker", $"exec {Container} pg_dump -U postgres -d {new NpgsqlConnectionStringBuilder(source).Database} -Fc", output: dump));
        Assert.Equal(0, Run("tar", $"-czf \"{archive}\" -C \"{files}\" photos keys"));
        var sums = new Dictionary<string, string> { [dump] = Sha(dump), [archive] = Sha(archive) };

        // --- Restore into what did not exist: a new database, a new folder. ---
        Assert.All(sums, sum => Assert.Equal(sum.Value, Sha(sum.Key)));
        var target = $"dastan_drill_{Guid.NewGuid():N}"[..40];
        _made.Add(target);
        Admin($"CREATE DATABASE \"{target}\" ENCODING 'UTF8' LC_COLLATE 'C' LC_CTYPE 'C' TEMPLATE template0");
        Assert.Equal(0, Run("docker", $"exec -i {Container} pg_restore -U postgres -d {target} --no-owner --exit-on-error", input: dump));
        var restoredFiles = Path.Combine(_folder, "restored", "data");
        Directory.CreateDirectory(restoredFiles);
        Assert.Equal(0, Run("tar", $"-xzf \"{archive}\" -C \"{restoredFiles}\""));
        var restored = new NpgsqlConnectionStringBuilder(source) { Database = target }.ConnectionString;

        // --- What it means afterwards. ---
        Assert.Empty(PeopleStore.Pending(restored));
        using (var people = PeopleStore.Open(restored))
        {
            Assert.Equal(SignInOutcome.SignedIn, people.Accounts.SignIn("Mina", Password).Outcome);
            Assert.Equal(SignInOutcome.Refused, people.Accounts.SignIn("Mina", "not the pass phrase").Outcome);
            Assert.Contains(people.Relationships(mina), relationship => relationship.Other.Id == sara && relationship.State == RelationshipState.Accepted);
            Assert.Equal([sara], people.Circles(mina).Single(found => found.Number == circle).Members.Select(member => member.Id));
            Assert.Contains(people.Trees(mina), found => found.Id == tree);
            Assert.Null(people.Tree(sara, tree));

            // The objection still holds the photograph back; its owner and who objected see it, a stranger does not.
            Assert.Null(people.Photo(null, photo));
            Assert.NotNull(people.Photo(mina, photo));
            Assert.NotNull(people.Photo(dara, photo));
            var file = people.Photo(mina, photo)!.File.Name;
            Assert.Equal(photoBytes, File.ReadAllBytes(Path.Combine(restoredFiles, "photos", "media", file)));
        }

        using (var editors = EditorialStore.Open(restored))
        {
            var id = collection;
            Assert.Equal(1, editors.Released(id));
            Assert.Equal(released, editors.Revision(id, 1)!.Json);
            Assert.Equal(draftStatements, editors.Statements(id, waitingOnly: true).Length);
        }

        var restoredKeys = DataProtectionProvider.Create(new DirectoryInfo(Path.Combine(restoredFiles, "keys")), builder => builder.SetApplicationName("dastan"));
        Assert.Equal("a word for the drill", restoredKeys.CreateProtector("drill").Unprotect(sealedWord));

        // --- A missing or damaged piece is noticed, not passed over. ---
        var withoutKeys = Path.Combine(_folder, "without-keys");
        Directory.CreateDirectory(withoutKeys);
        var empty = DataProtectionProvider.Create(new DirectoryInfo(withoutKeys), builder => builder.SetApplicationName("dastan"));
        Assert.Throws<CryptographicException>(() => empty.CreateProtector("drill").Unprotect(sealedWord));

        var damaged = Path.Combine(backup, "damaged.dump");
        var bytes = File.ReadAllBytes(dump);
        File.WriteAllBytes(damaged, bytes[..(bytes.Length / 2)]);
        Assert.NotEqual(sums[dump], Sha(damaged));
        var broken = $"dastan_drill_{Guid.NewGuid():N}"[..40];
        _made.Add(broken);
        Admin($"CREATE DATABASE \"{broken}\" ENCODING 'UTF8' LC_COLLATE 'C' LC_CTYPE 'C' TEMPLATE template0");
        Assert.NotEqual(0, Run("docker", $"exec -i {Container} pg_restore -U postgres -d {broken} --no-owner --exit-on-error", input: damaged));
    }
}
