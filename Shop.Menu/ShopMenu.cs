using Shop.Orders;

namespace Shop.Menu;

public class ShopMenu
{
    private readonly OrderService _orders;

    public ShopMenu(OrderService orders) => _orders = orders;

    public string Take(string email, string sku, int qty, decimal price)
    {
        try
        {
            var id = _orders.Place(email, sku, qty, price);
            return "Приняли " + id;
        }
        catch (Exception e)
        {
            return "Не вышло: " + e.Message;
        }
    }
}