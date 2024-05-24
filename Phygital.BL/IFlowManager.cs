using System.Security.Claims;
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
    public IEnumerable<Flow> GetAllFlows();
    public Flow AddAndReturnFlow(int subThemeId ,string flowName, string flowDescription, string createdBy, bool linearFlow);
    public void AddFlow(Flow flow);
    public void ChangeFlow(Flow flow);
    public void DeleteFlow(int id);

    #endregion
    
    #region Note
    
    
    public Task<List<NoteDto>> GetNotesForGuideAsync(ClaimsPrincipal userPrincipal, int flowId);

    Note GetNote(int id);
    IEnumerable<Note> GetAllNotes();

    void AddNote(string text, int flowNodeId, string userid, IdentityUser guide);
    
    void ChangeNote(int id, string text);

    #endregion
    
    #region Question

    Question GetQuestion(int id);
    IEnumerable<Question> GetAllQuestions();

    void AddQuestion(QuestionType type);

    #endregion

    #region answerOption

    AnswerOption GetAnswerOption(int id);
    IEnumerable<AnswerOption> GetAllAnswerOptions();
    void AddAnswerOption(string answer);

    #endregion

    #region Information

    Information GetInformation(int id);
    IEnumerable<Information> GetAllInformation();

    void AddInformation(string text);

    #endregion

    #region IFlowNode

    FlowNode GetFlowNode(int id);
    IEnumerable<FlowNode> GetAllFlowNodes();
    void AddFlowNode(NodeTypes type);

    #endregion
    
    #region Participation

    Participation GetParticipation(int id);
    IEnumerable<Participation> GetAllParticipations();

    void AddParticipation(Participation participation);

    void ChangeParticipation(Participation participation);

    #endregion
    
    #region ParticipationQuestionAnswer

    ParticipationQuestionAnswer GetParticipationQuestionAnswer(int id);
    
    IEnumerable<ParticipationQuestionAnswer> GetAllParticipationQuestionAnswers();

    void AddParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer);

    void ChangeParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer);

    #endregion
    
    #region ParticipationQuestionAnswerOption

    ParticipationQuestionAnswerOption GetParticipationQuestionAnswerOption(int id);
    IEnumerable<ParticipationQuestionAnswerOption> GetAllParticipationQuestionAnswerOptions();

    void AddParticipationQuestionAnswerOption(ParticipationQuestionAnswerOption participationQuestionAnswerOption);

    void ChangeParticipationQuestionAnswerOption(ParticipationQuestionAnswerOption participationQuestionAnswerOption);

    #endregion
    
    #region JsonFlow

    string GetFlowAsJson(int id);
    void SaveFlow(int id, string json);
    #endregion

    #region Guide
    
    public Guide GetGuide(string id);

    public IEnumerable<Guide> GetAllGuides(string id);

    public void ChangeGuide(Guide guide);
    
    #endregion
    
    public void ChangeManager(Manager manager);
    public void AddParticipantEmail(string email, int subThemeId);
    bool CheckParticipantEmail(string mail, int subThemeId);
    public IEnumerable<string> GetParticipantEmailsFromSubTheme(int subThemeId);
    public string GetUniqueIdentifier(string identifier);
    public void AddUniqueIdentifier(UniqueIdentifier uniqueIdentifier);
    
    public void DeleteUniqueIdentifier(string identifier);
}