using Domain.Flows.FlowComponents;

namespace DAL;

public interface IFlowNodeRepository
{
    #region IFlowNode
    
    public FlowNode ReadFlowNode(int id);
    public IEnumerable<FlowNode> ReadAllFlowNodes();
    public void CreateFlowNode(FlowNode flowNode);
    public void UpdateFlowNode(FlowNode flowNode);

    #endregion
    
    #region answerOption
    
    public AnswerOption ReadAnswer(int id);
    public IEnumerable<AnswerOption> ReadAllAnswers();
    public void CreateAnswer(AnswerOption answerOption);
    public void UpdateAnswer(AnswerOption answerOption);
    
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
}