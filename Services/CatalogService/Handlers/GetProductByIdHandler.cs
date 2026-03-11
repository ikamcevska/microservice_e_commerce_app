using CatalogService.Queries;
using CatalogService.Repositories;
using CatalogService.Responses;
using MediatR;
using CatalogService.Mappers;

namespace CatalogService.Handlers
{
    public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductResponse>
    {
        private readonly IProductRepository _productRepository;

        public GetProductByIdHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<ProductResponse> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetProduct(request.Id);
            var productResponse = product.ToResponse();
            return productResponse;
        }
    }
}
