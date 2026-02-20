using System.ComponentModel.DataAnnotations;
namespace RevTrace.Shared.Trip;

public class TripCreateDto
{
    [Required] public Guid VehicleId { get; set; }
    [Required] public string? Title { get; set; }
    [Required] public DateTime StartTime { get; set; }
    
}