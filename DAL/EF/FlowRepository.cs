using Domain.Flows;
using Domain.Flows.FlowComponents;
using Domain.Projects;
using Microsoft.EntityFrameworkCore;

namespace DAL.EF;

public class FlowRepository : IFlowNodeRepository
{
    private readonly FlowDbContext _dbContext;

    public FlowRepository(FlowDbContext context)
    {
        _dbContext = context;
    }
    
    #region SubTheme

    public SubTheme ReadSubTheme(int id)
    {
        return _dbContext.subThemeDb.Include(s => s.subThemeFlows).SingleOrDefault(f => f._id == id);
    }

    public IEnumerable<SubTheme> ReadAllSubThemes()
    {
        return _dbContext.subThemeDb.Include(s => s.subThemeFlows);
    }

    public void CreateSubTheme(SubTheme subTheme)
    {
        _dbContext.subThemeDb.Add(subTheme);
        _dbContext.SaveChanges();
    }

    public void UpdateSubTheme(SubTheme subTheme)
    {
        _dbContext.subThemeDb.Update(subTheme);
        _dbContext.SaveChanges();
    }

    public void RemoveSubTheme(SubTheme subTheme)
    {
        _dbContext.subThemeDb.Remove(subTheme);
        _dbContext.SaveChanges();
    }
    

    #endregion

    #region Flow

    public Flow ReadFlow(int id)
    {
        return _dbContext.flowDb.Include(f => f._flowNodes).ThenInclude(fn => (fn as Question)._answerNodes).Include(f => f._participants).SingleOrDefault(f => f._id == id);
    }

    public IEnumerable<Flow> ReadAllFlows()
    {
        return _dbContext.flowDb.Include(f => f._flowNodes).Include(f => f._participants);
    }

    public void CreateFlow(Flow flow)
    {
        _dbContext.flowDb.Add(flow);
        _dbContext.SaveChanges();
    }

    public void UpdateFlow(Flow flow)
    {
        _dbContext.flowDb.Update(flow);
        _dbContext.SaveChanges();
    }

    #endregion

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

    public AnswerOption ReadAnswerOption(int id)
    {
        return _dbContext.answerOptionDb.SingleOrDefault(a => a._id == id);
    }

    public IEnumerable<AnswerOption> ReadAllAnswerOptions()
    {
        return _dbContext.answerOptionDb;
    }

    public void CreateAnswerOption(AnswerOption answerOption)
    {
        _dbContext.answerOptionDb.Add(answerOption);
        _dbContext.SaveChanges();
    }

    public void UpdateAnswerOption(AnswerOption answerOption)
    {
        _dbContext.answerOptionDb.Update(answerOption);
        _dbContext.SaveChanges();
    }

    #endregion

    #region Note

    public Note ReadNote(int id)
    {
        return _dbContext.noteDb.Include(n => n._flowNode).SingleOrDefault(q => q._id == id);
    }

    public IEnumerable<Note> ReadAllNotes()
    {
        return _dbContext.noteDb.Include(n => n._flowNode);
    }

    public void CreateNote(Note note)
    {
        _dbContext.noteDb.Add(note);
        _dbContext.SaveChanges();
    }

    public void UpdateNote(Note note)
    {
        _dbContext.noteDb.Update(note);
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

    #region participation

    public Participation ReadParticipation(int id)
    {
        return _dbContext.participationDb.Include(p => p._participationQuestionAnswers)
            .SingleOrDefault(i => i._id == id);
    }

    public IEnumerable<Participation> ReadAllParticipations()
    {
        return _dbContext.participationDb.Include(p => p._participationQuestionAnswers);
    }

    public void CreateParticipation(Participation participation)
    {
        _dbContext.participationDb.Add(participation);
        _dbContext.SaveChanges();
    }

    public void UpdateParticipation(Participation participation)
    {
        _dbContext.participationDb.Update(participation);
        _dbContext.SaveChanges();
    }

    #endregion

    #region ParticipationQuestionAnswer

    public ParticipationQuestionAnswer ReadParticipationQuestionAnswer(int id)
    {
        return _dbContext.ParticipationQuestionAnswerDb.Include(e => e.ParticipationQuestionAnswerOptions)
            .SingleOrDefault(i => i._id == id);
    }

    public IEnumerable<ParticipationQuestionAnswer> ReadAllParticipationQuestionAnswers()
    {
        return _dbContext.ParticipationQuestionAnswerDb.Include(e => e.ParticipationQuestionAnswerOptions);
    }

    public void CreateParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer)
    {
        _dbContext.ParticipationQuestionAnswerDb.Add(participationQuestionAnswer);
        _dbContext.SaveChanges();
    }

    public void UpdateParticipationQuestionAnswer(ParticipationQuestionAnswer participationQuestionAnswer)
    {
        _dbContext.ParticipationQuestionAnswerDb.Update(participationQuestionAnswer);
        _dbContext.SaveChanges();
    }

    #endregion

    #region ParticipationQuestionAnswerOption

    public ParticipationQuestionAnswerOption ReadParticipationQuestionAnswerOption(int id)
    {
        return _dbContext.ParticipationQuestionAnswerOptionDb.SingleOrDefault(i => i._id == id);
    }

    public IEnumerable<ParticipationQuestionAnswerOption> ReadAllParticipationQuestionAnswerOptions()
    {
        return _dbContext.ParticipationQuestionAnswerOptionDb;
    }

    public void CreateParticipationQuestionAnswerOption(
        ParticipationQuestionAnswerOption participationQuestionAnswerOption)
    {
        _dbContext.ParticipationQuestionAnswerOptionDb.Add(participationQuestionAnswerOption);
        _dbContext.SaveChanges();
    }

    public void UpdateParticipationQuestionAnswerOption(
        ParticipationQuestionAnswerOption participationQuestionAnswerOption)
    {
        _dbContext.ParticipationQuestionAnswerOptionDb.Update(participationQuestionAnswerOption);
        _dbContext.SaveChanges();
    }

    #endregion
}