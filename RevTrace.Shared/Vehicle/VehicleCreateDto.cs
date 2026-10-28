using System.ComponentModel.DataAnnotations;

namespace RevTrace.Shared.Vehicle;

public class VehicleCreateDto
{
    [Required]
    public Guid VehicleId { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = "";
    
    public VehicleTypes Type { get; set; } = VehicleTypes.Car;
    
    [Required, StringLength(25)]
    public string Make { get; set; } = "";
    
    [Required, StringLength(25)]
    public string Model { get; set; } = "";
    
    [Range(1886, 9999)]
    public int Year { get; set; } = DateTime.Now.Year;

    [StringLength(17)]
    public string Vin { get; set; } = "";
}