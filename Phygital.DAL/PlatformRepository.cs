using Phygital.DAL.EF;
using Phygital.Domain.Platforms;

namespace Phygital.DAL;

public class PlatformRepository: IPlatformRepository
{
    private readonly FlowDbContext _dbContext;

    public PlatformRepository(FlowDbContext context)
    {
        _dbContext = context;
    }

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
        return _dbContext.SubPlatformDb.ToList();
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
}