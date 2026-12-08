namespace Shop.Orders;

public class OrderService
{
    private readonly ISaveOrder _table;
    private readonly ISendMail _mail;

    public OrderService(ISaveOrder table, ISendMail mail)
    {
        _table = table;
        _mail = mail;
    }

    public Guid Place(string email, string sku, int qty, decimal price)
    {
        var order = new Order(email);
        order.Add(new OrderLine(sku, qty, price));
        order.Submit();

        _table.Save(order);
        _mail.Send(order.CustomerEmail, "Заказ " + order.Id + " на " + order.Total);
        return order.Id;
    }
}