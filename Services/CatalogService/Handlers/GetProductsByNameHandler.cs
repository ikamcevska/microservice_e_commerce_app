using CatalogService.Queries;
using CatalogService.Repositories;
using CatalogService.Responses;
using MediatR;
using CatalogService.Mappers;

namespace CatalogService.Handlers
{
    public class GetProductByNameHandler : IRequestHandler<GetProductByNameQuery, IList<ProductResponse>>
    {
        private readonly IProductRepository _productRepository;

        public GetProductByNameHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<IList<ProductResponse>> Handle(GetProductByNameQuery request, CancellationToken cancellationToken)
        {
            var productList = await _productRepository.GetProductsByName(request.Name);
            var productResponseList = productList.ToResponseList().ToList();
            return productResponseList;
        }
    }
}
