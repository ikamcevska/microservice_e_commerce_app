using MediatR;
using DiscountService.DTOs;

namespace DiscountService.Queries
{
    public record GetDiscountQuery(string productName) : IRequest<CouponDto>;
}
