namespace Shop.Orders;

public sealed class Order
{
    private readonly List<OrderLine> _lines = new();

    public Guid Id { get; } = Guid.NewGuid();
    public string CustomerEmail { get; }
    public bool IsSubmitted { get; private set; }
    public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();
    public decimal Total => _lines.Sum(x => x.Price * x.Qty);

    public Order(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Это не похоже на почту.");
        CustomerEmail = email.Trim();
    }

    public void Add(OrderLine line)
    {
        if (IsSubmitted)
            throw new InvalidOperationException("Заказ уже уехал.");
        _lines.Add(line);
    }

    public void Submit()
    {
        if (_lines.Count == 0)
            throw new InvalidOperationException("Пустой заказ отправлять некуда.");
        IsSubmitted = true;
    }
}