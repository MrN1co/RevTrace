using System.ComponentModel.DataAnnotations;
using NetTopologySuite.Geometries;

namespace RevTrace.Shared.Trip;

public class TripDetailsDto
{
    [Required] public Guid VehicleId { get; set; }
    [MaxLength(50)] public string? Title { get; set; }
    [Required] public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; } = null;
    public int Distance { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}