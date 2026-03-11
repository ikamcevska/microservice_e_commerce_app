using MediatR;

namespace CatalogService.Commands
{
    public record DeleteProductByIdCommand(string Id) : IRequest<bool>;
}
