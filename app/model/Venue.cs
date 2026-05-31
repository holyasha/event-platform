namespace event_platform.model;

/// <summary>
/// Площадка для проведения мероприятий.
/// </summary>
public class Venue
{
    /// <summary>
    /// Идентификатор площадки.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Название площадки.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Адрес площадки.
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Максимальная вместимость площадки.
    /// </summary>
    public int Capacity { get; set; }

    /// <summary>
    /// Описание площадки.
    /// </summary>
    public string Description { get; set; } = string.Empty;
}
