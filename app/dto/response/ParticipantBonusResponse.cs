namespace event_platform.dto.response;

public class ParticipantBonusResponse
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int BonusPoints { get; set; }
}
