using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace RevTrace.Api.Models;

[Owned]
public class TripDataframe
{
    [Required] public Guid TripId { get; set; }
    
    [Required] public DateTime TimeStamp { get; set; }

    public short? Speed { get; set; } = null;

    public int? Rpm { get; set; } = null;

    public short? CoolantTemp { get; set; } = null;

    public Point? Coordinates { get; set; } = null;
    
    //Navigation property
    [JsonIgnore] public Trip Trip { get; set; } =  null!;
}