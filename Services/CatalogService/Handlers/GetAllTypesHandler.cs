using CatalogService.Queries;
using CatalogService.Repositories;
using CatalogService.Responses;
using MediatR;
using CatalogService.Mappers;

namespace CatalogService.Handlers
{
    public class GetAllTypesHandler : IRequestHandler<GetAllTypesQuery, IList<TypesResponse>>
    {
        private readonly ITypeRepository _typeRepository;

        public GetAllTypesHandler(ITypeRepository typeRepository)
        {
            _typeRepository = typeRepository;
        }
        public async Task<IList<TypesResponse>> Handle(GetAllTypesQuery request, CancellationToken cancellationToken)
        {
            var typesList = await _typeRepository.GetAllTypes();
            return typesList.ToResponseList();
        }
    }
}
