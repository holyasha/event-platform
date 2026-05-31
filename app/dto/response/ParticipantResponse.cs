namespace event_platform.dto.response;

public class ParticipantResponse
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int BonusPoints { get; set; }
}
