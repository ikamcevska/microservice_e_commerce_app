using BasketService.Responses;
using MediatR;
using BasketService.DTOs;

namespace BasketService.Commands
{
    public record CreateShoppingCartCommand(string UserName, List<CreateShoppingCartItemDto> Items) : IRequest<ShoppingCartResponse>;


}
