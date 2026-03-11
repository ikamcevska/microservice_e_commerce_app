using CatalogService.Queries;
using CatalogService.Repositories;
using CatalogService.Responses;
using CatalogService.Specifications;
using MediatR;
using CatalogService.Mappers;

namespace CatalogService.Handlers
{
    public class GetAllProductsHandler : IRequestHandler<GetAllProductsQuery, Pagination<ProductResponse>>
    {
        private readonly IProductRepository _productRepository;

        public GetAllProductsHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<Pagination<ProductResponse>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            var productList = await _productRepository.GetProducts(request.CatalogSpecParams);
            var productResponseList = productList.ToResponse();
            return productResponseList;
        }
    }
}
