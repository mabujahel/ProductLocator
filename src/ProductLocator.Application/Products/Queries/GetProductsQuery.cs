using MediatR;
using Microsoft.EntityFrameworkCore;
using ProductLocator.Application.Common;
using ProductLocator.Application.Products.Dtos;
using ProductLocator.Domain.Enums;

namespace ProductLocator.Application.Products.Queries;

public record GetProductsQuery(
    string? Search = null,
    int? CategoryId = null,
    int? BrandId = null,
    string? City = null,
    AvailabilityStatus? Status = null,
    bool? IsFeatured = null,
    int Page = 1,
    int PageSize = 12
) : IRequest<PagedResult<ProductDto>>;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PagedResult<ProductDto>>
{
    private readonly IProductQueryService _svc;
    public GetProductsQueryHandler(IProductQueryService svc) => _svc = svc;

    public Task<PagedResult<ProductDto>> Handle(GetProductsQuery req, CancellationToken ct)
        => _svc.GetProductsAsync(req, ct);
}

public interface IProductQueryService
{
    Task<PagedResult<ProductDto>> GetProductsAsync(GetProductsQuery query, CancellationToken ct);
    Task<ProductDto?> GetProductByIdAsync(int id, CancellationToken ct);
    Task<ProductDto?> GetProductBySlugAsync(string slug, CancellationToken ct);
    Task<List<ProductDto>> GetFeaturedAsync(int count, CancellationToken ct);
    Task<List<ProductDto>> GetLatestAsync(int count, CancellationToken ct);
}
