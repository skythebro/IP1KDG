using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Phygital.Domain.Flows.FlowComponents;

namespace Phygital.Domain.Flows;

public class ParticipationQuestionAnswerOption
{
    [Key]
    public int _id { get; set; }
    public int ParticipationQuestionAnswer_id { get; set; }
    public ParticipationQuestionAnswer ParticipationQuestionAnswer { get; set; }

    public int AnswerOptionId { get; set; }
    public AnswerOption AnswerOption { get; set; }
    
    public ParticipationQuestionAnswerOption()
    {
    }
}