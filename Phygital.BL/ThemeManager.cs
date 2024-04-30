using Phygital.BL.Validation;
using Phygital.Domain.Themes;
using Phygital.DAL;

namespace Phygital.BL;

public class ThemeManager: IThemeManager
{
    private readonly IThemeRepository _repo;
    private readonly ThemeValidator _themeValidator;
    private readonly SubThemeValidator _subThemeValidator;
    
    public ThemeManager(IThemeRepository repo, ThemeValidator themeValidator, SubThemeValidator subThemeValidator)
    {
        _repo = repo;
        _themeValidator = themeValidator;
        _subThemeValidator = subThemeValidator;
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
        var validation = _subThemeValidator.Validate(subTheme);
        if (validation.IsValid)
        {
            _repo.CreateSubTheme(subTheme);    
        }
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