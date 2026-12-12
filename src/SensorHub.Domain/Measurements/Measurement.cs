namespace SensorHub.Domain.Measurements;

public class Measurement
{
    public Measurement(Guid deviceId, string metric, double value, DateTime measuredAtUtc)
    {
        Id = Guid.NewGuid();
        DeviceId = deviceId;
        Metric = metric;
        Value = value;
        MeasuredAtUtc = measuredAtUtc;
    }
    
    public Guid Id {get; private set;}
    public Guid DeviceId {get; private set;}
    public string Metric {get; private set;}
    public double Value {get; private set;}
    public DateTime MeasuredAtUtc {get; private set;}
}