using SensorHub.Application.Users;
using SensorHub.Domain.Users;

namespace SensorHub.UnitTests.Fakes;

public class FakeUserRepository : IUserRepository
{
    public List<User> Users { get; } = new();

    public Task<User?> GetByEmailAsync(string email)
    {
        var user = Users.FirstOrDefault(u=> u.Email == email);
        return Task.FromResult(user);
    }
    public Task<bool> EmailExistsAsync(string email)
    {
        var exists = Users.Any(u=> u.Email == email);
        return Task.FromResult(exists);
    }
    public Task AddAsync(User user)
    {
        Users.Add(user);
        return Task.CompletedTask;
    }
}