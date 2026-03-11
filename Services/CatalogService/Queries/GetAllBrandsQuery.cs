using CatalogService.Responses;
using MediatR;

namespace CatalogService.Queries
{
    public record GetAllBrandsQuery : IRequest<IList<BrandResponse>>
    {
    }
}
