using Phygital.Domain.Themes;
using Phygital.Domain.Users;

namespace Phygital.DAL;

public interface IUserRepository
{
    public IEnumerable<Guide> ReadGuideNotLinkedToSubplatform(int subplatformId, int subThemeId);
    public IEnumerable<Guide> ReadGuideLinkedToSubplatform(int subplatformId, int subThemeId);
    public void CreateGuideSubTheme(GuideSubTheme gst);
    public void DeleteGuideSubTheme(string guideId, int subThemeId);
    public void DeleteGuideSubThemesByGuideId(string guideId);
}