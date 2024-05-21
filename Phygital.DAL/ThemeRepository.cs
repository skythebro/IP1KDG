using Microsoft.EntityFrameworkCore;
using Phygital.DAL.EF;
using Phygital.Domain.Posts;
using Phygital.Domain.Themes;


namespace Phygital.DAL;

public class ThemeRepository : IThemeRepository
{
    private readonly FlowDbContext _dbContext;

    public ThemeRepository(FlowDbContext context)
    {
        _dbContext = context;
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
        return _dbContext.SubThemeDb.Include(s => s.subThemeFlows).Include(s => s.Reactions)
            .SingleOrDefault(f => f.Id == id);
    }

    public async Task<IEnumerable<SubTheme>> ReadAllSubThemes(int userPlatformId)
    {
        Console.WriteLine("PLATFORMID"+userPlatformId);
        return await _dbContext.SubThemeDb.Include(s => s.Theme)
            .Where(s => s.Theme.SubPlatformId == userPlatformId)
            .Include(s => s.subThemeFlows)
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
        foreach (var flow in subTheme.subThemeFlows.ToList())
        {
            _dbContext.FlowDb.Remove(flow);
            _dbContext.SaveChanges();
        }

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