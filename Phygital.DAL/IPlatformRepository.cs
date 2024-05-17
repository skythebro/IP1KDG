using Phygital.Domain.Platforms;
using Phygital.Domain.Util;

namespace Phygital.DAL;

public interface IPlatformRepository
{

    #region SubPlatforms

    public SubPlatform ReadSubPlatform(int id);
    public SubPlatform ReadSubPlatformByName(string name);
    public IEnumerable<SubPlatform> ReadAllSubPlatforms();
    public void CreateSubPlatform(SubPlatform subPlatform);
    public void DeleteSubPlatform(SubPlatform subPlatform);
    public int ReadSubplatformIdByTheme(int themeId);
    public int ReadSubplatformIdBySubTheme(int subthemeId);

    #endregion

    #region subPlatformsStyles

    public PlatformStyle ReadPlatformStyleBySubPlatform(int subPlatformId);
    public void CreatePlatformStyle(PlatformStyle style);
    public void UpdatePlatformStyle(PlatformStyle style);
    public void CreateMedia(Media media);
    public Media ReadMedia(int id);
    public void UpdateMedia(Media media);

    #endregion

}