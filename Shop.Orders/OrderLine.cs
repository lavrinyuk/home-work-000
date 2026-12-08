namespace Shop.Orders;


public class OrderLine
{
    public string Sku { get; }
    public int Qty { get; }
    public decimal Price { get; }

    public OrderLine(string sku, int qty, decimal price)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("Нужен артикул.");
        if (qty <= 0)
            throw new ArgumentOutOfRangeException(nameof(qty));
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price));

        Sku = sku.Trim();
        Qty = qty;
        Price = price;
    }
}