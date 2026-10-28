namespace RevTrace.Shared.TripDataframe;

public class TripDataframeDto
{
    public Guid TripId { get; set; }
    
    public DateTime TimeStamp { get; set; }

    public short? Speed { get; set; } = null;

    public int? Rpm { get; set; } = null;

    public short? CoolantTemp { get; set; } = null;
}