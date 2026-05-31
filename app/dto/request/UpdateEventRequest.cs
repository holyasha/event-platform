namespace event_platform.dto.request;

public class UpdateEventRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid VenueId { get; set; }
    public Guid OrganizerId { get; set; }
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public int TotalSeats { get; set; }
    public string Status { get; set; } = string.Empty;
}
