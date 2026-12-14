using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SensorHub.Application.Devices;

namespace SensorHub.Api.Controllers;

[ApiController]
[Route("api/devices")]
[Authorize]
public class DevicesController : ControllerBase
{
    private readonly DeviceService _deviceService;
    public DevicesController(DeviceService deviceService)
    {
        _deviceService = deviceService;
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateDeviceRequest request)
    {
        var userId = Guid.Parse(User.FindFirst("sub")!.Value);
        var device = await _deviceService.CreateAsync(userId, request.Name, request.Type);
        return Ok(device);
    }
    [HttpGet]
    public async Task<IActionResult> GetMine()
    {
        var userId = Guid.Parse(User.FindFirst("sub")!.Value);
        var devices = await _deviceService.GetByUserIdAsync(userId);
        return Ok(devices);
    }
}
    public record CreateDeviceRequest(string Name, string Type);