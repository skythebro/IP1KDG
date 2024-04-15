using Domain.Flows.FlowComponents;

namespace UI.MVC.Models.Interfaces.ViewModels;

public class QuestionViewModel : IFlowViewModel
{
    public Question Question { get; }
    public AnswerOption _selectedAnswerOption { get; set; }

    public QuestionViewModel(Question question)
    {
        Question = question;
    }
}