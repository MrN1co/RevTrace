using Microsoft.EntityFrameworkCore;
using RevTrace.Api.Data;
using RevTrace.Api.Models;
using RevTrace.Shared.Vehicle;

namespace RevTrace.Api.Services;

public class VehicleService(TraceContext context)
{
    public async Task<List<VehicleListDto>> GetAll()
    {
        return await context.Vehicles.
            OrderByDescending(t => t.CreatedAt)
            .AsNoTracking()
            .Select(v => new VehicleListDto
            {
                VehicleId = v.VehicleId,
                Name = v.Name,
                Type = v.Type,
                Make = v.Make,
                Model = v.Model,
                Year = v.Year
            })
            .ToListAsync();
    }

    public async Task<VehicleDetailsDto?> GetById(Guid id)
    {
        var vehicle = await context.Vehicles.
            AsNoTracking()
            .FirstOrDefaultAsync(v => v.VehicleId == id);

        if (vehicle == null)
        {
            return null;
        }

        return new VehicleDetailsDto
        {
            VehicleId = vehicle.VehicleId,
            Name = vehicle.Name,
            Type = vehicle.Type,
            Make = vehicle.Make,
            Model = vehicle.Model,
            Year = vehicle.Year,
            Vin = vehicle.Vin,
            CreatedAt = vehicle.CreatedAt
        };
    }

    public VehicleListDto Create(VehicleCreateDto vehicle)
    {
        var newVehicle = new Vehicle
        {
            Name = vehicle.Name,
            Type = vehicle.Type,
            Make = vehicle.Make,
            Model = vehicle.Model,
            Year = vehicle.Year,
            Vin = vehicle.Vin
        };

        context.Vehicles.Add(newVehicle);
        context.SaveChanges();
        
        return new VehicleListDto
        {
            VehicleId = newVehicle.VehicleId,
            Name = newVehicle.Name,
            Type = vehicle.Type,
            Make = vehicle.Make,
            Model = vehicle.Model,
            Year = vehicle.Year
        };
    }

    public async Task<bool> DeleteById(Guid id)
    {
        var vehicleToDelete = await context.Vehicles.FindAsync(id);
        
        if (vehicleToDelete == null)
            return false;
        
        context.Remove(vehicleToDelete);
        return await context.SaveChangesAsync() > 0;
    }

    public async Task<VehicleDetailsDto?> UpdateById(VehicleCreateDto dto)
    {
        var vehicleToUpdate = await context.Vehicles.FindAsync(dto.VehicleId);

        if (vehicleToUpdate == null)
        {
            return null;
        }
        
        vehicleToUpdate.Name = dto.Name;
        vehicleToUpdate.Type = dto.Type;
        vehicleToUpdate.Make = dto.Make;
        vehicleToUpdate.Model =  dto.Model;
        vehicleToUpdate.Year = dto.Year;
        vehicleToUpdate.Vin = dto.Vin;

        await context.SaveChangesAsync();

        return new VehicleDetailsDto
        {
            VehicleId = vehicleToUpdate.VehicleId,
            Name = vehicleToUpdate.Name,
            Type = vehicleToUpdate.Type,
            Make = vehicleToUpdate.Make,
            Model = vehicleToUpdate.Model,
            Year = vehicleToUpdate.Year,
            Vin = vehicleToUpdate.Vin,
            CreatedAt = vehicleToUpdate.CreatedAt
        };
    }
    
}