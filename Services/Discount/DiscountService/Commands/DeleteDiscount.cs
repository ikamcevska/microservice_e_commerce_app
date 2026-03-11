using MediatR;

namespace DiscountService.Commands
{
    public record DeleteDiscountCommand(string ProductName) : IRequest<bool>;
}
