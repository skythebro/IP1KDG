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
    public IEnumerable<Flow> ReadAllFlowsBySubplatform(int subplatformId);
    public void UpdateFlow(Flow flow);

    public void RemoveFlow(int id);
    
    #endregion

    #region IFlowNode

    public FlowNode ReadFlowNode(int id);
    public void SetFlowNodes(int flowId, ICollection<FlowNode> flowNodes);

    #endregion

    #region answerOption

    public AnswerOption ReadAnswerOption(int id);

    public IEnumerable<AnswerOption> ReadAllAnswerOptionsByQuestion(int questionId);

    #endregion

    #region Note

    public Task<List<NoteDto>> ReadNotesForGuideAsync(ClaimsPrincipal userPrincipalguide, int flowId);

    public Note ReadNote(int id);
    public void CreateNote(Note note);
    public void UpdateNote(Note note);

    #endregion

    #region Question

    public Question ReadQuestion(int id);

    #endregion

    #region Information

    public Information ReadInformation(int id);

    #endregion

    #region Participation

    public Participation ReadParticipation(int id);

    public IEnumerable<Participation> ReadAllParticipationsBySubplatform(int subplatformId);
    
    public IEnumerable<Participation> ReadAllParticipationsByFlow(int flowId);

    public void CreateParticipation(Participation participation);

    public void UpdateParticipation(Participation participation);

    #endregion

    #region ParticipationQuestionAnswer

    public ParticipationQuestionAnswer ReadParticipationQuestionAnswer(int id);
    public IEnumerable<ParticipationQuestionAnswer> ReadAllParticipationQuestionAnswers();

    public void CreateParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer);
    
    #endregion

    #region ParticipationQuestionAnswerOption

    public void CreateParticipationQuestionAnswerOption(
        ParticipationQuestionAnswerOption participationQuestionAnswerOption);

    public void UpdateParticipationQuestionAnswerOption(
        ParticipationQuestionAnswerOption participationQuestionAnswerOption);

    #endregion

    public Guide ReadGuide(string id);
    public void CreateParticipantEmail(ParticipantEmail participantEmail);
    public bool ReadParticipantEmail(string email, int subThemeId);
    public IEnumerable<string> ReadAllParticipantEmails(int subThemeId);
}