using SensorHub.Application.Security;
using SensorHub.Domain.Users;

namespace SensorHub.UnitTests.Fakes;

public class FakeTokenService : ITokenService
{
    public string CreateToken(User user)
    {
        return "token-for-" + user.Email;
    }
}