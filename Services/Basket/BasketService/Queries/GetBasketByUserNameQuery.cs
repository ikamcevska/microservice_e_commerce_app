using BasketService.Responses;
using MediatR;

namespace BasketService.Queries
{
    public record GetBasketByUserNameQuery(string UserName) : IRequest<ShoppingCartResponse>;
}
