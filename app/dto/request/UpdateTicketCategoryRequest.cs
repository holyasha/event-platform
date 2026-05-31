namespace event_platform.dto.request;

public class UpdateTicketCategoryRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int AvailableTickets { get; set; }
    public string Description { get; set; } = string.Empty;
}
