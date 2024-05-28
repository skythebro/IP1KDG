using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Phygital.Domain.Flows;
using Phygital.Domain.Flows.FlowComponents;
using Microsoft.EntityFrameworkCore;
using Phygital.DAL.EF;
using Phygital.Domain.Users;

namespace Phygital.DAL;

public class FlowRepository : IFlowNodeRepository
{
    private readonly FlowDbContext _dbContext;
    private readonly UserManager<IdentityUser> _userManager;


    public FlowRepository(FlowDbContext context, UserManager<IdentityUser> userManager)
    {
        _dbContext = context;
        _userManager = userManager;
    }

    #region Flow

    public Flow ReadFlow(int id)
    {
        return _dbContext.FlowDb.Include(f => f.FlowNodes).ThenInclude(fn => (fn as Question).AnswerNodes)
            .Include(f => f.Participants).SingleOrDefault(f => f.Id == id);
    }

    public IEnumerable<Flow> ReadAllFlowsBySubplatform(int subplatformId)
    {
        return _dbContext.FlowDb.Include(f => f.FlowNodes).Include(f => f.Participants)
            .Where(p => _dbContext.ThemeDb
                .Any(t =>
                    t.SubPlatformId == subplatformId &&
                    t.SubThemes.Any(st => st.subThemeFlows.Any())))
            .ToList();
    }

    public void UpdateFlow(Flow flow)
    {
        _dbContext.FlowDb.Update(flow);
        _dbContext.SaveChanges();
    }

    public void RemoveFlow(int id)
    {
        var flow = _dbContext.FlowDb.SingleOrDefault(f => f.Id == id);
        if (flow == null) return;
        _dbContext.FlowDb.Remove(flow);
        _dbContext.SaveChanges();
    }

    public void SetFlowNodes(int flowId, ICollection<FlowNode> flowNodes)
    {
        var currentFlow = _dbContext.FlowDb.AsNoTracking()
            .Include(f => f.FlowNodes)
            .ThenInclude(fn => (fn as Question).AnswerNodes)
            .Include(f => f.FlowNodes)
            .ThenInclude(fn => (fn as Information).NextNode)
            .SingleOrDefault(f => f.Id == flowId);

        Flow updatedFlow = currentFlow;
        updatedFlow.FlowNodes = flowNodes.ToList();
        UpdateFlowChanges(updatedFlow, flowId);
    }

    public void UpdateFlowChanges(Flow updatedFlow, int originalFlowId)
    {
        // Dictionaries to store old to new ID mappings
        Dictionary<int, int> idMapQuestion = new Dictionary<int, int>();
        Dictionary<int, int> idMapInfo = new Dictionary<int, int>();
        Dictionary<int, int> idAnswerOption = new Dictionary<int, int>();

        var theme = _dbContext.SubThemeDb.AsNoTracking()
            .SingleOrDefault(t => t.subThemeFlows.Any(f => f.Id == originalFlowId));

        var themeId = theme != null ? theme.Id : 0;

        // Step 1: Store old IDs and reset IDs for the new flow nodes
        foreach (var node in updatedFlow.FlowNodes)
        {
            switch (node)
            {
                case Question questionNode:
                    var oldQuestionId = questionNode.Id;
                    idMapQuestion[oldQuestionId] = 0; // Temporarily store old ID with placeholder for new ID
                    foreach (var answerOption in questionNode.AnswerNodes)
                    {
                        idAnswerOption[answerOption.Id] = 0; // Placeholder for new ID
                    }

                    break;
                case Information informationNode:
                    var oldInfoId = informationNode.Id;
                    idMapInfo[oldInfoId] = 0; // Placeholder for new ID
                    break;
            }

            node.Id = 0; // Reset the ID to force generating a new ID
        }

        // Load the existing Flow from the database using the originalFlowId
        var existingFlow = _dbContext.FlowDb
            .Include(f => f.FlowNodes)
            .ThenInclude(fn => (fn as Question).AnswerNodes)
            .Include(f => f.FlowNodes)
            .ThenInclude(fn => (fn as Information).NextNode)
            .SingleOrDefault(f => f.Id == originalFlowId);

        // Check if the existing Flow is null
        if (existingFlow == null)
        {
            return;
        }

        // Remove the existing Flow from the DbContext
        _dbContext.FlowDb.Remove(existingFlow);
        _dbContext.SaveChanges();

        // Step 2: Add the updated Flow to the database to generate new IDs
        _dbContext.FlowDb.Add(updatedFlow);
        _dbContext.SaveChanges();

        // Step 3: Map old IDs to new IDs
        foreach (var node in updatedFlow.FlowNodes)
        {
            switch (node)
            {
                case Question questionNode:
                    var oldQuestionId = idMapQuestion.FirstOrDefault(x => x.Value == 0).Key;
                    idMapQuestion[oldQuestionId] = questionNode.Id; // Update mapping with new ID
                    foreach (var answerOption in questionNode.AnswerNodes)
                    {
                        var oldAnswerOptionId = idAnswerOption.FirstOrDefault(x => x.Value == 0).Key;
                        idAnswerOption[oldAnswerOptionId] = answerOption.Id; // Update mapping with new ID
                    }

                    break;
                case Information informationNode:
                    var oldInfoId = idMapInfo.FirstOrDefault(x => x.Value == 0).Key;
                    idMapInfo[oldInfoId] = informationNode.Id; // Update mapping with new ID
                    break;
            }
        }

        // Step 4: Update references in the flow nodes to use the new IDs
        foreach (var node in updatedFlow.FlowNodes)
        {
            switch (node)
            {
                case Question questionNode:
                    foreach (var answerOption in questionNode.AnswerNodes)
                    {
                        if (answerOption.NextNodeId != null &&
                            idAnswerOption.ContainsKey(answerOption.NextNodeId.Value))
                        {
                            answerOption.NextNodeId =
                                idAnswerOption[answerOption.NextNodeId.Value]; // Update reference with new ID
                        }
                    }

                    break;
                case Information informationNode:
                    if (informationNode.NextNodeId != null &&
                        idMapInfo.TryGetValue(informationNode.NextNodeId.Value, value: out var value))
                    {
                        informationNode.NextNodeId =
                            value; // Update reference with new ID
                    }

                    break;
            }
        }

        // Save the changes to the DbContext
        _dbContext.SaveChanges();

        var subTheme = _dbContext.SubThemeDb.SingleOrDefault(st => st.Id == themeId);
        if (subTheme != null) subTheme.AddFlow(updatedFlow);

        _dbContext.SaveChanges();
    }

    #endregion

    #region IflowNode

    public FlowNode ReadFlowNode(int id)
    {
        return _dbContext.FlowNodeDb.SingleOrDefault(f => f.Id == id);
    }

    public void CreateFlowNode(FlowNode flowNode)
    {
        throw new NotImplementedException();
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

    public IEnumerable<AnswerOption> ReadAllAnswerOptionsByQuestion(int questionId)
    {
        return _dbContext.AnswerOptionDb.Include(a => a.Question).Where(a => a.Question.Id == questionId);
    }

    public void UpdateAnswerOption(AnswerOption answerOption)
    {
        _dbContext.AnswerOptionDb.Update(answerOption);
        _dbContext.SaveChanges();
    }

    #endregion

    #region Note

    public async Task<List<NoteDto>> ReadNotesForGuideAsync(ClaimsPrincipal userPrincipal, int flowId)
    {
        var currentUser = await _userManager.GetUserAsync(userPrincipal);
        var notesData = await _dbContext.NoteDb
            .Join(_dbContext.FlowNodeDb,
                note => note.FlowNodeId,
                flowNode => flowNode.Id,
                (note, flowNode) => new { Note = note, FlowNode = flowNode })
            .Join(_dbContext.FlowDb,
                noteFlowNode => noteFlowNode.FlowNode.FlowId,
                flow => flow.Id,
                (noteFlowNode, flow) => new { NoteFlowNode = noteFlowNode, Flow = flow })
            .Where(n => n.NoteFlowNode.Note.Guide == (Guide)currentUser
                        && n.Flow.Id == flowId)
            .ToListAsync();

        var noteDtos = notesData.Select(n => new NoteDto()
        {
            Note = n.NoteFlowNode.Note,
            FlowNodeName = n.NoteFlowNode.FlowNode is Question q ? q.QuestionName :
                n.NoteFlowNode.FlowNode is Information i ? i.Text :
                "Geen tekst beschikbaar"
        }).ToList();

        return noteDtos;
    }

    public Note ReadNote(int id)
    {
        return _dbContext.NoteDb.Include(n => n.FlowNode).SingleOrDefault(q => q.Id == id);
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

    #endregion

    #region Information

    public Information ReadInformation(int id)
    {
        return _dbContext.InformationDb.SingleOrDefault(i => i.Id == id);
    }

    #endregion

    #region participation

    public Participation ReadParticipation(int id)
    {
        return _dbContext.ParticipationDb.Include(p => p.ParticipationQuestionAnswers)
            .SingleOrDefault(i => i.Id == id);
    }

    public IEnumerable<Participation> ReadAllParticipationsBySubplatform(int subplatformId)
    {
        return _dbContext.ParticipationDb
            .Where(p => _dbContext.ThemeDb
                .Any(t =>
                    t.SubPlatformId == subplatformId &&
                    t.SubThemes.Any(st => st.subThemeFlows.Any(stf => stf.Id == p.FlowId))))
            .ToList();
    }

    public IEnumerable<Participation> ReadAllParticipationsByFlow(int flowId)
    {
        return _dbContext.ParticipationDb.Where(p => p.FlowId == flowId);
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

    #endregion

    #region ParticipationQuestionAnswerOptio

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
        return _dbContext.Guides.Include(g => g.GuideSubthemes).SingleOrDefault(g => g.Id == id);
    }

    public void CreateParticipantEmail(ParticipantEmail participantEmail)
    {
        _dbContext.ParticipantEmails.Add(participantEmail);
        _dbContext.SaveChanges();
    }

    public bool ReadParticipantEmail(string mail, int subThemeId)
    {
        return _dbContext.ParticipantEmails.Any(pe => pe.Email == mail && pe.SubThemeId == subThemeId);
    }

    public IEnumerable<string> ReadAllParticipantEmails(int subThemeId)
    {
        return _dbContext.ParticipantEmails.Where(pe => pe.SubThemeId == subThemeId).Select(pe => pe.Email);
    }
}