using CatalogService.Responses;
using MediatR;

namespace CatalogService.Queries
{
    public record GetProductByNameQuery(string Name) : IRequest<IList<ProductResponse>>;
}
