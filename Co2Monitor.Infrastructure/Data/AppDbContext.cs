using Co2Monitor.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Co2Monitor.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Co2Measurement> Measurements => Set<Co2Measurement>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Room>(e =>
        {
            e.Property(r => r.Name).IsRequired().HasMaxLength(100);
            e.Property(r => r.Description).HasMaxLength(300);
            e.HasData(
                new Room { Id = 1, Name = "Клас 101", Description = "Навчальна аудиторія" },
                new Room { Id = 2, Name = "Офіс", Description = "Open space", VentilateThresholdPpm = 800, DangerThresholdPpm = 1500 });
        });

        b.Entity<Co2Measurement>(e =>
        {
            e.Property(m => m.Recommendation).IsRequired().HasMaxLength(200);
            e.HasOne(m => m.Room).WithMany(r => r.Measurements)
             .HasForeignKey(m => m.RoomId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(m => m.MeasuredAt);
        });
    }
}