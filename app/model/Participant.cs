namespace event_platform.model;

/// <summary>
/// Участник мероприятий с системой бонусов.
/// </summary>
public class Participant
{
    /// <summary>
    /// Идентификатор участника.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Полное имя участника.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Email участника.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Телефон участника.
    /// </summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Накопленные бонусные баллы.
    /// </summary>
    public int BonusPoints { get; set; }
}
