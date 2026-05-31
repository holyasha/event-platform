namespace event_platform.model;

/// <summary>
/// Мероприятие, проводимое на определенной площадке.
/// </summary>
public class Event
{
    /// <summary>
    /// Идентификатор мероприятия.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Название мероприятия.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание мероприятия.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор площадки проведения.
    /// </summary>
    public Guid VenueId { get; set; }

    /// <summary>
    /// Идентификатор организатора.
    /// </summary>
    public Guid OrganizerId { get; set; }

    /// <summary>
    /// Дата и время начала мероприятия (UTC).
    /// </summary>
    public DateTime StartDateUtc { get; set; }

    /// <summary>
    /// Дата и время окончания мероприятия (UTC).
    /// </summary>
    public DateTime EndDateUtc { get; set; }

    /// <summary>
    /// Общее количество доступных мест на мероприятии.
    /// </summary>
    public int TotalSeats { get; set; }

    /// <summary>
    /// Количество забронированных мест.
    /// </summary>
    public int BookedSeats { get; set; }

    /// <summary>
    /// Статус мероприятия.
    /// </summary>
    public string Status { get; set; } = "Planned";
}
