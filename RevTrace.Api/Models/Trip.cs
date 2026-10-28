using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;


namespace RevTrace.Api.Models;

public class Trip
{
    
    public Guid TripId { get; private set; } = Guid.NewGuid();

    [Required] public Guid VehicleId { get; set; }

    [MaxLength(50)] public string? Title { get; set; }

    [Required] public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }
    
    public TimeSpan? Duration { get; set; }

    public int Distance { get; set; }

    public Geometry? Route { get; set; }
    
    public int AverageSpeed { get; set; }
    
    public int AverageRpm { get; set; }
    
    public bool IsCompleted { get; set; }
    
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    
    //Navigation property
    [JsonIgnore] public ICollection<TripDataframe> Dataframes { get; set;} = new List<TripDataframe>();
}