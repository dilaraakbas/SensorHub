using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore;
using SensorHub.Domain.Devices;
using SensorHub.Domain.Users;
using SensorHub.Domain.Measurements;

namespace SensorHub.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        public DbSet<User> Users => Set<User>();
        public DbSet<Device> Devices => Set<Device>();
        public DbSet<Measurement> Measurements => Set<Measurement>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
        
    }
}