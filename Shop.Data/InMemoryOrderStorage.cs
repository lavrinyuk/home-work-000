using Shop.Orders;

namespace Shop.Data;

public class InMemoryOrderStorage : ISaveOrder
{
    public List<Order> Orders { get; } = new();
    public void Save(Order order) => Orders.Add(order);
}