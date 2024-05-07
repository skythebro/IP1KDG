using Phygital.Domain.Platforms;
using Phygital.Domain.Util;

namespace Phygital.BL;

public interface IPlatformsManager
{
    #region subplatforms

    public SubPlatform GetSubPlatform(int id);
    public SubPlatform GetSubPlatformByName(string name);
    public IEnumerable<SubPlatform> GetAllSubPlatforms();
    public Task AddSubPlatform(SubPlatform subPlatform);
    public void DeleteSubPlatform(int id);

    #endregion

    #region subPlatformsStyles

    public PlatformStyle GetPlatformStyleBySubPlatform(int subPlatformId);
    public void ChangeStyle (PlatformStyle style);
    public Media GetMediaByPlatformStyle(int id);
    public void ChangeMedia(Media media);

    #endregion
}