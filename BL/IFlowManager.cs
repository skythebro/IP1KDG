using Domain.Flows;
using Domain.Flows.FlowComponents;

namespace BL;

public interface IFlowManager
{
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
}