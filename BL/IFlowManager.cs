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

    #region Answser

    AnswerOption GetAnswer(int id);
    IEnumerable<AnswerOption> GetAllAnswers();
    void AddAnswer(string? answer);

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
}