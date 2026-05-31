using event_platform.model;

namespace event_platform.interfaces;

public interface IBonusService
{
    int CalculateEarnedPoints(decimal totalCost);
    void AddPoints(Participant participant, int points);
    void RemovePoints(Participant participant, int points);
}
