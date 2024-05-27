using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;

namespace Phygital.UI.Models.Interfaces.ViewModels;

public class QuestionViewModel : IFlowViewModel
{
    public Question Question { get; }
    public int MinValue { get; set; }
    public int MaxValue { get; set; }
    public bool IsFirstValue { get; set; }
    public List<string> SplitLabels { get; set; }
    
    public List<Participation> Participation { get; }

    public QuestionViewModel(Question question, List<Participation> participation)
    {
        Question = question;
        Participation = participation;
    }
}