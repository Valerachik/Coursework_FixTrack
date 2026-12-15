using FixTrack.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FixTrack.Web.Data;

public class FixTrackDbContext : DbContext
{
    public FixTrackDbContext(DbContextOptions<FixTrackDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<Technician> Technicians => Set<Technician>();
    public DbSet<SparePart> SpareParts => Set<SparePart>();
    public DbSet<RepairOrder> RepairOrders => Set<RepairOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RepairOrder>()
            .HasIndex(r => r.TrackingCode)
            .IsUnique();

        modelBuilder.Entity<SparePart>()
            .HasIndex(s => s.Sku)
            .IsUnique();

        modelBuilder.Entity<RepairOrder>()
            .HasOne(r => r.Customer)
            .WithMany(c => c.RepairOrders)
            .HasForeignKey(r => r.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairOrder>()
            .HasOne(r => r.Device)
            .WithMany(d => d.RepairOrders)
            .HasForeignKey(r => r.DeviceId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RepairOrder>()
            .HasOne(r => r.Technician)
            .WithMany(t => t.RepairOrders)
            .HasForeignKey(r => r.TechnicianId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<RepairOrder>()
            .HasOne(r => r.SparePart)
            .WithMany(s => s.RepairOrders)
            .HasForeignKey(r => r.SparePartId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
