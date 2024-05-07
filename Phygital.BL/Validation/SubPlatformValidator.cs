using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Phygital.DAL.EF;
using Phygital.Domain.Platforms;

namespace Phygital.BL.Validation;

public class SubPlatformValidator: AbstractValidator<SubPlatform>
{
    private readonly FlowDbContext _context;

    public SubPlatformValidator(FlowDbContext context)
    {
        _context = context;
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required").MaximumLength(50)
            .WithMessage("Name must be less than 50 characters").MustAsync(BeUniqueName)
            .WithMessage("Name already exists");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required").MaximumLength(100)
            .WithMessage("Description must be less than 100 characters");
    }

    private async Task<bool> BeUniqueName(string name, CancellationToken token)
    {
        return await _context.SubPlatformDb.AllAsync(sp => sp.Name != name, token);
    }
}