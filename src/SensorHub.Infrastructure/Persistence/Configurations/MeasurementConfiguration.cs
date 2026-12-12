using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SensorHub.Domain.Devices;
using SensorHub.Domain.Measurements;

namespace SensorHub.Infrastructure.Persistence.Configurations;

public class MeasurementConfiguration : IEntityTypeConfiguration<Measurement>
{
    public void Configure(EntityTypeBuilder<Measurement> builder)
    {
        builder.HasIndex(m=> new {m.DeviceId, m.MeasuredAtUtc});
        builder.Property(m=>m.Metric).HasMaxLength(50);
        builder.HasOne<Device>()
        .WithMany()
        .HasForeignKey(m=>m.DeviceId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}