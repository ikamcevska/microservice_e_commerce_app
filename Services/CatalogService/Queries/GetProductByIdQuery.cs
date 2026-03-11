using CatalogService.Responses;
using MediatR;

namespace CatalogService.Queries
{
    public record GetProductByIdQuery(string Id) : IRequest<ProductResponse>
    {
    }
}
