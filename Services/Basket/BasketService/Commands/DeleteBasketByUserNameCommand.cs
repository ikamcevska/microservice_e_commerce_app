using MediatR;

namespace BasketService.Commands
{
    public record DeleteBasketByUserNameCommand(string userName) : IRequest<Unit>;
}
