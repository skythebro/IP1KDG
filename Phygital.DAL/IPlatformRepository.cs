using Phygital.Domain.Platforms;

namespace Phygital.DAL;

public interface IPlatformRepository
{
    public SubPlatform ReadSubPlatform(int id);
    public SubPlatform ReadSubPlatformByName(string name);
    public IEnumerable<SubPlatform> ReadAllSubPlatforms();
    public void CreateSubPlatform(SubPlatform subPlatform);
    public void DeleteSubPlatform(SubPlatform subPlatform);
}