using MediatR;
using ShopForge.BuildingBlocks.Domain;

namespace ShopForge.Catalog.Application.Categories.Commands.RenameCategory;

public sealed record RenameCategoryCommand(Guid Id, string Name) : IRequest<Result>;
