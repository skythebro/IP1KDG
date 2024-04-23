using DAL;
using Domain.Flows;
using Domain.Flows.FlowComponents;
using Domain.Projects;

namespace BL;

public class FlowManager : IFlowManager
{
    private readonly IFlowNodeRepository _repo;
    public FlowManager(IFlowNodeRepository repo)
    {
        _repo = repo;
    }

    public SubTheme GetSubTheme(int id)
    {
        return _repo.ReadSubTheme(id);
    }

    public IEnumerable<SubTheme> GetAllSubThemes()
    {
        return _repo.ReadAllSubThemes();

    }

    public void AddSubTheme(SubTheme subTheme)
    {
        _repo.CreateSubTheme(subTheme);
    }

    public void ChangeSubTheme(SubTheme subTheme)
    {
        _repo.UpdateSubTheme(subTheme);
    }

    public void DeleteSubTheme(SubTheme subTheme)
    {
        _repo.RemoveSubTheme(subTheme);
    }

    public Flow GetFlow(int id)
    {
        return _repo.ReadFlow(id);
    }

    public IEnumerable<Flow> GetAllFlows()
    {
        return _repo.ReadAllFlows();
    }

    public void AddFlow(Flow flow)
    {
        _repo.CreateFlow(flow);
    }

    public void ChangeFlow(Flow flow)
    {
        _repo.UpdateFlow(flow);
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

    public AnswerOption GetAnswerOption(int id)
    {
        return _repo.ReadAnswerOption(id);
    }

    public IEnumerable<AnswerOption> GetAllAnswerOptions()
    {
        return _repo.ReadAllAnswerOptions();
    }

    public void AddAnswerOption(string? answer)
    {
        _repo.CreateAnswerOption(new AnswerOption(answer));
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

    public FlowNode GetFlowNode(int id)
    {
        return _repo.ReadFlowNode(id);
    }

    public IEnumerable<FlowNode> GetAllFlowNodes()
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

    public Participation GetParticipation(int id)
    {
        return _repo.ReadParticipation(id);
    }

    public IEnumerable<Participation> GetAllParticipations()
    {
        return _repo.ReadAllParticipations();
    }

    public void AddParticipation(Participation participation)
    {
        _repo.CreateParticipation(participation);
    }
    
    public void ChangeParticipation(Participation participation)
    {
        _repo.UpdateParticipation(participation);
    }

    public ParticipationQuestionAnswer GetParticipationQuestionAnswer(int id)
    {
        return _repo.ReadParticipationQuestionAnswer(id);
    }

    public IEnumerable<ParticipationQuestionAnswer> GetAllParticipationQuestionAnswers()
    {
        return _repo.ReadAllParticipationQuestionAnswers();
    }

    public void AddParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer)
    {
        _repo.CreateParticipationQuestionAnswer(participationQuestionAnswer);
    }

    public void ChangeParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer)
    {
        _repo.UpdateParticipationQuestionAnswer(participationQuestionAnswer);
    }
    
    public ParticipationQuestionAnswerOption GetParticipationQuestionAnswerOption(int id)
    {
        return _repo.ReadParticipationQuestionAnswerOption(id);
    }

    public IEnumerable<ParticipationQuestionAnswerOption> GetAllParticipationQuestionAnswerOptions()
    {
        return _repo.ReadAllParticipationQuestionAnswerOptions();
    }

    public void AddParticipationQuestionAnswerOption(ParticipationQuestionAnswerOption participationQuestionAnswerOption)
    {
        _repo.CreateParticipationQuestionAnswerOption(participationQuestionAnswerOption);
    }

    public void ChangeParticipationQuestionAnswerOption(ParticipationQuestionAnswerOption participationQuestionAnswerOption)
    {
        _repo.UpdateParticipationQuestionAnswerOption(participationQuestionAnswerOption);
    }
}