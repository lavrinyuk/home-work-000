using Shop.Data;
using Shop.Menu;
using Shop.Orders;

// var table = new OrderTable();
// var mail = new Mailbox();

var table = new InMemoryOrderStorage();
var mail = new InMemoryMailbox();

var service = new OrderService(table, mail);
var menu = new ShopMenu(service);

Console.WriteLine(menu.Take("bob@mail.ru", "SKU-1", 2, 500));
Console.WriteLine(menu.Take("aleex@mail.ru", "SKU-2", 0, 500));

Console.WriteLine("Сохранено заказов: " + table.Orders.Count);