using Domain.Flows;
using Domain.Flows.FlowComponents;

namespace UI.MVC.Models.Interfaces.ViewModels;

public class QuestionViewModel : IFlowViewModel
{
    public Question Question { get; }
    
    public Participation Participation { get; } //todo: change to list of participants

    public QuestionViewModel(Question question, Participation participation)
    {
        Question = question;
        Participation = participation;
    }
}