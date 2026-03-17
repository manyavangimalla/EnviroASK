using EnviroAsk.API.Data;
using EnviroAsk.API.Models.DTOs;
using EnviroAsk.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace EnviroAsk.Tests.UnitTests;

public class AuthServiceTests
{
    private static EnviroAskDbContext CreateInMemoryDb()
    {
        var opts = new DbContextOptionsBuilder<EnviroAskDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new EnviroAskDbContext(opts);
    }

    private static IConfiguration CreateConfig()
    {
        var dict = new Dictionary<string, string?> { ["Jwt:Secret"] = "test-secret-at-least-32-characters-long" };
        return new ConfigurationBuilder().AddInMemoryCollection(dict!).Build();
    }

    [Fact]
    public async Task Register_NewUser_ReturnsAuthResponse()
    {
        await using var db = CreateInMemoryDb();
        var config = CreateConfig();
        var auth = new AuthService(db, config);

        var result = await auth.RegisterAsync(new RegisterRequest("a@b.com", "Pass123!", "Alice"), default);

        Assert.NotNull(result);
        Assert.NotEmpty(result.AccessToken);
        Assert.Equal("a@b.com", result.User.Email);
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsNull()
    {
        await using var db = CreateInMemoryDb();
        var config = CreateConfig();
        var auth = new AuthService(db, config);

        await auth.RegisterAsync(new RegisterRequest("a@b.com", "Pass1", "A"), default);
        var result = await auth.RegisterAsync(new RegisterRequest("a@b.com", "Pass2", "B"), default);

        Assert.Null(result);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsAuthResponse()
    {
        await using var db = CreateInMemoryDb();
        var config = CreateConfig();
        var auth = new AuthService(db, config);
        await auth.RegisterAsync(new RegisterRequest("a@b.com", "Pass123!", "Alice"), default);

        var result = await auth.LoginAsync(new LoginRequest("a@b.com", "Pass123!"), default);

        Assert.NotNull(result);
        Assert.Equal("a@b.com", result.User.Email);
    }

    [Fact]
    public async Task Login_InvalidPassword_ReturnsNull()
    {
        await using var db = CreateInMemoryDb();
        var config = CreateConfig();
        var auth = new AuthService(db, config);
        await auth.RegisterAsync(new RegisterRequest("a@b.com", "Pass123!", "Alice"), default);

        var result = await auth.LoginAsync(new LoginRequest("a@b.com", "Wrong"), default);

        Assert.Null(result);
    }
}
