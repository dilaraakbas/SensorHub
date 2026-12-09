using SensorHub.Application.Security;

namespace SensorHub.UnitTests.Fakes;

public class FakePasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        return "hashed-" + password;
    }

    public bool Verify(string password, string passwordHash)
    {
        if(passwordHash == "hashed-" + password)
        {
            return true;
        }
        return false;
    }
}