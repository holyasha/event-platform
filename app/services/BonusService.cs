using event_platform.interfaces;
using event_platform.model;

namespace event_platform.services;

public class BonusService : IBonusService
{
    private const decimal CostPerPoint = 100m;

    public int CalculateEarnedPoints(decimal totalCost)
    {
        if (totalCost <= 0)
        {
            return 0;
        }

        return (int)Math.Floor(totalCost / CostPerPoint);
    }

    public void AddPoints(Participant participant, int points)
    {
        if (points <= 0)
        {
            return;
        }

        participant.BonusPoints += points;
    }

    public void RemovePoints(Participant participant, int points)
    {
        if (points <= 0)
        {
            return;
        }

        participant.BonusPoints = Math.Max(0, participant.BonusPoints - points);
    }
}
