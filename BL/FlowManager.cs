using DAL;
using Domain.Flows.FlowComponents;

namespace BL;

public class FlowManager: IFlowManager
{
    
    private readonly FlowRepository _repository;

    public FlowManager(FlowRepository repository)
    {
        _repository = repository;
    }
    
    public Information AddInformation(string text)
    {
        Information information = new Information(text);
        _repository.CreateInformation(information);
        return information;
    }

    public Question AddQuestion(bool active, QuestionType questionType, String text)
    {
        Question question = new Question(active, questionType, text);
        _repository.CreateQuestion(question);
        return question;
    }
}