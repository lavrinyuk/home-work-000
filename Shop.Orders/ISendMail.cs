namespace Shop.Orders;

public interface ISendMail
{ 
    void Send(string to, string text);
}