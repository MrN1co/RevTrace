using RevTrace.Api.Models;
using RevTrace.Shared.Vehicle;

namespace RevTrace.Api.Data;

public static class DbInitializer
{
    public static void Initialize(TraceContext context)
    {
        if (context.Vehicles.Any())
            return;

        var vehicles = new Vehicle[]
        {
            new Vehicle { Name = "Ninjette", Type = VehicleTypes.Motorcycle, Make = "Kawasaki", Model = "Ninja 250R", Year = 2009 },
            new Vehicle { Name = "Dziadkowóz", Type = VehicleTypes.Car, Make = "Toyota", Model = "Auris", Year = 2009 }
        };
        
        context.Vehicles.AddRange(vehicles);
        context.SaveChanges();

        var startTime = DateTime.UtcNow;
        var trip = new Trip
        {
            Title = "My first drive",
            StartTime = startTime,
            Distance = 5000,
            EndTime = startTime.AddHours(2),
            VehicleId = context.Vehicles.First(v => v.Name=="Ninjette").VehicleId
        };
        
        context.Trips.Add(trip);
        context.SaveChanges();
    }
}