using Microsoft.EntityFrameworkCore;
using Phygital.DAL.EF;
using Phygital.Domain.Projects;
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
        return _dbContext.ThemeDB.SingleOrDefault(f => f._id == id);
    }
    
    public IEnumerable<Theme> ReadAllThemes()
    {
        return _dbContext.ThemeDB;
    }

    public void CreateTheme(Theme theme)
    {
        _dbContext.ThemeDB.Add(theme);
        _dbContext.SaveChanges();
    }

    #endregion
    
    #region SubTheme

    public SubTheme ReadSubTheme(int id)
    {
        return _dbContext.subThemeDb.Include(s => s.subThemeFlows).SingleOrDefault(f => f._id == id);
    }

    public async Task<IEnumerable<SubTheme>> ReadAllSubThemes()
    {
        return await _dbContext.subThemeDb.Include(s => s.subThemeFlows).Include(t => t.Theme).ToListAsync();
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
}