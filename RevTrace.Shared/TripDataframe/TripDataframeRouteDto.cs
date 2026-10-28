using System.ComponentModel.DataAnnotations;
namespace RevTrace.Shared.TripDataframe;

public class TripDataframeRouteDto
{
    [Required] public DateTime TimeStamp { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }
}