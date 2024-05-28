using System.Security.Claims;
using System.Text.Json.Nodes;
using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;
using Microsoft.AspNetCore.Identity;
using Phygital.Domain.Themes;
using Phygital.Domain.Users;

namespace Phygital.BL;

public interface IFlowManager
{
    #region Flow
    
    public Flow GetFlow(int id);
    public IEnumerable<Flow> GetAllFlowsBySubplatform(int subplatformId);
    public Flow AddAndReturnFlow(int subThemeId ,string flowName, string flowDescription, string createdBy, bool linearFlow);
    public void ChangeFlow(Flow flow);
    public void DeleteFlow(int id);
    public string GetFlowTitle(int flowId);

    #endregion
    
    #region Note
    
    
    public Task<List<NoteDto>> GetNotesForGuideAsync(ClaimsPrincipal userPrincipal, int flowId);
    
    void AddNote(string text, int flowNodeId, string userid, IdentityUser guide);
    
    void ChangeNote(int id, string text);

    #endregion
    
    #region Question

    Question GetQuestion(int id);
    
    #endregion

    #region answerOption

    AnswerOption GetAnswerOption(int id);
    IEnumerable<AnswerOption> GetAllAnswerOptionsByQuestion(int questionId);
    #endregion

    #region Information

    Information GetInformation(int id);

    #endregion

    #region IFlowNode

    FlowNode GetFlowNode(int id);

    #endregion
    
    #region Participation

    Participation GetParticipation(int id);
    IEnumerable<Participation> GetAllParticipationsBySubplatform(int subplatformId);

    IEnumerable<Participation> GetAllParticipationsByFlow(int flowId);
    void AddParticipation(Participation participation);

    void ChangeParticipation(Participation participation);

    #endregion
    
    #region ParticipationQuestionAnswer
    
    void AddParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer);
    
    #endregion
    
    #region ParticipationQuestionAnswerOption

    void ChangeParticipationQuestionAnswerOption(ParticipationQuestionAnswerOption participationQuestionAnswerOption);

    #endregion

    #region Guide
    
    public Guide GetGuide(string id);
    
    #endregion
    
    public void AddParticipantEmail(string email, int subThemeId);
    bool CheckParticipantEmail(string mail, int subThemeId);
    public IEnumerable<string> GetParticipantEmailsFromSubTheme(int subThemeId);
    
    #region JsonFlow

    JsonNode GetFlowAsJson(int id);
    void SaveFlow(int id, string json,string title);
    #endregion
   
}