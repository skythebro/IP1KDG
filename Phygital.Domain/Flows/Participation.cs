using System.ComponentModel.DataAnnotations.Schema;

namespace Phygital.Domain.Flows;

public class Participation
{
    public int Id { get; set; }
    public List<ParticipationQuestionAnswer> ParticipationQuestionAnswers { get; set; }
    public DateTime TimeStarted { get; set; }
    public DateTime TimeStopped { get; set; }
    public int ParticipationQuestionAnswersId { get; set; }
    public ParticipationQuestionAnswer ParticipationQuestionAnswer { get; set; }
    public int FlowId { get; set; }
    public Participation()
    {
        
        DateTime now = DateTime.Now;
        TimeStarted = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second, DateTimeKind.Local);
    }
    
    public void StopParticipation()
    {
        DateTime now = DateTime.Now;
        TimeStopped = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second, DateTimeKind.Local);
    }
}