using System.Text;
using WebshopApp.Data;
using WebshopApp.Menus;
using WebshopApp.Services;

Console.OutputEncoding = Encoding.UTF8;

var ItemService = new ItemService();
var OrderService = new OrderService();

SeedData.Initialize(ItemService, OrderService);

var mainMenu = new MainMenu(ItemService, OrderService);
mainMenu.Display();