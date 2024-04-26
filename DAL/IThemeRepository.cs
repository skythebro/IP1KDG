using Domain.Projects;
using Domain.Themes;

namespace DAL;

public interface IThemeRepository
{
    #region Theme

    public Theme ReadTheme(int id);
    public IEnumerable<Theme> ReadAllThemes();
    public void CreateTheme(Theme theme);

    #endregion
    
    #region SubTheme
    
    public SubTheme ReadSubTheme(int id);
    public IEnumerable<SubTheme> ReadAllSubThemes();
    public void CreateSubTheme(SubTheme subTheme);
    public void UpdateSubTheme(SubTheme subTheme);
    public void RemoveSubTheme(SubTheme subTheme);

    #endregion
}