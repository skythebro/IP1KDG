using Microsoft.EntityFrameworkCore;
using Phygital.DAL.EF;
using Phygital.Domain.Flows.FlowComponents;
using Phygital.Domain.Posts;
using Phygital.Domain.Themes;


namespace Phygital.DAL;

public class ThemeRepository: IThemeRepository
{
    private readonly FlowDbContext _dbContext;
    private readonly IFlowNodeRepository _flowNodeRepository;

    public ThemeRepository(FlowDbContext context, IFlowNodeRepository flowNodeRepository)
    {
        _dbContext = context;
        _flowNodeRepository = flowNodeRepository;
    }

    #region Theme

    public Theme ReadTheme(int id)
    {
        return _dbContext.ThemeDb.Include(t => t.SubThemes).SingleOrDefault(f => f.Id == id);
    }
    
    public IEnumerable<Theme> ReadAllThemes(int subPlatformId)
    {
        return _dbContext.ThemeDb.Where(t => t.SubPlatformId == subPlatformId).Include(t => t.SubThemes).ToList();
    }

    public async Task CreateTheme(Theme theme)
    {
            _dbContext.ThemeDb.Add(theme);
            await _dbContext.SaveChangesAsync();
    }
    
    public void UpdateTheme(Theme theme)
    {
        _dbContext.ThemeDb.Update(theme);
        _dbContext.SaveChanges();
    }
    
    public void RemoveTheme(Theme theme)
    {
            _dbContext.Remove(theme);
            _dbContext.SaveChanges();
    }

    #endregion
    
    #region SubTheme

    public SubTheme ReadSubTheme(int id)
    {
        return _dbContext.SubThemeDb.Include(s => s.subThemeFlows).Include(s => s.Reactions).SingleOrDefault(f => f.Id == id);
    }

    public async Task<IEnumerable<SubTheme>> ReadAllSubThemes(int userPlatformId)
    {
        return await _dbContext.SubThemeDb
            .Include(s => s.subThemeFlows)
            .Include(t => t.Theme)
            .Where(s => s.Theme.SubPlatformId == userPlatformId)
            .ToListAsync();
    }
    
    public Task<Theme> ReadThemeByName(string name, int subPlatformId)
    {
        return _dbContext.ThemeDb.SingleOrDefaultAsync(t => t.Name == name && t.SubPlatformId == subPlatformId);
    }

    public async Task CreateSubTheme(SubTheme subTheme)
    {
        _dbContext.SubThemeDb.Add(subTheme);
        await _dbContext.SaveChangesAsync();
    }

    public void UpdateSubTheme(SubTheme subTheme)
    {
        _dbContext.SubThemeDb.Update(subTheme);
        _dbContext.SaveChanges();
    }

    public void RemoveSubTheme(SubTheme subTheme)
    {
        var mails = _dbContext.ParticipantEmails.Where(p => p.SubThemeId == subTheme.Id).ToList();
        var reactionPosts = _dbContext.ReactionPostsDb.Where(rp => rp.SubThemeId == subTheme.Id).ToList();

        _dbContext.ParticipantEmails.RemoveRange(mails);
        _dbContext.SaveChanges();

        foreach (var flow in subTheme.subThemeFlows.ToList())
        {
            // Retrieve all FlowNodes that reference the flow
            var flowNodes = _dbContext.FlowNodeDb.Where(fn => fn.FlowId == flow.Id).ToList();

            // Remove each FlowNode
            foreach (var flowNode in flowNodes)
            {
                // If the FlowNode is a Question, remove its AnswerOptions
                if (flowNode is Question question)
                {
                    var answerOptions = _dbContext.AnswerOptionDb.Where(ao => ao.QuestionId == question.Id).ToList();
                    _dbContext.AnswerOptionDb.RemoveRange(answerOptions);
                }

                // If the FlowNode is an Information, remove it
                if (flowNode is Information information)
                {
                    _dbContext.InformationDb.Remove(information);
                }

                _dbContext.FlowNodeDb.Remove(flowNode);
            }
            _dbContext.SaveChanges();

            // Now remove the flow
            _dbContext.FlowDb.Remove(flow);
        }
        _dbContext.SaveChanges();

        foreach (var reactionPost in reactionPosts)
        {
            _dbContext.ReactionPostsDb.Remove(reactionPost);
        }
        _dbContext.SaveChanges();
        
        // Retrieve all Guides that reference the subTheme
        var guides = _dbContext.Guides.Where(g => g.SubThemeId == subTheme.Id).ToList();

        // Set SubPlatformId to null for each Guide
        foreach (var guide in guides)
        {
            guide.SubThemeId = null;
        }
        _dbContext.SaveChanges();

        _dbContext.SubThemeDb.Remove(subTheme);
        _dbContext.SaveChanges();
    }
    #endregion
    
    #region Reaction
    
    public async Task CreateReaction(ReactionPost reaction)
    {
        _dbContext.ReactionPostsDb.Add(reaction);
        await _dbContext.SaveChangesAsync();
    }
    
    #endregion
}