using SensorHub.Domain.Devices;

namespace SensorHub.Application.Devices;

public class DeviceService
{
    private readonly IDeviceRepository _devices;

    public DeviceService(IDeviceRepository devices)
    {
        _devices = devices;
    }
    public async Task<Device> CreateAsync(Guid userId, string name, string type)
    {
        var device = new Device(userId, name, type);
        await _devices.AddAsync(device);
        return device;
    }
    public async Task<List<Device>> GetByUserIdAsync(Guid userId)
    {
        return await _devices.GetByUserIdAsync(userId);
    }
}