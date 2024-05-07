using FluentValidation;
using Phygital.BL.Validation;
using Phygital.DAL;
using Phygital.Domain.Platforms;

namespace Phygital.BL;

public class PlatformsManager: IPlatformsManager
{
    private readonly IPlatformRepository _platformReposiry;
    private readonly SubPlatformValidator _subPlatformValidator;
    
    public PlatformsManager(IPlatformRepository platformReposiry, SubPlatformValidator platformValidator)
    {
        _platformReposiry = platformReposiry;
        _subPlatformValidator = platformValidator;
    }
    
    public SubPlatform GetSubPlatform(int id)
    {
        return _platformReposiry.ReadSubPlatform(id);
    }
    
    public SubPlatform GetSubPlatformByName(string name)
    {
        return _platformReposiry.ReadSubPlatformByName(name);
    }
    
    public IEnumerable<SubPlatform> GetAllSubPlatforms()
    {
        return _platformReposiry.ReadAllSubPlatforms();
    }
    
    public async Task AddSubPlatform(SubPlatform subPlatform)
    {
        var validation = await _subPlatformValidator.ValidateAsync(subPlatform);
        if (!validation.IsValid)
        {
            throw new ValidationException(validation.Errors);
        }
        _platformReposiry.CreateSubPlatform(subPlatform);
    }
    
    public void DeleteSubPlatform(int id)
    {
        var subPlatform = _platformReposiry.ReadSubPlatform(id);
        _platformReposiry.DeleteSubPlatform(subPlatform);
    }
}