using Phygital.Domain.Flows;

namespace Phygital.BL;

public interface IParticipationManager
{
    public Dictionary<string, int> GetTotalParticipants(IEnumerable<Participation> allParticipations);
    public Dictionary<string, int> GetParticipantsPerFlow(IEnumerable<Participation> allParticipations);
}