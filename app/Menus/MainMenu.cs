using WebshopApp.Helpers;
using WebshopApp.Services;

namespace WebshopApp.Menus
{
    public class MainMenu : BaseMenu
    {
        private readonly ItemService _itemService;
        private readonly OrderService _orderService;

        public MainMenu(ItemService itemService, OrderService orderService)
        {
            _itemService = itemService;
            _orderService = orderService;
        }

        public override void Display()
        {
            bool exit = false;
            while (!exit)
            {
                RenderHeader("Main Menu");
                Console.WriteLine("1. Items Menu");
                Console.WriteLine("2. Orders Menu");
                Console.WriteLine("3. Exit");
                int? choice = InputHelper.ReadPositiveInteger("Select an option: ", 1, 3);
                switch (choice)
                {
                    case 1:
                        var itemsMenu = new ItemsMenu(_itemService);
                        itemsMenu.Display();
                        break;
                    case 2:
                        var orderMenu = new OrderMenu(_orderService, _itemService);
                        orderMenu.Display();
                        break;
                    case 3:
                        exit = true;
                        Console.WriteLine("Exiting the application. Goodbye!");
                        break;
                    default:
                        InputHelper.WaitForKeyPress();
                        Display();
                        break;
                }
            }
        }
    }
}