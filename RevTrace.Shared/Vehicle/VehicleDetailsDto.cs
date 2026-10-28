using System.ComponentModel.DataAnnotations;

namespace RevTrace.Shared.Vehicle;

public class VehicleDetailsDto
{
    public Guid VehicleId { get; set; }

    public string Name { get; set; } = "";
    
    public VehicleTypes Type { get; set; } = VehicleTypes.Car;
    
    public string Make { get; set; } = "";
    
    public string Model { get; set; } = "";
    
    public int Year { get; set; } = DateTime.Now.Year;
    
    public string Vin { get; set; } = "";
    
    public DateTime CreatedAt { get; set;  } = DateTime.Now;
}