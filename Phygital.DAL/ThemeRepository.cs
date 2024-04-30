using Microsoft.EntityFrameworkCore;
using Phygital.DAL.EF;
using Phygital.Domain.Themes;

namespace Phygital.DAL;

public class ThemeRepository: IThemeRepository
{
    private readonly FlowDbContext _dbContext;

    public ThemeRepository(FlowDbContext context)
    {
        _dbContext = context;
    }

    #region Theme

    public Theme ReadTheme(int id)
    {
        return _dbContext.ThemeDb.SingleOrDefault(f => f.Id == id);
    }
    
    public IEnumerable<Theme> ReadAllThemes()
    {
        return _dbContext.ThemeDb;
    }

    public async Task CreateTheme(Theme theme)
    {
            _dbContext.ThemeDb.Add(theme);
            await _dbContext.SaveChangesAsync();
    }

    #endregion
    
    #region SubTheme

    public SubTheme ReadSubTheme(int id)
    {
        return _dbContext.SubThemeDb.Include(s => s.subThemeFlows).SingleOrDefault(f => f.Id == id);
    }

    public async Task<IEnumerable<SubTheme>> ReadAllSubThemes()
    {
        return await _dbContext.SubThemeDb.Include(s => s.subThemeFlows).Include(t => t.Theme).ToListAsync();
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
        _dbContext.SubThemeDb.Remove(subTheme);
        _dbContext.SaveChanges();
    }
    

    #endregion
}