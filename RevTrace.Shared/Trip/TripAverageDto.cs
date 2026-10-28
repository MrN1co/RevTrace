namespace RevTrace.Shared.Trip;

public class TripAverageDto
{
    public Guid TripId { get; set; }
    public int AverageSpeed { get; set; }
    public int AverageRpm { get; set; }
    public TimeSpan? Duration { get; set; }
}