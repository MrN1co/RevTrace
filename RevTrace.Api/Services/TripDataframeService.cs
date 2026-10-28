using Microsoft.EntityFrameworkCore;
using RevTrace.Api.Data;
using RevTrace.Api.Models;
using RevTrace.Shared.TripDataframe;

namespace RevTrace.Api.Services;

public class TripDataframeService(TraceContext context)
{
    public async Task<List<TripDataframeDto>?> GetTripDataframes(Guid tripId)
    {
        var doesTripExist = await context.Trips.FindAsync(tripId) != null;

        if (!doesTripExist)
            return null;

        var dataframes = await context.TripDataframes.
            Where(df => df.TripId == tripId)
            .Select(df => new TripDataframeDto
            {
                TripId = df.TripId,
                TimeStamp = df.TimeStamp,
                Speed = df.Speed,
                Rpm = df.Rpm,
                CoolantTemp = df.CoolantTemp
            })
            .OrderBy(df => df.TimeStamp)
            .AsNoTracking()
            .ToListAsync();

        return dataframes;
    }

    public async Task<List<TripDataframeRouteDto>?> GetTripRouteDataframes(Guid tripId)
    {
        var doesTripExist = await context.Trips.FindAsync(tripId) != null;

        if (!doesTripExist)
            return null;

        var dataframes = await context.TripDataframes.
            Where(df => df.TripId == tripId)
            .Select(df => new TripDataframeRouteDto
            {
                TimeStamp = df.TimeStamp,
                Latitude = df.Coordinates == null ? null : df.Coordinates.Y,
                Longitude = df.Coordinates == null ? null : df.Coordinates.X
            })
            .OrderBy(df => df.TimeStamp)
            .AsNoTracking()
            .ToListAsync();

        return dataframes;
    }

    public async Task<List<TripDataframeDto>?> AddDataframeBatch(List<TripDataframeDto> dataframes)
    {
        if (dataframes == null || dataframes.Count == 0)
            return null;

        var tripId = dataframes[0].TripId;
        var trip = await context.Trips.FindAsync(tripId);
        if (trip == null)
            return null;

        var dataframeEntities = dataframes.Select(df => new TripDataframe
        {
            TripId = df.TripId,
            TimeStamp = df.TimeStamp,
            Speed = df.Speed,
            Rpm = df.Rpm,
            CoolantTemp = df.CoolantTemp
        }).ToList();

        context.TripDataframes.AddRange(dataframeEntities);
        await context.SaveChangesAsync();

        return dataframeEntities.Select(df => new TripDataframeDto
        {
            TripId = df.TripId,
            TimeStamp = df.TimeStamp,
            Speed = df.Speed,
            Rpm = df.Rpm,
            CoolantTemp = df.CoolantTemp
        }).ToList();
    }

    public async Task<bool> DeleteDataframe(Guid tripId, DateTime timeStamp)
    {
        var dataframeToDelete = await context.TripDataframes
            .FirstOrDefaultAsync(df => df.TripId == tripId && df.TimeStamp == timeStamp);

        if (dataframeToDelete == null)
        {
            return false;
        }

        context.TripDataframes.Remove(dataframeToDelete);
        return await context.SaveChangesAsync() > 0;
    }
}