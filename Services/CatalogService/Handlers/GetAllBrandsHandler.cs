using CatalogService.Queries;
using CatalogService.Repositories;
using CatalogService.Responses;
using MediatR;
using CatalogService.Mappers;

namespace CatalogService.Handlers
{
    public class GetAllBrandsHandler : IRequestHandler<GetAllBrandsQuery, IList<BrandResponse>>
    {
        private readonly IBrandRepository _brandRepository;

        public GetAllBrandsHandler(IBrandRepository brandRepository)
        {
            _brandRepository = brandRepository;
        }
        public async Task<IList<BrandResponse>> Handle(GetAllBrandsQuery request, CancellationToken cancellationToken)
        {
            var brandList = await _brandRepository.GetAllBrands();
            return brandList.ToResponseList();
        }
    }
}
