using Shop.Orders;
namespace Shop.Data;

public class Mailbox : ISendMail
{
    public List<string> Sent { get; } = new();

    public void Send(string to, string text) => Sent.Add(to + ": " + text);
}