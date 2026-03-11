using OrderingService.Entities;

namespace OrderingService.Repositories
{
    public interface IOrderRepository : IAsyncRepository<Order>
    {
        Task<IEnumerable<Order>> GetOrdersByUserName(string userName);
        Task AddOutboxMessageAsync(OutboxMessage outboxMessage);
    }
}
