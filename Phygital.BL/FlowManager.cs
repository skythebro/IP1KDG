using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;
using Phygital.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Phygital.DAL;

namespace Phygital.BL;

public class FlowManager : IFlowManager
{
    private readonly IFlowNodeRepository _repo;
    public FlowManager(IFlowNodeRepository repo)
    {
        _repo = repo;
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

    public Note GetNote(int id)
    {
        return _repo.ReadNote(id);
    }

    public IEnumerable<Note> GetAllNotes()
    {
        return _repo.ReadAllNotes();
    }

    public void AddNote(string text, int flowNodeId, string userid, IdentityUser guide)
    {
        DateTime now = DateTime.Now;
        DateTime nowWithoutMilliseconds = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second, DateTimeKind.Local);

        // Fetch the existing FlowNode entity from the database based on its ID
        FlowNode flowNode = _repo.ReadFlowNode(flowNodeId);

        if (flowNode == null)
        {
            // Handle the case where the FlowNode with the specified ID is not found
            // (e.g., throw an exception, log an error, or handle it based on your application logic)
            throw new ArgumentException($"FlowNode with ID {flowNodeId} not found.");
        }

        // Create the Note entity with the retrieved FlowNode
        Note note = new Note
        {
            Text = text,
            Time = nowWithoutMilliseconds,
            FlowNode = flowNode,
            FlowNodeId = flowNode.Id,
            GuideId = userid,
            Guide = (Guide)guide
        };
        
        _repo.CreateNote(note);
    }

    public void ChangeNote(int id, string text)
    {
        Note note = _repo.ReadNote(id);
        note.Text = text;
        _repo.UpdateNote(note);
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

    public void AddAnswerOption(string answer)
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

    public void AddInformation(string text)
    {
        _repo.CreateInformation(new Information(text));
    }

    public FlowNode GetFlowNode(int? id)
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
    
    public Guide GetGuide(string id)
    {
        return _repo.ReadGuide(id);
    }
        
    public IEnumerable<Guide> GetAllGuides(string id)
    {
        return _repo.ReadAllGuides();
    }
        
    public void ChangeGuide(Guide guide)
    {
        _repo.UpdateGuide(guide);
    }
    
    public void ChangeManager(Manager manager)
    {
        _repo.UpdateManager(manager);
    }

    public void AddParticipantEmail(int participantId, string email)
    {
        _repo.CreateParticipantEmail(new ParticipantEmail { Id = participantId, Email = email });
    }
}