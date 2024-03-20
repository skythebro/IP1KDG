using Domain.Flows;
using Domain.Flows.FlowComponents;

namespace UI.MVC.Models;

public class QuestionViewModel(Question question)
{
    public Question Question = question;
    public Answer SelectedAnswer;
}