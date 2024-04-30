using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Phygital.DAL.EF;
using Phygital.Domain.Themes;

namespace Phygital.BL.Validation;

public class SubThemeValidator : AbstractValidator<SubTheme>
{
    private readonly FlowDbContext _context;

    public SubThemeValidator(FlowDbContext context)
    {
        _context = context;
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required").MaximumLength(50)
            .WithMessage("Name must be less than 50 characters").MustAsync(BeUniqueName)
            .WithMessage("Name already exists");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required").MaximumLength(100)
            .WithMessage("Description must be less than 100 characters");
        RuleFor(x => x.Content).NotEmpty().WithMessage("Content is required").MaximumLength(500)
            .WithMessage("Content must be less then 500 characters");
    }

    private async Task<bool> BeUniqueName(string name, CancellationToken token)
    {
        return await _context.SubThemeDb.AllAsync(subTheme => subTheme.Name != name, token);
    }
}