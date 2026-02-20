using RevTrace.Api.Models;

namespace RevTrace.Api.Data;

public static class DbInitializer
{
    public static void Initialize(TraceContext context)
    {
        if (context.Vehicles.Any())
            return;

        var vehicles = new Vehicle[]
        {
            new Vehicle { Name = "Ninjette", Type = Vehicle.Types.Motorcycle, Make = "Kawasaki", Model = "Ninja 250R", Year = 2009 },
            new Vehicle { Name = "Dziadkowóz", Type = Vehicle.Types.Car, Make = "Toyota", Model = "Auris", Year = 2009 }
        };
        
        context.Vehicles.AddRange(vehicles);
        context.SaveChanges();

        var trip = new Trip
        {
            Title = "My first drive",
            StartTime = DateTime.Now,
            Distance = 5000,
            EndTime = DateTime.Now.AddHours(2),
            VehicleId = context.Vehicles.First(v => v.Name=="Ninjette").VehicleId
        };
        
        context.Trips.Add(trip);
        context.SaveChanges();
    }
}