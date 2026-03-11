using CatalogService.Responses;
using MediatR;

namespace CatalogService.Queries
{
    public record GetProductByBrandQuery(string BrandName) : IRequest<IList<ProductResponse>>;
}
