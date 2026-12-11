using WebshopApp.Helpers;
using WebshopApp.Models;
using WebshopApp.Services;

namespace WebshopApp.Menus
{
    public class ItemsMenu : BaseMenu
    {
        private readonly ItemService _itemService;
        public ItemsMenu(ItemService itemService)
        {
            _itemService = itemService;
        }
        public override void Display()
        {
            bool backToMainMenu = false;
            while (!backToMainMenu)
            {
                RenderHeader("Items Menu");
                Console.WriteLine("1. List All Items");
                Console.WriteLine("2. Add New Item");
                Console.WriteLine("3. Search Items by Category");
                Console.WriteLine("4. Back to Main Menu");
                int? choice = InputHelper.ReadPositiveInteger("Select an option: ",1,4);
                switch (choice)
                {
                    case 1:
                        ListAllItems();
                        break;
                    case 2:
                        AddNewItem();
                        break;
                    case 3:
                        SearchItemsByCategory();
                        break;
                    case 4:
                        backToMainMenu = true;
                        break;
                    default:
                        InputHelper.WaitForKeyPress();
                        Display();
                        break;
                }
            }
        }
        private void ListAllItems()
        {
            RenderHeader("All Items");
            var items = _itemService.ReachAll();
            if (items.Count == 0)
            {
                Console.WriteLine("No items available.");
            }
            else
            {
                foreach (var item in items)
                {
                    Console.WriteLine(item);
                }
            }
            InputHelper.WaitForKeyPress();
        }
        private void AddNewItem()
        {
            RenderHeader("Add New Item");
            string? name = InputHelper.ReadValidateText("Enter item name: ", InputHelper.PRODUCT_NAME_REGEX_PATTERN,
                "Name cannot be empty and must only contain letters, numbers, and spaces.");
            if(name == null)
            {
                Console.WriteLine("Invalid name.");
                InputHelper.WaitForKeyPress();
                return;
            }
            Console.WriteLine("Available Categories:");
            Console.WriteLine("1. Electronics\n2-Perifery\n3-Softwere\n4-Miscellaneous\n ");
            int? category = InputHelper.ReadPositiveInteger("Choose a category (1-4):",1, 4);
            if (category == null)
            {
                Console.WriteLine("Invalid category.");
                InputHelper.WaitForKeyPress();
                return;
            }
            decimal? price = InputHelper.ReadPositiveDecimal("Enter item price: ");
            if (price == null)
            {
                Console.WriteLine("Invalid price.");
                InputHelper.WaitForKeyPress();
                return;
            }
            int? stock = InputHelper.ReadPositiveInteger("Enter item stock quantity: ", 0, int.MaxValue);
            if (stock == null)
            {
                Console.WriteLine("Invalid stock.");
                InputHelper.WaitForKeyPress();
                return;
            }
            try
            {
                var newItem = _itemService.AddItem(name, new Category(category.Value, name, null, price.Value, stock.Value), price.Value, stock.Value);
                Console.WriteLine($"Item added successfully: {newItem}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            InputHelper.WaitForKeyPress();
        }
        private void SearchItems()
        {
            RenderHeader("Search Items");
            Console.WriteLine("Search by:\n1. Name\n2. Category");
            int? choice = InputHelper.ReadPositiveInteger("Select an option: ", 1, 2);
            if(choice == null)
            {
                Console.WriteLine("Invalid choice.");
                InputHelper.WaitForKeyPress();
                return;
            }
            ListAllItems<Items> results;

            if(choice ==1)
            {
                string? name = InputHelper.ReadNonEmptyText("Enter item name to search: ");
                if (name == null)
                {
                    Console.WriteLine("Invalid name.");
                    InputHelper.WaitForKeyPress();
                    return;
                }
                results = _itemService.SearchByName(name);
            }
            else
            {
                Console.WriteLine("Available Categories:");
                Console.WriteLine("1. Electronics\n2-Perifery\n3-Softwere\n4-Miscellaneous\n ");
                int? category = InputHelper.ReadPositiveInteger("Choose a category (1-4):", 1, 4);
                if (category == null)
                {
                    Console.WriteLine("Invalid category.");
                    InputHelper.WaitForKeyPress();
                    return;
                }
                results = _itemService.SearchByCategory(new Category(category.Value, "", null, 0, 0));
            }
            Console.WriteLine($"Found {results.Count} item(s):");
            foreach (var item in results)
            {
                Console.WriteLine($" - {item.Name} (${item.Price:F2})");
            }
            InputHelper.WaitForKeyPress();
        }
    }
}