using FluentValidation;
using Phygital.BL.Validation;
using Phygital.DAL;
using Phygital.Domain.Platforms;
using Phygital.Domain.Util;

namespace Phygital.BL;

public class PlatformsManager: IPlatformsManager
{
    private readonly IPlatformRepository _platformRepository;
    private readonly SubPlatformValidator _subPlatformValidator;
    
    public PlatformsManager(IPlatformRepository platformRepository, SubPlatformValidator platformValidator)
    {
        _platformRepository = platformRepository;
        _subPlatformValidator = platformValidator;
    }
    
    public SubPlatform GetSubPlatform(int id)
    {
        return _platformRepository.ReadSubPlatform(id);
    }
    
    public SubPlatform GetSubPlatformByName(string name)
    {
        return _platformRepository.ReadSubPlatformByName(name);
    }
    
    public IEnumerable<SubPlatform> GetAllSubPlatforms()
    {
        return _platformRepository.ReadAllSubPlatforms();
    }
    
    public async Task AddSubPlatform(SubPlatform subPlatform)
    {
        var validation = await _subPlatformValidator.ValidateAsync(subPlatform);
        if (!validation.IsValid)
        {
            throw new ValidationException(validation.Errors);
        }
        _platformRepository.CreateSubPlatform(subPlatform);
        AddDefaultPlatformStyle(subPlatform.Id);
    }
    
    public void DeleteSubPlatform(int id)
    {
        var subPlatform = _platformRepository.ReadSubPlatform(id);
        _platformRepository.DeleteSubPlatform(subPlatform);
    }
    
    public int GetSubplatformIdByTheme(int themeId)
    {
        return _platformRepository.ReadSubplatformIdByTheme(themeId);
    }
    
    public int GetSubplatformIdBySubtheme(int subthemeId)
    {
        return _platformRepository.ReadSubplatformIdBySubTheme(subthemeId);
    }
    
    public void AddDefaultPlatformStyle(int subPlatformId)
    {
        var media = new Media();
        _platformRepository.CreateMedia(media);
        PlatformStyle platformStyle = new PlatformStyle(subPlatformId, "#007bff", "#6c757d","Roboto", media.Id);
        _platformRepository.CreatePlatformStyle(platformStyle);
    }
    
    public PlatformStyle GetPlatformStyleBySubPlatform(int subPlatformId)
    {
        return _platformRepository.ReadPlatformStyleBySubPlatform(subPlatformId);
    }
    
    public void ChangeStyle(PlatformStyle style)
    {
        _platformRepository.UpdatePlatformStyle(style);
    }

    public Media GetMediaByPlatformStyle(int id)
    {
        var platformStyle = GetPlatformStyleBySubPlatform(id);
        return _platformRepository.ReadMedia(platformStyle.MediaId);
    }
    
    public void ChangeMedia(Media media)
    {
        _platformRepository.UpdateMedia(media);
    }
}