namespace event_platform.dto.request;

public class CreateTicketCategoryRequest
{
    public Guid? Id { get; set; }
    public Guid EventId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int AvailableTickets { get; set; }
    public string Description { get; set; } = string.Empty;
}
