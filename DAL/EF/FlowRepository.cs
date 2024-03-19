using Domain.Flows.FlowComponents;
using Microsoft.EntityFrameworkCore;

namespace DAL.EF;

public class FlowRepository : IFlowNodeRepository
{
    private readonly FlowDbContext _dbContext;

    public FlowRepository(FlowDbContext context)
    {
        _dbContext = context;
    }


    #region IflownNode

    public IFlowNode ReadFlowNode(int id)
    {
        return _dbContext.flowNodeDb.SingleOrDefault(f => f._id == id);
    }

    public IEnumerable<IFlowNode> ReadAllFlowNodes()
    {
        return _dbContext.flowNodeDb;
    }

    public void CreateFlowNode(IFlowNode flowNode)
    {
        _dbContext.flowNodeDb.Add(flowNode);
        _dbContext.SaveChanges();
    }

    public void UpdateFlowNode(IFlowNode flowNode)
    {
        _dbContext.flowNodeDb.Update(flowNode);
        _dbContext.SaveChanges();
    }

    #endregion

    #region Answer

    public Answer ReadAnswer(int id)
    {
        return _dbContext.answerDb.SingleOrDefault(a => a._id == id);
    }

    public IEnumerable<Answer> ReadAllAnswers()
    {
        return _dbContext.answerDb;
    }

    public void CreateAnswer(Answer answer)
    {
        _dbContext.answerDb.Add(answer);
        _dbContext.SaveChanges();
    }

    public void UpdateAnswer(Answer answer)
    {
        _dbContext.answerDb.Update(answer);
        _dbContext.SaveChanges();
    }

    #endregion

    #region Question

    public Question ReadQuestion(int id)
    {
        return _dbContext.questionDb.Include(q => q._answerNodes).SingleOrDefault(q => q._id == id);
    }

    public IEnumerable<Question> ReadAllQuestions()
    {
        return _dbContext.questionDb.Include(q => q._answerNodes);
    }

    public void CreateQuestion(Question question)
    {
        _dbContext.questionDb.Add(question);
        _dbContext.SaveChanges();
    }

    public void UpdateQuestion(Question question)
    {
        _dbContext.questionDb.Update(question);
        _dbContext.SaveChanges();
    }

    #endregion

    #region Information

    public Information ReadInformation(int id)
    {
        return _dbContext.informationDb.SingleOrDefault(i => i._id == id);
    }

    public IEnumerable<Information> ReadAllInformation()
    {
        return _dbContext.informationDb;
    }

    public void CreateInformation(Information information)
    {
        _dbContext.informationDb.Add(information);
        _dbContext.SaveChanges();
    }

    public void UpdateInformation(Information information)
    {
        _dbContext.informationDb.Update(information);
        _dbContext.SaveChanges();
    }

    #endregion
}