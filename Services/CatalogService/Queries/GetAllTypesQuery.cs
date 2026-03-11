using CatalogService.Responses;
using MediatR;

namespace CatalogService.Queries
{
    public record GetAllTypesQuery : IRequest<IList<TypesResponse>>
    {
    }

}
