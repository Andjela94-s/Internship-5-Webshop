using System.Text;
using WebshopApp.Data;
using WebshopApp.Menus;
using WebshopApp.Services;

Console.OutputEncoding = Encoding.UTF8;

var itemService = new ItemService();
var orderService = new OrderService();
SeedData.Initialize(itemService, orderService);

var mainMenu = new MainMenu(itemService, orderService);
mainMenu.Display();