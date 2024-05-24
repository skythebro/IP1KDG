using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;
using Phygital.Domain.Users;

namespace Phygital.DAL;

public interface IFlowNodeRepository
{
    #region Flow

    public Flow ReadFlow(int id);
    public IEnumerable<Flow> ReadAllFlows();
    public void CreateFlow(Flow flow);
    public void UpdateFlow(Flow flow);

    public void RemoveFlow(int id);
    public void UpdateFlowChanges(Flow updatedFlow, int originalFlowId);

    #endregion

    #region IFlowNode

    public FlowNode ReadFlowNode(int id);
    public IEnumerable<FlowNode> ReadAllFlowNodes();
    public void CreateFlowNode(FlowNode flowNode);
    public void UpdateFlowNode(FlowNode flowNode);

    public void SetFlowNodes(int flowId, ICollection<FlowNode> flowNodes);

    #endregion

    #region answerOption

    public AnswerOption ReadAnswerOption(int id);

    public IEnumerable<AnswerOption> ReadAllAnswerOptions();
    public void CreateAnswerOption(AnswerOption answerOption);
    public void UpdateAnswerOption(AnswerOption answerOption);

    #endregion

    #region Note

    public Task<List<NoteDto>> ReadNotesForGuideAsync(ClaimsPrincipal userPrincipalguide, int flowId);

    public Note ReadNote(int id);
    public IEnumerable<Note> ReadAllNotes();
    public void CreateNote(Note note);
    public void UpdateNote(Note note);

    #endregion

    #region Question

    public Question ReadQuestion(int id);
    public IEnumerable<Question> ReadAllQuestions();
    public void CreateQuestion(Question question);
    public void UpdateQuestion(Question question);

    #endregion

    #region Information

    public Information ReadInformation(int id);

    public IEnumerable<Information> ReadAllInformation();

    public void CreateInformation(Information information);

    public void UpdateInformation(Information information);

    #endregion

    #region Participation

    public Participation ReadParticipation(int id);

    public IEnumerable<Participation> ReadAllParticipations();

    public void CreateParticipation(Participation participation);

    public void UpdateParticipation(Participation participation);

    #endregion

    #region ParticipationQuestionAnswer

    public ParticipationQuestionAnswer ReadParticipationQuestionAnswer(int id);
    public IEnumerable<ParticipationQuestionAnswer> ReadAllParticipationQuestionAnswers();

    public void CreateParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer);

    public void UpdateParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer);

    #endregion

    #region ParticipationQuestionAnswerOption

    public ParticipationQuestionAnswerOption ReadParticipationQuestionAnswerOption(int id);
    public IEnumerable<ParticipationQuestionAnswerOption> ReadAllParticipationQuestionAnswerOptions();

    public void CreateParticipationQuestionAnswerOption(
        ParticipationQuestionAnswerOption participationQuestionAnswerOption);

    public void UpdateParticipationQuestionAnswerOption(
        ParticipationQuestionAnswerOption participationQuestionAnswerOption);

    #endregion

    public Guide ReadGuide(string id);
    public IEnumerable<Guide> ReadAllGuides();
    public void UpdateGuide(Guide guide);
    public void UpdateManager(Manager manager);
    public void CreateParticipantEmail(ParticipantEmail participantEmail);
    public bool ReadParticipantEmail(string email, int subThemeId);
    public IEnumerable<string> ReadAllParticipantEmails(int subThemeId);
    public string ReadUniqueIdentifier(string identifier);
    public void CreateUniqueIdentifier(UniqueIdentifier uniqueIdentifier);

    public void RemoveUniqueIdentifier(string identifier);
}