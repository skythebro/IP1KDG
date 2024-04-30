using Phygital.BL.Validation;
using Phygital.Domain.Themes;
using Phygital.DAL;
using Phygital.DAL.EF;

namespace Phygital.BL;

public class ThemeManager: IThemeManager
{
    private readonly IThemeRepository _repo;
    private readonly ThemeValidator _themeValidator;
    private readonly SubThemeValidator _subThemeValidator;
    
    public ThemeManager(IThemeRepository repo, SubThemeValidator subThemeValidator, FlowDbContext context)
    {
        _repo = repo;
        _themeValidator = new ThemeValidator(context);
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
    
    
    public async Task AddTheme(Theme theme)
    {
            var validation = await _themeValidator.ValidateAsync(theme);
            if (validation.IsValid)
            {
                await _repo.CreateTheme(theme);
            }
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

    public async Task AddSubTheme(SubTheme subTheme)
    {
        var validation = await _subThemeValidator.ValidateAsync(subTheme);
        if (validation.IsValid)
        {
            await _repo.CreateSubTheme(subTheme);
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