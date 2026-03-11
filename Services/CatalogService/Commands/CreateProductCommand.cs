using CatalogService.Responses;
using MediatR;

namespace CatalogService.Commands
{
    public class CreateProductCommand : IRequest<ProductResponse>
    {
        public string Name { get; init; }
        public string Summary { get; init; }
        public string Description { get; init; }
        public string ImageFile { get; init; }
        public string BrandId { get; init; }
        public string TypeId { get; init; }
        public decimal Price { get; init; }
    }
}
