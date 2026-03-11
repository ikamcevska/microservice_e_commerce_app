using CatalogService.Queries;
using CatalogService.Repositories;
using CatalogService.Responses;
using MediatR;
using CatalogService.Mappers;
namespace CatalogService.Handlers
{
    public class GetProductByBrandHandler : IRequestHandler<GetProductByBrandQuery, IList<ProductResponse>>
    {
        private readonly IProductRepository _productRepository;

        public GetProductByBrandHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<IList<ProductResponse>> Handle(GetProductByBrandQuery request, CancellationToken cancellationToken)
        {
            var productList = await _productRepository.GetProductsByBrand(request.BrandName);
            return productList.ToResponseList().ToList();
        }
    }
}
