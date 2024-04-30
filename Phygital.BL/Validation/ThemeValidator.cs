using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Phygital.DAL.EF;
using Phygital.Domain.Themes;

namespace Phygital.BL.Validation;

public class ThemeValidator : AbstractValidator<Theme>
{
    private readonly FlowDbContext _context;

    public ThemeValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required").MaximumLength(50)
            .WithMessage("Name must be less than 50 characters").MustAsync(BeUniqueName)
            .WithMessage("Name already exists");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required").MaximumLength(100)
            .WithMessage("Description must be less than 100 characters");
        RuleFor(x => x.State).NotEmpty().WithMessage("State is required");
    }

    private async Task<bool> BeUniqueName(string name, CancellationToken token)
    {
        return await _context.ThemeDb.AllAsync(theme => theme.Name != name, token);
    }
}