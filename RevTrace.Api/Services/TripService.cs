using Microsoft.EntityFrameworkCore;
using RevTrace.Api.Data;
using RevTrace.Api.Models;
using RevTrace.Shared.Trip;

namespace RevTrace.Api.Services;

public class TripService(TraceContext context)
{
    public async Task<List<TripListDto>> GetTripListAsync(int page, int pageSize)
    {
        return await context.Trips.
            OrderByDescending(t => t.CreatedAt)
            .Skip(pageSize*(page-1))
            .Take(pageSize)
            .Select(t => new TripListDto
            {
                TripId = t.TripId,
                VehicleId = t.VehicleId,
                Title = t.Title,
                StartTime = t.StartTime,
                EndTime = t.EndTime,
                Distance = t.Distance,
            })
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<TripListDto>> GetVehicleTripListAsync(Guid vehicleId, int page, int pageSize)
    {
        return await context.Trips
            .Where(trip => trip.VehicleId == vehicleId && trip.EndTime != null)
            .OrderByDescending(trip => trip.StartTime)
            .Skip(pageSize * (page - 1))
            .Take(pageSize)
            .Select(trip => new TripListDto
            {
                TripId = trip.TripId,
                VehicleId = trip.VehicleId,
                Title = trip.Title,
                StartTime = trip.StartTime,
                EndTime = trip.EndTime,
                Distance = trip.Distance
            })
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<TripDetailsDto?> GetTripAsync(Guid tripId)
    {
        var trip = await context.Trips.AsNoTracking().FirstOrDefaultAsync(t => t.TripId == tripId);
        
        if (trip == null)
            return null;

        return new TripDetailsDto
        {
            VehicleId = trip.VehicleId,
            Title = trip.Title,
            StartTime = trip.StartTime,
            EndTime = trip.EndTime,
            Distance = trip.Distance,
            CreatedAt = trip.CreatedAt
        };
    }

    public TripListDto CreateTrip(TripCreateDto trip)
    {
        var newTrip = new Trip
        {
            VehicleId = trip.VehicleId,
            Title = trip.Title,
            StartTime = trip.StartTime,
        };

        context.Trips.Add(newTrip);
        context.SaveChanges();
        
        return new TripListDto
        {
            TripId = newTrip.TripId,
            VehicleId = newTrip.VehicleId,
            Title = newTrip.Title,
            StartTime = newTrip.StartTime,
            EndTime = newTrip.EndTime,
            Distance = newTrip.Distance
        };
    }

    public async Task<bool> DeleteTrip(Guid tripId)
    {
        var tripToRemove = await context.Trips.FindAsync(tripId);

        if (tripToRemove == null)
            return false;

        context.Remove(tripToRemove);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<TripListDto?> UpdateTrip(TripListDto trip)
    {
        var tripToUpdate = await context.Trips.FindAsync(trip.TripId);
        if (tripToUpdate == null)
            return null;
        
        tripToUpdate.Title = trip.Title;
        tripToUpdate.StartTime = trip.StartTime;
        tripToUpdate.EndTime = trip.EndTime;
        tripToUpdate.Distance = trip.Distance;
        await context.SaveChangesAsync();
        
        return new TripListDto
        {
            TripId = tripToUpdate.TripId,
            VehicleId = tripToUpdate.VehicleId,
            Title = tripToUpdate.Title,
            StartTime = tripToUpdate.StartTime,
            EndTime = tripToUpdate.EndTime,
            Distance = tripToUpdate.Distance
        };
    }

    public async Task<TripAverageDto?> CompleteTrip(Guid tripId)
    {
        var trip = await context.Trips.FindAsync(tripId);
        
        if (trip == null)
            return null;

        if (trip.Dataframes.Count == 0)
        {
            trip.IsCompleted = true;
            return null;
        }
        
        await ComputeTripSummaries(trip);
        trip.IsCompleted = true;

        return new TripAverageDto
        {
            TripId = trip.TripId,
            AverageSpeed = trip.AverageSpeed,
            AverageRpm = trip.AverageRpm,
            Duration = trip.Duration
        };
    }

    public async Task ComputeTripSummaries(Trip trip)
    {
        trip.AverageSpeed = trip.Dataframes.Aggregate(0, (current, tripDataframe) => (current + (tripDataframe.Speed ?? 0))/trip.Dataframes.Count);
        trip.AverageRpm = (int)(trip.Dataframes.Average(df => df.Rpm) ?? 0);
        trip.Duration = trip.EndTime - trip.StartTime;
        
        await context.SaveChangesAsync();
    }
}