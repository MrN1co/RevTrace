using System.ComponentModel.DataAnnotations;

namespace RevTrace.Shared.Trip;

public class TripListDto
{
    [Required] public Guid TripId { get; set; }
    [Required] public Guid VehicleId { get; set; }
    [MaxLength(50)] public string? Title { get; set; } = null;
    [Required] public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; } = null;
    [Range(0, int.MaxValue)]
    public int Distance { get; set; } = 0;
}