using Domain.Flows;
using Domain.Flows.FlowComponents;

namespace UI.MVC.Models;

public class QuestionViewModel
{
    public Question Question;
    public Answer SelectedAnswer;

    public QuestionViewModel(Question question)
    {
        Question = question;
    }
}