using FluentValidation;

namespace ShopForge.Catalog.Application.Categories.Commands.RenameCategory;

public sealed class RenameCategoryCommandValidator : AbstractValidator<RenameCategoryCommand>
{
    public RenameCategoryCommandValidator()
    {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);
    }
}
