using System.ComponentModel.DataAnnotations;
using RevTrace.Shared.Vehicle;

namespace RevTrace.Api.Models;



public class Vehicle
{
    public Guid VehicleId { get; private set;} =  Guid.NewGuid();

    [MaxLength(50)]
    public string Name { get; set; } = "";
    
    public VehicleTypes Type { get; set; } = VehicleTypes.Car;
    
    [MaxLength(25)] public string Make { get; set; } = "";
    
    [MaxLength(25)] public string Model { get; set; } = "";
    
    public int Year { get; set; } = DateTime.Now.Year;
    
    [StringLength(17)]
    public string Vin { get; set; } = "";
    
    public DateTime CreatedAt { get; private set;} = DateTime.UtcNow;
    
    //Navigation property
    public ICollection<Trip> Trips { get; set;} = new List<Trip>();
}