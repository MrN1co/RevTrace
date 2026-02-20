using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;


namespace RevTrace.Api.Models;

public class Trip
{
    
    public Guid TripId { get; } = Guid.NewGuid();

    [Required] public Guid VehicleId { get; set; }

    [MaxLength(50)] public string? Title { get; set; }

    [Required] public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public int Distance { get; set; } = 0;

    public Geometry? Route { get; set; } = null;

    public DateTime CreatedAt { get; } = DateTime.Now;
    
    //Navigation property
    [JsonIgnore] public ICollection<TripDataframe> Dataframes { get; } = new List<TripDataframe>();
}