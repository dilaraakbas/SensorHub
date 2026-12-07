using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SensorHub.Domain.Users;

namespace SensorHub.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure (EntityTypeBuilder<User> builder)
    {
        builder.Property(u=>u.Role).HasMaxLength(32);
        builder.Property(u=>u.PasswordHash).HasMaxLength(256);
        builder.Property(u=>u.Email).HasMaxLength(256);
        builder.HasIndex(u=>u.Email).IsUnique();
    }
}