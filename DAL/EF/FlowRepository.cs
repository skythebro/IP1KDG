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

    public FlowNode ReadFlowNode(int id)
    {
        return _dbContext.flowNodeDb.SingleOrDefault(f => f._id == id);
    }

    public IEnumerable<FlowNode> ReadAllFlowNodes()
    {
        return _dbContext.flowNodeDb;
    }

    public void CreateFlowNode(FlowNode flowNode)
    {
        _dbContext.flowNodeDb.Add(flowNode);
        _dbContext.SaveChanges();
    }

    public void UpdateFlowNode(FlowNode flowNode)
    {
        _dbContext.flowNodeDb.Update(flowNode);
        _dbContext.SaveChanges();
    }

    #endregion

    #region AnswerOption

    public AnswerOption ReadAnswer(int id)
    {
        return _dbContext.answerOptionDb.SingleOrDefault(a => a._id == id);
    }

    public IEnumerable<AnswerOption> ReadAllAnswers()
    {
        return _dbContext.answerOptionDb;
    }

    public void CreateAnswer(AnswerOption answerOption)
    {
        _dbContext.answerOptionDb.Add(answerOption);
        _dbContext.SaveChanges();
    }

    public void UpdateAnswer(AnswerOption answerOption)
    {
        _dbContext.answerOptionDb.Update(answerOption);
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