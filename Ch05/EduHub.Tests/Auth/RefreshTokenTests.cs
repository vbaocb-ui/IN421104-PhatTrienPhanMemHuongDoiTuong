using EduHub.Application.Abstractions;
using EduHub.Application.Auth;
using EduHub.Tests.Support;
using Moq;
using Xunit;

namespace EduHub.Tests.Auth;

public class RefreshTokenTests
{
    private static (LoginCommandHandler Login, RefreshCommandHandler Refresh, InMemoryRefreshTokenStore Store, ManualClock Clock) CreateHandlers()
    {
        var account = TestAccounts.Member();
        var accounts = new Mock<IAccountRepository>();
        accounts.Setup(r => r.FindByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);
        accounts.Setup(r => r.FindByIdAsync(account.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        var hasher = new Mock<EduHub.Application.Auth.IPasswordHasher>();
        hasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(true);

        var tokens = new Mock<ITokenService>();
        tokens.Setup(t => t.ExpiresInSeconds).Returns(3600);
        tokens.Setup(t => t.RefreshTokenDays).Returns(7);
        tokens.Setup(t => t.GenerateAccessToken(It.IsAny<Account>())).Returns("jwt-token");

        var store = new InMemoryRefreshTokenStore();
        var clock = new ManualClock(new DateTimeOffset(2026, 10, 12, 8, 0, 0, TimeSpan.Zero));

        return (
            new LoginCommandHandler(accounts.Object, hasher.Object, tokens.Object, store, clock),
            new RefreshCommandHandler(accounts.Object, tokens.Object, store, clock),
            store,
            clock);
    }

    [Fact]
    public async Task Refresh_WithValidToken_ReturnsNewPairAndRevokesOld()
    {
        var (login, refresh, store, _) = CreateHandlers();
        var resultA = await login.HandleAsync(new LoginCommand("an@eduhub.local", "Secret123!"));

        var resultB = await refresh.HandleAsync(new RefreshCommand(resultA.RefreshToken));

        Assert.NotEqual(resultA.RefreshToken, resultB.RefreshToken);
        var storedA = await store.FindByHashAsync(RefreshTokens.Hash(resultA.RefreshToken));
        Assert.True(storedA!.IsRevoked);
    }

    [Fact]
    public async Task Refresh_ReusingOldToken_RevokesWholeSession()
    {
        var (login, refresh, _, _) = CreateHandlers();
        var resultA = await login.HandleAsync(new LoginCommand("an@eduhub.local", "Secret123!"));
        var resultB = await refresh.HandleAsync(new RefreshCommand(resultA.RefreshToken));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => refresh.HandleAsync(new RefreshCommand(resultA.RefreshToken)));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => refresh.HandleAsync(new RefreshCommand(resultB.RefreshToken)));
    }

    [Fact]
    public async Task Refresh_AfterExpiry_IsRejected()
    {
        var (login, refresh, _, clock) = CreateHandlers();
        var resultA = await login.HandleAsync(new LoginCommand("an@eduhub.local", "Secret123!"));

        clock.Advance(TimeSpan.FromDays(8));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => refresh.HandleAsync(new RefreshCommand(resultA.RefreshToken)));
    }
}
