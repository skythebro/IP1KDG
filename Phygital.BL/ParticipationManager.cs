using Phygital.DAL;
using Phygital.Domain.Flows;

namespace Phygital.BL
{
    public class ParticipationManager : IParticipationManager
    {

        private readonly IParticipantRepository _participantRepository;

        public ParticipationManager(IParticipantRepository participantRepository)
        {

            _participantRepository = participantRepository;
        }

        public Dictionary<string, int> GetTotalParticipants(IEnumerable<Participation> allParticipations)
        {
            return _participantRepository.GetTotalParticipants(allParticipations);
        }


        public Dictionary<string, int> GetParticipantsPerFlow(IEnumerable<Participation> allParticipations)
        {
            return _participantRepository.GetParticipantsPerFlow(allParticipations);
        }
    }
}