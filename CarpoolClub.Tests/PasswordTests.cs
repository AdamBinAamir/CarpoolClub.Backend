using CarpoolClub.Application.Common.Security;
using CarpoolClub.Application.Users.Queries;
using CarpoolClub.Domain.Entities;

namespace CarpoolClub.Tests;

public class PasswordTests
{
    [Fact]
    public void Hashed_password_verifies_and_wrong_password_does_not()
    {
        var hash = PasswordHelper.Hash("correct-horse");

        Assert.NotEqual("correct-horse", hash);
        Assert.True(PasswordHelper.Verify(hash, "correct-horse", out var needsRehash));
        Assert.False(needsRehash);
        Assert.False(PasswordHelper.Verify(hash, "wrong", out _));
    }

    [Fact]
    public void Legacy_plain_text_password_verifies_and_asks_for_rehash()
    {
        Assert.True(PasswordHelper.Verify("plain-old", "plain-old", out var needsRehash));
        Assert.True(needsRehash);
        Assert.False(PasswordHelper.Verify("plain-old", "plain-older", out _));
    }

    [Fact]
    public async Task Login_upgrades_a_legacy_password_to_a_hash()
    {
        using var h = new RideTestHarness();
        var user = new User
        {
            UserName = "legacy",
            EmailAddress = "legacy@example.com",
            PhoneNumber = "+923001234567",
            Name = "Legacy",
            Password = "plain-old",
        };
        h.Db.Users.Add(user);
        await h.Db.SaveChangesAsync();

        var handler = new GetUserByLoginQueryHandler(h.UnitOfWork, h.Mapper);
        var result = await handler.Handle(new GetUserByLoginQuery
        {
            EmailAddress = "legacy@example.com",
            Password = "plain-old",
        }, default);

        Assert.NotNull(result);
        var stored = h.Db.Users.Single(u => u.EmailAddress == "legacy@example.com").Password;
        Assert.NotEqual("plain-old", stored);
        Assert.True(PasswordHelper.Verify(stored, "plain-old", out var needsRehash));
        Assert.False(needsRehash);
    }

    [Fact]
    public async Task Login_rejects_a_wrong_password()
    {
        using var h = new RideTestHarness();
        h.Db.Users.Add(new User
        {
            UserName = "u2",
            EmailAddress = "u2@example.com",
            PhoneNumber = "+923001234568",
            Name = "U2",
            Password = PasswordHelper.Hash("right"),
        });
        await h.Db.SaveChangesAsync();

        var handler = new GetUserByLoginQueryHandler(h.UnitOfWork, h.Mapper);
        var result = await handler.Handle(new GetUserByLoginQuery
        {
            EmailAddress = "u2@example.com",
            Password = "wrong",
        }, default);

        Assert.Null(result);
    }
}
