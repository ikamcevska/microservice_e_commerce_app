using MediatR;
using BasketService.DTOs;
namespace BasketService.Commands
    
{
    public record BasketCheckoutCommand(BasketCheckoutDto Dto):IRequest<Unit>;
    
}
