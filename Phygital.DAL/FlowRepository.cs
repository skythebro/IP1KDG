using System.Linq.Expressions;
using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;
using Microsoft.EntityFrameworkCore;
using Phygital.DAL.EF;
using Phygital.Domain.Users;

namespace Phygital.DAL;

public class FlowRepository : IFlowNodeRepository
{
    private readonly FlowDbContext _dbContext;

    public FlowRepository(FlowDbContext context)
    {
        _dbContext = context;
    }

    #region Flow

    public Flow ReadFlow(int id)
    {
        return _dbContext.FlowDb.Include(f => f.FlowNodes).ThenInclude(fn => (fn as Question).AnswerNodes).Include(f => f.Participants).SingleOrDefault(f => f.Id == id);
    }

    public IEnumerable<Flow> ReadAllFlows()
    {
        return _dbContext.FlowDb.Include(f => f.FlowNodes).Include(f => f.Participants);
    }

    public void CreateFlow(Flow flow)
    {
        _dbContext.FlowDb.Add(flow);
        _dbContext.SaveChanges();
    }

    public void UpdateFlow(Flow flow)
    {
        _dbContext.FlowDb.Update(flow);
        _dbContext.SaveChanges();
    }

    public void SetFlowNodes(int flowId, ICollection<FlowNode> flowNodes)
    {
        
        //throw new NotImplementedException();
        var existingFlow = ReadFlow(flowId);
        var changedIds = new int[2];
        foreach (var node in flowNodes)
        {
            if (existingFlow.FlowNodes.Exists(n => n.Id == node.Id))
            {
                UpdateFlowNode(node);
            }
            else
            {
                CreateFlowNode(node);
                //_dbContext.
                //GET THE ID OF THE NEWLY ADDED NODE AND ADD IT TO THE CHANGED IDS
            }
        }

        void checkNextNodeID(FlowNode node)
        {
            if (node.GetType() == typeof(Question))
            {
                var answerOptions = (node as Question)?.AnswerNodes;
                if (answerOptions != null)
                    foreach (var answer in answerOptions) 
                    {
                        if (changedIds.Contains(answer.NextNode.Id))
                        {
                            answer.NextNode = flowNodes.SingleOrDefault(n => n.Id == answer.NextNode.Id);
                        }
                    }
            }
        }
        
        
        /*
        int id;
        switch (flowNode.GetType().Name)
        {
            case nameof(Question):
                //Voeg toe aan DB
                _dbContext.QuestionDb.Add(flowNode as Question);
                //Haal nieuwe ID op
                _dbContext.QuestionDb.Last()
                //Plaats aangepast ID in de changedIDs array;
                
                //Verander de ga door elke answerOption
                //indien het ID overeenkomt met een ID uit de changedIDs array
                //verander het ID naar het nieuwe ID
                
                ;
                break;
            
            case nameof(Information):
                break;
            
            case nameof(Title):
                break;
        }
        id = _dbContext.; //GET THE ID OF THE NEWLY ADDED NODE BY SEARCHING FOR A NODE THAT MATCHES ALL THE PROPERTIES OF THE NEWLY ADDED NODE
        
         * 
         */
    }
    
    #endregion

    #region IflowNode

    public FlowNode ReadFlowNode(int id)
    {
        return _dbContext.FlowNodeDb.SingleOrDefault(f => f.Id == id);
    }

    public IEnumerable<FlowNode> ReadAllFlowNodes()
    {
        return _dbContext.FlowNodeDb;
    }

    public void CreateFlowNode(FlowNode flowNode)
    {
        
        _dbContext.FlowNodeDb.Add(flowNode);
        _dbContext.SaveChanges();
    }

    public void UpdateFlowNode(FlowNode flowNode)
    {
        _dbContext.FlowNodeDb.Update(flowNode);
        _dbContext.SaveChanges();
    }

    #endregion

    #region AnswerOption

    public AnswerOption ReadAnswerOption(int id)
    {
        return _dbContext.AnswerOptionDb.Include(e => e.NextNode).SingleOrDefault(a => a.Id == id);
    }

    public IEnumerable<AnswerOption> ReadAllAnswerOptions()
    {
        return _dbContext.AnswerOptionDb;
    }

    public void CreateAnswerOption(AnswerOption answerOption)
    {
        _dbContext.AnswerOptionDb.Add(answerOption);
        _dbContext.SaveChanges();
    }

    public void UpdateAnswerOption(AnswerOption answerOption)
    {
        _dbContext.AnswerOptionDb.Update(answerOption);
        _dbContext.SaveChanges();
    }

    #endregion

    #region Note

    public Note ReadNote(int id)
    {
        return _dbContext.NoteDb.Include(n => n.FlowNode).SingleOrDefault(q => q.Id == id);
    }

    public IEnumerable<Note> ReadAllNotes()
    {
        return _dbContext.NoteDb.Include(n => n.FlowNode);
    }

    public void CreateNote(Note note)
    {
        _dbContext.NoteDb.Add(note);
        _dbContext.SaveChanges();
    }

    public void UpdateNote(Note note)
    {
        _dbContext.NoteDb.Update(note);
        _dbContext.SaveChanges();
    }

    #endregion
    
    #region Question

    public Question ReadQuestion(int id)
    {
        return _dbContext.QuestionDb.Include(q => q.AnswerNodes).SingleOrDefault(q => q.Id == id);
    }

    public IEnumerable<Question> ReadAllQuestions()
    {
        return _dbContext.QuestionDb.Include(q => q.AnswerNodes);
    }

    public void CreateQuestion(Question question)
    {
        _dbContext.QuestionDb.Add(question);
        _dbContext.SaveChanges();
    }

    public void UpdateQuestion(Question question)
    {
        _dbContext.QuestionDb.Update(question);
        _dbContext.SaveChanges();
    }

    #endregion

    #region Information

    public Information ReadInformation(int id)
    {
        return _dbContext.InformationDb.SingleOrDefault(i => i.Id == id);
    }

    public IEnumerable<Information> ReadAllInformation()
    {
        return _dbContext.InformationDb;
    }

    public void CreateInformation(Information information)
    {
        _dbContext.InformationDb.Add(information);
        _dbContext.SaveChanges();
    }

    public void UpdateInformation(Information information)
    {
        _dbContext.InformationDb.Update(information);
        _dbContext.SaveChanges();
    }

    #endregion

    #region participation

    public Participation ReadParticipation(int id)
    {
        return _dbContext.ParticipationDb.Include(p => p.ParticipationQuestionAnswers)
            .SingleOrDefault(i => i.Id == id);
    }

    public IEnumerable<Participation> ReadAllParticipations()
    {
        return _dbContext.ParticipationDb.Include(p => p.ParticipationQuestionAnswers);
    }

    public void CreateParticipation(Participation participation)
    {
        _dbContext.ParticipationDb.Add(participation);
        _dbContext.SaveChanges();
    }

    public void UpdateParticipation(Participation participation)
    {
        _dbContext.ParticipationDb.Update(participation);
        _dbContext.SaveChanges();
    }

    #endregion

    #region ParticipationQuestionAnswer

    public ParticipationQuestionAnswer ReadParticipationQuestionAnswer(int id)
    {
        return _dbContext.ParticipationQuestionAnswerDb.Include(e => e.ParticipationQuestionAnswerOptions)
            .SingleOrDefault(i => i.Id == id);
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
        return _dbContext.ParticipationQuestionAnswerOptionDb.SingleOrDefault(i => i.Id == id);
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

    public Guide ReadGuide(string id)
    {
        return _dbContext.Guides.Include(g => g.SubTheme).SingleOrDefault(g => g.Id == id);
    }

    public IEnumerable<Guide> ReadAllGuides()
    {
        return _dbContext.Guides;
    }

    public void UpdateGuide(Guide guide)
    {
        _dbContext.Guides.Update(guide);
        _dbContext.SaveChanges();
    }
    
    public void UpdateManager(Manager manager)
    {
        _dbContext.Managers.Update(manager);
        _dbContext.SaveChanges();
    }

    public void CreateParticipantEmail(ParticipantEmail participantEmail)
    {
        _dbContext.ParticipantEmails.Add(participantEmail);
        _dbContext.SaveChanges();
    }
}