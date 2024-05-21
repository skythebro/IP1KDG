using Phygital.Domain.Flows;

namespace Phygital.DAL;

public class ParticipantRepository : IParticipantRepository
{
    public Dictionary<string, int> GetTotalParticipants(IEnumerable<Participation> allParticipations)
    {
        return allParticipations
            .GroupBy(p => p.Id)
            .ToDictionary(g => g.Key.ToString(), g => g.Count());
    }

    public Dictionary<string, int> GetParticipantsPerFlow(IEnumerable<Participation> allParticipations)
    {
        var count = 
         allParticipations
            .GroupBy(p => p.FlowId)
            .ToDictionary(g => g.Key.ToString(), g => g.Count());
        return count;
    }
}