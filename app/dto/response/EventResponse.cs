namespace event_platform.dto.response;

public class EventResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid VenueId { get; set; }
    public Guid OrganizerId { get; set; }
    public DateTime StartDateUtc { get; set; }
    public DateTime EndDateUtc { get; set; }
    public int TotalSeats { get; set; }
    public int BookedSeats { get; set; }
    public int AvailableSeats => TotalSeats - BookedSeats;
    public string Status { get; set; } = string.Empty;
}
