using DiscountService.DTOs;
using MediatR;

namespace DiscountService.Commands
{
    public record UpdateDiscountCommand(int Id, string ProductName, string Description, int Amount) : IRequest<CouponDto>;
}
