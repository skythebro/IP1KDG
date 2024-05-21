using Phygital.Domain.Flows;

namespace Phygital.DAL;

public interface IParticipantRepository
{
    public Dictionary<string, int> GetTotalParticipants(IEnumerable<Participation> allParticipations);
    public Dictionary<string, int> GetParticipantsPerFlow(IEnumerable<Participation> allParticipations);

}