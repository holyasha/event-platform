namespace event_platform.model;

/// <summary>
/// Категория билета для мероприятия.
/// </summary>
public class TicketCategory
{
    /// <summary>
    /// Идентификатор категории билета.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Идентификатор мероприятия.
    /// </summary>
    public Guid EventId { get; set; }

    /// <summary>
    /// Название категории (например, VIP, Стандарт, Эконом).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Цена билета данной категории.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Количество доступных билетов в этой категории.
    /// </summary>
    public int AvailableTickets { get; set; }

    /// <summary>
    /// Описание категории.
    /// </summary>
    public string Description { get; set; } = string.Empty;
}
