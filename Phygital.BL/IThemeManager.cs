using Microsoft.AspNetCore.Http;
using Phygital.Domain.Posts;
using Phygital.Domain.Themes;

namespace Phygital.BL;

public interface IThemeManager
{
    #region Theme

    public Theme GetTheme(int id);
    public IEnumerable<Theme> GetThemesBySubPlatform(int subPlatformId);
    public Task<Theme> GetThemeByName(string name, int subPlatformId);
    public Task AddTheme(Theme theme);
    public void ChangeTheme(Theme theme);
    public void DeleteTheme(int id);

    #endregion
    
    #region SubTheme
    
    public SubTheme GetSubTheme(int id);
    public IEnumerable<SubTheme> GetSubThemesLinkedToguide(string id);
    Task<IEnumerable<SubTheme>> GetSubThemesByUserPlatformId(int userPlatformId);
    public Task AddSubTheme(SubTheme subTheme);
    public void ChangeSubTheme(SubTheme subTheme);
    public void DeleteSubTheme(SubTheme subTheme);

    #endregion

    #region Reaction

    public Task AddReaction(ReactionPost reaction);

    #endregion

    Task<string> UploadImageToS3Async(IFormFile image);
}