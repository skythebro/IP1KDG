using Amazon.S3;
using Amazon.S3.Transfer;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Phygital.BL.Validation;
using Phygital.Domain.Themes;
using Phygital.DAL;
using Phygital.DAL.EF;
using Phygital.Domain.Posts;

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
    
    public async Task<Theme> GetThemeByName(string name)
    {
        return await _repo.ReadThemeByName(name);
    }
    
    public async Task AddTheme(Theme theme)
    {
            var validation = await _themeValidator.ValidateAsync(theme);
            // If validation fails
            if (!validation.IsValid)
            {
                // Handle validation errors as needed
                // For example, you could throw an exception, log errors, or return validation results
                throw new ValidationException(validation.Errors);
            }

            // If validation succeeds, proceed with adding the theme to the repository
            await _repo.CreateTheme(theme);
    }
    
    public void ChangeTheme(Theme theme)
    {
        _repo.UpdateTheme(theme);
    }
    
    public void DeleteTheme(int id)
    {
        // Fetch the theme with the given ID from your database
        Theme theme = GetTheme(id);

        if (theme != null)
        {
            // Delete all SubThemes linked to the Theme
            foreach (var subTheme in theme.SubThemes.ToList())
            {
                DeleteSubTheme(subTheme);
            }

            // Delete the Theme
            _repo.RemoveTheme(theme);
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

    #region 

    public async Task AddReaction(ReactionPost reaction)
    {
        await _repo.CreateReaction(reaction);
    }

    /*public async Task<string> UploadImageToS3Async(IFormFile image)
    {
        var client = new AmazonS3Client(Amazon.RegionEndpoint.EUCentral1);
        var fileTransferUtility = new TransferUtility(client);

        // Create a unique name for the image
        var keyName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);

        // Upload the image to S3
        await fileTransferUtility.UploadAsync(image.OpenReadStream(), "your-bucket-name", keyName);

        // Return the URL of the image
        return $"https://myapp-user-images.s3.amazonaws.com/{keyName}";
    }*/
    public async Task<string> UploadImageToS3Async(IFormFile image)
    {
        var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
        if (!Directory.Exists(uploads))
        {
            Directory.CreateDirectory(uploads);
        }

        var filePath = Path.Combine(uploads, image.FileName);
        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await image.CopyToAsync(fileStream);
        }

        // Return the relative path of the image
        return $"/images/{image.FileName}";
    }

    #endregion
}