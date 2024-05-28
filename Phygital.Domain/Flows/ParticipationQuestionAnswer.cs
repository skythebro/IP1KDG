using Phygital.Domain.Flows.FlowComponents;

namespace Phygital.Domain.Flows;

public class ParticipationQuestionAnswer
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public Question Question { get; set; }
    public int ParticipationId { get; set; }
    public Participation Participation { get; set; }
    
    public IEnumerable<ParticipationQuestionAnswerOption> ParticipationQuestionAnswerOptions { get; set; }
    
    public String OpenQuestionAnswer { get; set; }
    
    public Participation GetParticipation => Participation;
    
    public Question GetQuestion => Question;
    
    public String GetOpenQuestionAnswer => OpenQuestionAnswer;
}