namespace event_platform.model;

/// <summary>
/// Организатор мероприятий.
/// </summary>
public class Organizer
{
    /// <summary>
    /// Идентификатор организатора.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Название организации или имя организатора.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Контактный email.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Контактный телефон.
    /// </summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Описание организатора.
    /// </summary>
    public string Description { get; set; } = string.Empty;
}
