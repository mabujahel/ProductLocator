using MediatR;
using ProductLocator.Application.Products.Dtos;

namespace ProductLocator.Application.Products.Commands;

public record CreateProductCommand(
    string NameAr,
    string NameEn,
    string? DescriptionAr,
    string? DescriptionEn,
    string? Code,
    int CategoryId,
    int? BrandId,
    bool IsFeatured,
    string? MetaTitleAr,
    string? MetaTitleEn,
    string? MetaDescriptionAr,
    string? MetaDescriptionEn
) : IRequest<ProductDto>;
