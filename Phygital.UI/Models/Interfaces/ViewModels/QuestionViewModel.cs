using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;

namespace Phygital.UI.Models.Interfaces.ViewModels;

public class QuestionViewModel : IFlowViewModel
{
    public Question Question { get; }
    public int MinValue { get; set; }
    public int MaxValue { get; set; }
    public bool IsFirstValue { get; set; }
    
    public Participation Participation { get; } //todo: change to list of participants

    public QuestionViewModel(Question question, Participation participation)
    {
        Question = question;
        Participation = participation;
    }
}