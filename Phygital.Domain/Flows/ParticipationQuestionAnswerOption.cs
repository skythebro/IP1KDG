using Phygital.Domain.Flows.FlowComponents;

namespace Phygital.Domain.Flows;

public class ParticipationQuestionAnswerOption
{
    public int Id { get; set; }
    public int ParticipationQuestionAnswerId { get; set; }
    public ParticipationQuestionAnswer ParticipationQuestionAnswer { get; set; }

    public int AnswerOptionId { get; set; }
    public AnswerOption AnswerOption { get; set; }
    
    public ParticipationQuestionAnswerOption()
    {
    }
}