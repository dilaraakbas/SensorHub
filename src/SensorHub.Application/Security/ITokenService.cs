using SensorHub.Domain.Users;

namespace SensorHub.Application.Security;

public interface ITokenService
{
    string CreateToken(User user);
}