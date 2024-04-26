using Phygital.Domain.Projects;
using Phygital.Domain.Themes;
using Phygital.DAL;

namespace Phygital.BL;

public class ThemeManager: IThemeManager
{
    private readonly IThemeRepository _repo;
    
    public ThemeManager(IThemeRepository repo)
    {
        _repo = repo;
    }

    #region Theme

    public Theme GetTheme(int id)
    {
        return _repo.ReadTheme(id);
    }
    
    public IEnumerable<Theme> GetAllThemes()
    {
        return _repo.ReadAllThemes();
    }
    
    
    public void AddTheme(Theme theme)
    {
        _repo.CreateTheme(theme);
    }

    #endregion

    #region SubTheme
    
    public SubTheme GetSubTheme(int id)
    {
        return _repo.ReadSubTheme(id);
    }

    public Task<IEnumerable<SubTheme>> GetAllSubThemes()
    {
        return _repo.ReadAllSubThemes();

    }

    public void AddSubTheme(SubTheme subTheme)
    {
        _repo.CreateSubTheme(subTheme);
    }

    public void ChangeSubTheme(SubTheme subTheme)
    {
        _repo.UpdateSubTheme(subTheme);
    }

    public void DeleteSubTheme(SubTheme subTheme)
    {
        _repo.RemoveSubTheme(subTheme);
    }
    
    #endregion
}