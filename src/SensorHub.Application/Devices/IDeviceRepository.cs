using SensorHub.Domain.Devices;

namespace SensorHub.Application.Devices;

public interface IDeviceRepository
{
    Task AddAsync(Device device);
    Task<List<Device>> GetByUserIdAsync(Guid userId);
    Task<Device?> GetByIdAsync (Guid id);
}