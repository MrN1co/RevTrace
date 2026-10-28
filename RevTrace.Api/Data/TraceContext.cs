using Microsoft.EntityFrameworkCore;
using RevTrace.Api.Models;

namespace RevTrace.Api.Data;

public class TraceContext(DbContextOptions<TraceContext> options) : DbContext(options)
{
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<Trip> Trips { get; set; }
    public DbSet<TripDataframe> TripDataframes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Vehicle>().ToTable("Vehicle");
        modelBuilder.Entity<Vehicle>()
            .HasMany(vehicle => vehicle.Trips)
            .WithOne()
            .HasForeignKey(trip => trip.VehicleId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Trip>().ToTable("Trip");

        modelBuilder.Entity<TripDataframe>().ToTable("TripDataframe");
        modelBuilder.Entity<TripDataframe>()
            .HasKey(td => new { td.TripId, td.TimeStamp });
        modelBuilder.Entity<TripDataframe>()
            .HasOne(td => td.Trip)
            .WithMany(t => t.Dataframes)
            .HasForeignKey(td => td.TripId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}