namespace event_platform.dto.response;

public class TicketCategoryResponse
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int AvailableTickets { get; set; }
    public string Description { get; set; } = string.Empty;
}
