using Vafadar.Dastan.Core.Personal;
using Vafadar.Dastan.Tests;

namespace Vafadar.Dastan.People.Tests;

/// <summary>
/// The publication of a photograph across the acts of everybody it concerns (ADR 0030): blocking never shows a
/// photograph to more people, an objection outlives the social acts of its owner, and an agreement belongs to
/// the one showing it was given to – also when the acts arrive at the same moment. Each act that arrives
/// together has a store and a connection of its own and is held where it has decided and not yet written.
/// </summary>
public sealed class PhotoPermissionTests : IDisposable
{
    private const string Password = "a long pass phrase";

    // How long an act waits at its place for the other one; with the lock the other never comes meanwhile.
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(2);

    private readonly string _folder = Path.Combine(Path.GetTempPath(), "dastan-people-" + Guid.NewGuid().ToString("N"));
    private readonly TestClock _clock = new(new DateTimeOffset(2026, 11, 29, 9, 0, 0, TimeSpan.Zero));
    private readonly string _database;
    private readonly string _mina;
    private readonly string _sara;
    private readonly string _dara;
    private int _number;

    public PhotoPermissionTests()
    {
        _database = TestDatabase.For(Path.Combine(_folder, "people.db"));
        using var store = Open();
        _mina = store.Register("Mina", Password).Session!.Id;
        _sara = store.Register("Sara", Password).Session!.Id;
        _dara = store.Register("Dara", Password).Session!.Id;
        Friends(store, _mina, _sara, "Sara");
    }

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    private PeopleStore Open() => PeopleStore.Open(_database, _clock);

    private static void Friends(PeopleStore store, string from, string to, string toName)
    {
        Assert.Equal("asked", store.Ask(from, toName, "friend"));
        Assert.True(store.Answer(to, store.Relationships(to).Single(relationship => relationship.Other.Id == from).Id, accept: true));
    }

    private string Photo(PeopleStore store, string owner, ScopeKind shown = ScopeKind.Public)
    {
        var id = $"photo{++_number:D4}";
        Assert.True(store.AddPhoto(owner, id, new PhotoFile($"{id}-file.jpg", "image/jpeg", 800, 600, 12345), "At the sea", null, shown));
        return id;
    }

    // Whether somebody who knows nobody (or nobody at all) sees the photograph, by every way to it.
    private static bool Public(PeopleStore store, string photo, string stranger) =>
        store.Photo(null, photo) is not null || store.Photo(stranger, photo) is not null;

    [Fact]
    public void Blocking_whoever_objected_does_not_show_the_photograph_to_everybody()
    {
        using var store = Open();
        var photo = Photo(store, _mina);
        Assert.True(store.ObjectToPhoto(_sara, photo));
        Assert.False(Public(store, photo, _dara));

        // The owner blocks who objected – the objection stands, and who objected does not see the owner's photograph.
        Assert.True(store.Block(_mina, _sara));
        Assert.False(Public(store, photo, _dara));
        Assert.Null(store.Photo(_sara, photo));

        // Taking the block back brings nothing back that ended, and takes nothing away that holds.
        Assert.True(store.Unblock(_mina, _sara));
        Assert.False(Public(store, photo, _dara));

        // Only the word of who objected lets the photograph go.
        Assert.True(store.WithdrawObjection(_sara, photo));
        Assert.True(Public(store, photo, _dara));
    }

    [Fact]
    public void Who_objected_blocking_the_owner_does_not_show_the_photograph_to_everybody()
    {
        using var store = Open();
        var photo = Photo(store, _mina);
        Assert.True(store.ObjectToPhoto(_sara, photo));

        Assert.True(store.Block(_sara, _mina));
        Assert.False(Public(store, photo, _dara));

        Assert.True(store.Unblock(_sara, _mina));
        Assert.False(Public(store, photo, _dara));
        Assert.NotNull(store.Photo(_sara, photo));
    }

    [Fact]
    public void Blocking_somebody_who_has_not_agreed_yet_keeps_the_photograph_held_back()
    {
        using var store = Open();
        var photo = Photo(store, _mina);
        Assert.True(store.TagPhoto(_mina, photo, _sara));
        Assert.False(Public(store, photo, _dara));

        Assert.True(store.Block(_mina, _sara));

        // Sara never said that everybody may see it: the photograph stays held back, and she does not see the owner's photograph.
        Assert.False(Public(store, photo, _dara));
        Assert.Null(store.Photo(_sara, photo));
        Assert.DoesNotContain(store.AskedForEverybody(_sara), asked => asked.Id == photo);

        // Her word is hers: once the block is taken back she can let it go.
        Assert.True(store.Unblock(_mina, _sara));
        Assert.True(store.AgreeToEverybody(_sara, photo, agree: true));
        Assert.True(Public(store, photo, _dara));
    }

    [Fact]
    public void Blocking_after_an_agreement_ends_the_tag_and_shows_the_photograph_to_nobody_new()
    {
        using var store = Open();
        var photo = Photo(store, _mina);
        Assert.True(store.TagPhoto(_mina, photo, _sara));
        Assert.True(store.AnswerTag(_sara, photo, approve: true));
        Assert.True(store.AgreeToEverybody(_sara, photo, agree: true));
        Assert.True(Public(store, photo, _dara));

        Assert.True(store.Block(_sara, _mina));

        // She had agreed; the photograph is as public as before, and it names her no more.
        Assert.True(Public(store, photo, _dara));
        Assert.Empty(store.Photo(null, photo)!.Tags);
    }

    [Fact]
    public void The_owner_cannot_take_an_objection_away_by_untagging_or_by_showing_it_to_fewer_people_and_back()
    {
        using var store = Open();
        var photo = Photo(store, _mina);
        Assert.True(store.ObjectToPhoto(_sara, photo));

        Assert.False(store.UntagPhoto(_mina, photo, _sara));
        Assert.True(store.SharePhoto(_mina, photo, ScopeKind.Private));
        Assert.True(store.SharePhoto(_mina, photo, ScopeKind.Public));
        Assert.False(Public(store, photo, _dara));
    }

    [Fact]
    public void An_agreement_given_to_one_showing_is_not_inherited_by_the_next_through_a_circle()
    {
        using var store = Open();
        var photo = Photo(store, _mina);
        Assert.True(store.TagPhoto(_mina, photo, _sara));
        Assert.True(store.AnswerTag(_sara, photo, approve: true));
        Assert.True(store.AgreeToEverybody(_sara, photo, agree: true));
        var circle = store.AddCircle(_mina, "Close")!.Value;
        Assert.True(store.SetCircle(_mina, circle, [_sara]));

        Assert.True(store.SharePhoto(_mina, photo, ScopeKind.Circle, circle));
        Assert.True(store.SharePhoto(_mina, photo, ScopeKind.Public));

        Assert.False(Public(store, photo, _dara));
        Assert.True(store.Photos(_mina).Single(shown => shown.Id == photo).Held);
    }

    /// <summary>
    /// Runs two acts with stores of their own; each waits at its place for the other until the time is over, and
    /// the second goes on only when the first is done. Returns whether they stood at their places together.
    /// </summary>
    private bool Both(string firstPlace, Action<PeopleStore> first, string secondPlace, Action<PeopleStore> second)
    {
        using var arrived = new CountdownEvent(2);
        using var firstDone = new ManualResetEventSlim();
        var together = 0;
        void Run(string place, Action<PeopleStore> act, bool last)
        {
            using var store = Open();
            var held = false;
            store.Reached = at =>
            {
                if (at == place && !held)
                {
                    held = true;
                    arrived.Signal();
                    if (arrived.Wait(Wait))
                    {
                        Interlocked.Increment(ref together);
                    }

                    if (last)
                    {
                        firstDone.Wait(Wait);
                    }
                }
            };
            act(store);
        }

        var one = Task.Run(() =>
        {
            try
            {
                Run(firstPlace, first, last: false);
            }
            finally
            {
                firstDone.Set();
            }
        });
        var other = Task.Run(() => Run(secondPlace, second, last: true));
        Task.WaitAll(one, other);
        return together == 2;
    }

    [Fact]
    public void An_agreement_that_arrives_with_a_change_to_private_does_not_hold_for_the_next_showing()
    {
        string photo;
        using (var store = Open())
        {
            photo = Photo(store, _mina);
            Assert.True(store.TagPhoto(_mina, photo, _sara));
            Assert.True(store.AnswerTag(_sara, photo, approve: true));
        }

        // The owner makes it private while Sara agrees to the public showing she saw; the agreement writes last.
        var together = Both(
            "share", store => store.SharePhoto(_mina, photo, ScopeKind.Private),
            "agree", store => store.AgreeToEverybody(_sara, photo, agree: true));

        Assert.False(together);
        using var after = Open();
        Assert.True(after.SharePhoto(_mina, photo, ScopeKind.Public));
        Assert.False(Public(after, photo, _dara));
    }

    [Fact]
    public void A_change_to_private_that_arrives_with_an_agreement_does_not_keep_it_for_the_next_showing()
    {
        string photo;
        using (var store = Open())
        {
            photo = Photo(store, _mina);
            Assert.True(store.TagPhoto(_mina, photo, _sara));
            Assert.True(store.AnswerTag(_sara, photo, approve: true));
        }

        // The other order: the agreement decides first, the change to private writes last.
        var together = Both(
            "agree", store => store.AgreeToEverybody(_sara, photo, agree: true),
            "share", store => store.SharePhoto(_mina, photo, ScopeKind.Private));

        Assert.False(together);
        using var after = Open();
        Assert.True(after.SharePhoto(_mina, photo, ScopeKind.Public));
        Assert.False(Public(after, photo, _dara));
    }

    [Fact]
    public void A_block_that_arrives_with_an_objection_leaves_the_objection_standing()
    {
        string photo;
        using (var store = Open())
        {
            photo = Photo(store, _mina);
        }

        var together = Both(
            "object", store => store.ObjectToPhoto(_sara, photo),
            "block", store => store.Block(_mina, _sara));

        Assert.False(together);
        using var after = Open();
        Assert.False(Public(after, photo, _dara));
    }
}
