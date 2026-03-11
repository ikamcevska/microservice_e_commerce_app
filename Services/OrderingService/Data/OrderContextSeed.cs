using OrderingService.Entities;

namespace OrderingService.Data
{
    public class OrderContextSeed
    {
        public static async Task SeedAsync(OrderContext orderContext, ILogger<OrderContextSeed> logger)
        {
            if (!orderContext.Orders.Any())
            {
                orderContext.Orders.AddRange(GetOrders());
                await orderContext.SaveChangesAsync();
                logger.LogInformation($"Ordering Database: {typeof(OrderContext).Name} seeded!!!");
            }
        }

        private static IEnumerable<Order> GetOrders()
        {
            return new List<Order>
            {
                new()
                {
                    UserName = "ivana",
                    FirstName = "Ivana",
                    LastName = "Kamchevska",
                    EmailAddress = "ivana@gmail.com",
                    AddressLine = "Partizanski Odredi",
                    Country = "Macedonia",
                    TotalPrice = 750,
                    State = "GB",
                    ZipCode = "1000",

                    CardName = "Visa",
                    CardNumber = "4111111111111111",
                    CreatedBy = "Ivana",
                    Expiration = "12/27",
                    Cvv = "123",
                    PaymentMethod = 1,
                    LastModifiedBy = "Ivana",
                    LastModifiedDate = new DateTime(),
                }
            };
        }
    }
}
