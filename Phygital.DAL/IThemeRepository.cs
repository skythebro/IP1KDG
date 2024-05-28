using Phygital.Domain.Posts;
using Phygital.Domain.Themes;

namespace Phygital.DAL;

public interface IThemeRepository
{
    #region Theme

    public Theme ReadTheme(int id);
    public IEnumerable<Theme> ReadAllThemes(int subPlatformId);
    Task<Theme> ReadThemeByName(string name, int subPlatformId);
    public Task CreateTheme(Theme theme);
    public void UpdateTheme(Theme theme);
    public void RemoveTheme(Theme theme);

    #endregion
    
    #region SubTheme
    
    public SubTheme ReadSubTheme(int id);
    public IEnumerable<SubTheme> ReadSubthemesLinkedToGuide(string id);
    Task<IEnumerable<SubTheme>> ReadAllSubThemes(int userPlatformId);
    public Task CreateSubTheme(SubTheme subTheme);
    public void UpdateSubTheme(SubTheme subTheme);
    public void RemoveSubTheme(SubTheme subTheme);

    #endregion

    #region Reaction

    public Task CreateReaction(ReactionPost reaction);

    #endregion
}