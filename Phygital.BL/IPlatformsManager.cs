using Phygital.Domain.Platforms;

namespace Phygital.BL;

public interface IPlatformsManager
{
    public SubPlatform GetSubPlatform(int id);
    public SubPlatform GetSubPlatformByName(string name);
    public IEnumerable<SubPlatform> GetAllSubPlatforms();
    public Task AddSubPlatform(SubPlatform subPlatform);
    public void DeleteSubPlatform(int id);
}