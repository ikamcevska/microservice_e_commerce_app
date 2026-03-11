using MediatR;
using OrderingService.DTOs;

namespace OrderingService.Queries
{
    public record GetOrderList(string UserName) : IRequest<List<OrderDto>>;
}
