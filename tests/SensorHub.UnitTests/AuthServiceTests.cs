using SensorHub.Application.Users;
using SensorHub.Domain.Users;
using SensorHub.UnitTests.Fakes;

namespace SensorHub.UnitTests;

public class AuthServiceTests
{
    private readonly FakeUserRepository _users = new();
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _service = new AuthService(_users, new FakePasswordHasher(), new FakeTokenService());
    }

    [Fact]
    public async Task Register_WithNewEmail_SavesUser()
    {

        await _service.RegisterAsync("dilara@example.com", "Passw0rd123");

        Assert.Single(_users.Users);
        Assert.Equal("dilara@example.com", _users.Users[0].Email);
        Assert.Equal("hashed-Passw0rd123", _users.Users[0].PasswordHash);
    }
    [Fact]
    public async Task Register_WithExistingEmail_Throws()
    {
        await _service.RegisterAsync("dilara@example.com", "Passw0rd123");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.RegisterAsync("dilara@example.com", "Passw0rd123"));

    }
    [Fact]
    public async Task Login_WithCorrectPassword_ReturnsToken()
    {
        await _service.RegisterAsync("dilara@example.com", "Passw0rd123");

        var token = await _service.LoginAsync("dilara@example.com", "Passw0rd123");

        Assert.Equal("token-for-dilara@example.com", token);


    }
    
    [Fact]
    public async Task Login_WithWrongPassword_Throws()
    {
        await _service.RegisterAsync("dilara@example.com", "Passw0rd123");
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.RegisterAsync("dilara@example.com", "wrong"));
    }
    [Fact]
    public async Task Login_WithUnknownEmail_Throws()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.LoginAsync("dilra@example.com", "passwprd123"));
    }
}