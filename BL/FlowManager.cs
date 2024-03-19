using DAL;
using Domain.Flows;
using Domain.Flows.FlowComponents;

namespace BL;

public class FlowManager : IFlowManager
{
    private readonly IFlowNodeRepository _repo;
    public FlowManager(IFlowNodeRepository repo)
    {
        _repo = repo;
    }
     public Question GetQuestion(int id)
     {
         return _repo.ReadQuestion(id);
     }

     public IEnumerable<Question> GetAllQuestions()
     {
         return _repo.ReadAllQuestions();
     }

     public void AddQuestion(QuestionType type)
     {
         _repo.CreateQuestion(new Question(type));
     }

    public Answer GetAnswer(int id)
    {
        return _repo.ReadAnswer(id);
    }

    public IEnumerable<Answer> GetAllAnswers()
    {
        return _repo.ReadAllAnswers();
    }

    public void AddAnswer(string? answer)
    {
        _repo.CreateAnswer(new Answer(answer));
    }

    public Information GetInformation(int id)
    {
        return _repo.ReadInformation(id);
    }

    public IEnumerable<Information> GetAllInformation()
    {
        return _repo.ReadAllInformation();
    }

    public void AddInformation(string? text)
    {
        _repo.CreateInformation(new Information(text));
    }

    public IFlowNode GetFLowNode(int id)
    {
        return _repo.ReadFlowNode(id);
    }

    public IEnumerable<IFlowNode> GetAllFlowNodes()
    {
        return _repo.ReadAllFlowNodes();
    }

    public void AddFlowNode(NodeTypes type)
    {
        switch (type)
        {
            case NodeTypes.Question:
                _repo.CreateFlowNode(new Question());
                break;
            case NodeTypes.Information:
                _repo.CreateFlowNode(new Information());
                break;
            case NodeTypes.Title:
                _repo.CreateFlowNode(new Title());
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, null);
        }
    }
}