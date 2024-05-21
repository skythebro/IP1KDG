using Phygital.DAL;
using Phygital.Domain.Posts;
using System.Collections.Generic;
using System.Linq;
using Phygital.Domain.Flows;

namespace Phygital.BL.Managers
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