using Domain.Flows.FlowComponents;

namespace UI.MVC.Models.Interfaces.ViewModels;

public class QuestionViewModel : IFlowViewModel
{
    public Question Question { get; }
    
    public List<AnswerOption> selectedAnswer { get; set; }

    public QuestionViewModel(Question question)
    {
        Question = question;
    }
}