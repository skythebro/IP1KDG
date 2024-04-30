using Phygital.Domain.Themes;

namespace Phygital.DAL;

public interface IThemeRepository
{
    #region Theme

    public Theme ReadTheme(int id);
    public IEnumerable<Theme> ReadAllThemes();
    public Task CreateTheme(Theme theme);

    #endregion
    
    #region SubTheme
    
    public SubTheme ReadSubTheme(int id);
    Task<IEnumerable<SubTheme>> ReadAllSubThemes();
    public Task CreateSubTheme(SubTheme subTheme);
    public void UpdateSubTheme(SubTheme subTheme);
    public void RemoveSubTheme(SubTheme subTheme);

    #endregion
}