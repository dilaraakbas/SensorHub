using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SensorHub.Domain.Devices;
using SensorHub.Domain.Users;

namespace SensorHub.Infrastructure.Persistence.Configurations;

public class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.HasOne<User>()
        .WithMany()
        .HasForeignKey(d=>d.UserId)
        .OnDelete(DeleteBehavior.Cascade);
        builder.Property(d=>d.Name).HasMaxLength(100);
        builder.Property(d=>d.Type).HasMaxLength(50);
    }
}