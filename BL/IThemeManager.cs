using Domain.Projects;
using Domain.Themes;

namespace BL;

public interface IThemeManager
{
    #region Theme

    public Theme GetTheme(int id);
    public IEnumerable<Theme> GetAllThemes();
    public void AddTheme(Theme theme);

    #endregion
    
    
    #region SubTheme
    
    public SubTheme GetSubTheme(int id);
    public IEnumerable<SubTheme> GetAllSubThemes();
    public void AddSubTheme(SubTheme subTheme);
    public void ChangeSubTheme(SubTheme subTheme);
    public void DeleteSubTheme(SubTheme subTheme);

    #endregion
}