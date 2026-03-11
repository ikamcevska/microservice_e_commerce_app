using CatalogService.Responses;
using CatalogService.Specifications;
using MediatR;

namespace CatalogService.Queries
{
    public record GetAllProductsQuery(CatalogSpecParams CatalogSpecParams) : IRequest<Pagination<ProductResponse>>
    {
    }
}
