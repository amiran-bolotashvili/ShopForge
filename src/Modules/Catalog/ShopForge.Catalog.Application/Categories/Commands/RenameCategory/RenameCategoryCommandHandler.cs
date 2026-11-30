using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopForge.BuildingBlocks.Domain;
using ShopForge.Catalog.Application.Abstractions;
using ShopForge.Catalog.Domain.Categories;

namespace ShopForge.Catalog.Application.Categories.Commands.RenameCategory;

public sealed class RenameCategoryCommandHandler(ICatalogDbContext db)
    : IRequestHandler<RenameCategoryCommand, Result>
{
    public async Task<Result> Handle(RenameCategoryCommand request, CancellationToken ct)
    {
        var category = await db.Categories
            .Where(c => c.Id == request.Id)
            .FirstOrDefaultAsync(ct);

        if (category is null)
            return Result.Failure(CategoryErrors.NotFound);

        var newName = CategoryName.Create(request.Name).Value;

        category.Rename(newName);
        await db.SaveChangesAsync(ct);

        return Result.Success();
    }
}
