using Microsoft.EntityFrameworkCore;
using Phygital.DAL.EF;
using Phygital.Domain.Platforms;
using Phygital.Domain.Util;

namespace Phygital.DAL;

public class PlatformRepository: IPlatformRepository
{
    private readonly FlowDbContext _dbContext;

    public PlatformRepository(FlowDbContext context)
    {
        _dbContext = context;
    }

    #region SubPlatforms

    public SubPlatform ReadSubPlatform(int id)
    {
        return _dbContext.SubPlatformDb.SingleOrDefault(f => f.Id == id);
    }
    
    public SubPlatform ReadSubPlatformByName(string name)
    {
        return _dbContext.SubPlatformDb.SingleOrDefault(f => f.Name == name);
    }
    
    public IEnumerable<SubPlatform> ReadAllSubPlatforms()
    {
        return _dbContext.SubPlatformDb
            .Include(sp => sp.PlatformStyle)
            .ThenInclude(ps => ps.Logo)
            .ToList();
    }
    
    public void CreateSubPlatform(SubPlatform subPlatform)
    {
        _dbContext.SubPlatformDb.Add(subPlatform);
        _dbContext.SaveChanges();
    }
    
    public void DeleteSubPlatform(SubPlatform subPlatform)
    {
        _dbContext.SubPlatformDb.Remove(subPlatform);
        _dbContext.SaveChanges();
    }
    
    public int ReadSubplatformIdByTheme(int themeId)
    {
        return _dbContext.SubPlatformDb
            .SingleOrDefault(f => f.Themes.Any(t => t.Id == themeId))?.Id ?? 0;    }
    
    public int ReadSubplatformIdBySubTheme(int subthemeId)
    {
        return _dbContext.SubPlatformDb
            .SingleOrDefault(f => f.Themes.Any(t => t.SubThemes.Any(s => s.Id == subthemeId)))?.Id ?? 0;
    }

    #endregion
    
    #region subPlatformsStyles

    public void CreatePlatformStyle(PlatformStyle style)
    {
        _dbContext.PlatformStyleDb.Add(style);
        _dbContext.SaveChanges();
    }
    
    public PlatformStyle ReadPlatformStyleBySubPlatform(int subPlatformId)
    {
        return _dbContext.PlatformStyleDb.SingleOrDefault(f => f.SubPlatformId == subPlatformId);
    }
    
    public void UpdatePlatformStyle(PlatformStyle style)
    {
        _dbContext.PlatformStyleDb.Update(style);
        _dbContext.SaveChanges();
    }

    public void CreateMedia(Media media)
    {
        _dbContext.MediaDb.Add(media);
        _dbContext.SaveChanges();
    }
    
    public Media ReadMedia(int id)
    {
        return _dbContext.MediaDb.SingleOrDefault(f => f.Id == id);
    }
    
    public void UpdateMedia(Media media)
    {
        _dbContext.MediaDb.Update(media);
        _dbContext.SaveChanges();
    }

    #endregion
}