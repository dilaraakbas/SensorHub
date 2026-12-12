
namespace SensorHub.Domain.Devices;

public class Device
{
    public Device(Guid userId, string name, string type )
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Name = name;
        Type = type;
        CreatedAtUtc = DateTime.UtcNow;
    }
    public Guid Id {get; private set;}
    public Guid UserId {get; private set;}
    public string Name {get; private set;}
    public string Type {get; private set;}
    public DateTime CreatedAtUtc {get; private set;}

}