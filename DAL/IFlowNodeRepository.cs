using Domain.Flows.FlowComponents;

namespace DAL;

public interface IFlowNodeRepository
{
    #region IFlowNode
    
    public IFlowNode ReadFlowNode(int id);
    public IEnumerable<IFlowNode> ReadAllFlowNodes();
    public void CreateFlowNode(IFlowNode flowNode);
    public void UpdateFlowNode(IFlowNode flowNode);

    #endregion
    
    #region answer
    
    public Answer ReadAnswer(int id);
    public IEnumerable<Answer> ReadAllAnswers();
    public void CreateAnswer(Answer answer);
    public void UpdateAnswer(Answer answer);
    
    #endregion
   
    /*#region Question
    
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
    
    #endregion*/
}