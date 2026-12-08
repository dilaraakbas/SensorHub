using SensorHub.Application.Security;
using SensorHub.Domain.Users;

namespace SensorHub.Application.Users;

public class AuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _password;
    private readonly ITokenService _tokenService;
    public AuthService(IUserRepository users, IPasswordHasher password, ITokenService tokenService)
    {
        _users = users;
        _password = password;
        _tokenService = tokenService;
    }
    public async Task RegisterAsync(string email, string password)
    {
        if (await _users.EmailExistsAsync(email))
        {
            throw new InvalidOperationException("This email is already registered.");
        }
        var hash = _password.Hash(password);
        var user = new User(email, hash, "User");
        await _users.AddAsync(user);
    }
    public async Task<string> LoginAsync(string email, string password)
    {
        var user = await _users.GetByEmailAsync(email);
        if(user is null)
        {
            throw new InvalidOperationException("Invalid email or password. Try again.");
        }
        if(!_password.Verify(password, user.PasswordHash))
        {
            throw new InvalidOperationException("Invalid email or password. Try again.");
        }

        return _tokenService.CreateToken(user);
    }
}