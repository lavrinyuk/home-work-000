using System.Security.Cryptography;
using Shop.Orders;
namespace Shop.Data;

public class OrderTable : ISaveOrder
{
    public List<string> Inserts { get; } = new();
    public void Save(Order order)
    {
        Inserts.Add(
            "insert into orders(id, email, total) values " +
            $"('{order.Id}', '{order.CustomerEmail}', {order.Total})");
    }
}