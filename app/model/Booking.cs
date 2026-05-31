namespace event_platform.model;

/// <summary>
/// Бронирование билетов участником на мероприятие.
/// </summary>
public class Booking
{
    /// <summary>
    /// Идентификатор бронирования.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Идентификатор участника.
    /// </summary>
    public Guid ParticipantId { get; set; }

    /// <summary>
    /// Имя участника на момент бронирования.
    /// </summary>
    public string ParticipantName { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор мероприятия.
    /// </summary>
    public Guid EventId { get; set; }

    /// <summary>
    /// Название мероприятия на момент бронирования.
    /// </summary>
    public string EventName { get; set; } = string.Empty;

    /// <summary>
    /// Список идентификаторов категорий билетов.
    /// Каждый id может повторяться, если забронировано несколько билетов одной категории.
    /// </summary>
    public Guid[] TicketCategoryIds { get; set; } = [];

    /// <summary>
    /// Общая стоимость бронирования.
    /// </summary>
    public decimal TotalCost { get; set; }

    /// <summary>
    /// Количество забронированных мест.
    /// </summary>
    public int SeatsBooked { get; set; }

    /// <summary>
    /// Начисленные бонусные баллы за бронирование.
    /// </summary>
    public int EarnedBonusPoints { get; set; }

    /// <summary>
    /// Дата и время создания бронирования (UTC).
    /// </summary>
    public DateTime CreatedAtUtc { get; set; }

    /// <summary>
    /// Статус бронирования (Active, Cancelled).
    /// </summary>
    public string Status { get; set; } = "Active";
}
