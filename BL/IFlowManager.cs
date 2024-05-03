using System.Security.Claims;
using Domain.Flows;
using Domain.Flows.FlowComponents;
using Domain.Projects;
using Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace BL;

public interface IFlowManager
{
    #region SubTheme
    
    public SubTheme GetSubTheme(int id);
    public IEnumerable<SubTheme> GetAllSubThemes();
    public void AddSubTheme(SubTheme subTheme);
    public void ChangeSubTheme(SubTheme subTheme);
    public void DeleteSubTheme(SubTheme subTheme);

    #endregion
    
    #region Flow
    
    public Flow GetFlow(int id);
    public IEnumerable<Flow> GetAllFlows();
    public void AddFlow(Flow flow);
    public void ChangeFlow(Flow flow);

    #endregion
    
    #region Question

    Note GetNote(int id);
    IEnumerable<Note> GetAllNotes();

    void AddNote(string text, FlowNode flowNode, IdentityUser user);
    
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
    void AddAnswerOption(string? answer);

    #endregion

    #region Information

    Information GetInformation(int id);
    IEnumerable<Information> GetAllInformation();

    void AddInformation(string? text);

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
}