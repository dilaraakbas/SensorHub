using Microsoft.EntityFrameworkCore;
using SensorHub.Application.Devices;
using SensorHub.Domain.Devices;

namespace SensorHub.Infrastructure.Persistence.Repositories;

public class DeviceRepository : IDeviceRepository
{
    private readonly AppDbContext _db;
    public DeviceRepository(AppDbContext db)
    {
        _db = db;
    }
    public async Task AddAsync(Device device)
    {
        await _db.Devices.AddAsync(device);
        await _db.SaveChangesAsync();
    }
    public async Task<Device?> GetByIdAsync(Guid id)
    {
        return await _db.Devices.FirstOrDefaultAsync(d=>d.Id == id);

    }
    public async Task<List<Device>> GetByUserIdAsync(Guid userId)
    {
        return await _db.Devices.Where(d => d.UserId == userId).ToListAsync();
    }
}