using WebshopApp.Helpers;
using WebshopApp.Models;
using WebshopApp.Services;

namespace WebshopApp.Menus
{
    public class OrderMenu : BaseMenu
    {
        private readonly OrderService _orderService;
        private readonly ItemService _itemService;

        public OrderMenu(OrderService orderService, ItemService itemService)
        {
            _orderService = orderService;
            _itemService = itemService;
        }
        public override void Display()
        {
            bool backToMainMenu = false;
            while (!backToMainMenu)
            {
                RenderHeader("Orders Menu");
                Console.WriteLine("1. List All Orders");
                Console.WriteLine("2. Create New Order");
                Console.WriteLine("3. Change Order Status");
                Console.WriteLine("4. Back to Main Menu");
                int? choice = InputHelper.ReadIntRange("Select an option: ", 1, 4);
                switch (choice)
                {
                    case 1:
                        ListAllOrders();
                        break;
                    case 2:
                        CreateNewOrder();
                        break;
                    case 3:
                        ChangeOrderStatus();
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
        private void ListAllOrders()
        {
            RenderHeader("All Orders");
            var orders = _orderService.ReachAll();
            if (orders.Count == 0)
            {
                Console.WriteLine("No orders available.");
            }
            else
            {
                foreach (var order in orders)
                {
                    Console.WriteLine(order.Describe());
                }
            }
            InputHelper.WaitForKeyPress();
        }
        private void CreateNewOrder()
        {
            RenderHeader("Create New Order");
            Console.WriteLine("Available costumers:");
            foreach (var c in _orderService.ReachAllCostumers())
            {
                Console.WriteLine(c.Describe());
            }
            int? CostumerId = InputHelper.ReadPositiveInteger("Enter costumer ID: ");
            if (CostumerId == null)
            {
                Console.WriteLine("Invalid costumer ID.");
                InputHelper.WaitForKeyPress();
                return;
            }
            var costumer = _orderService.FetchCostumerById(CostumerId.Value);
            if (costumer == null)
            {
                Console.WriteLine("Costumer not found.");
                InputHelper.WaitForKeyPress();
                return;
            }
            var basket = new Dictionary<Items, int>();
            while (true)
            {
                Console.WriteLine("Available items:");
                var items = _itemService.ReachAll();
                if (items.Count == 0)
                {
                    Console.WriteLine("No items available.");
                    break;
                }
                foreach (var i in items)
                {
                    Console.WriteLine(i.Describe());
                }
                int? itemId = InputHelper.ReadPositiveInteger("Enter item ID to add to order (or 0 to finish): ");
                if (itemId == null)
                {
                    Console.WriteLine("Invalid item ID.");
                    InputHelper.WaitForKeyPress();
                    return;
                }
                if (itemId == 0)
                {
                    break;
                }
                var item = _itemService.FetchById(itemId.Value);
                if (item == null)
                {
                    Console.WriteLine("Item not found.");
                    InputHelper.WaitForKeyPress();
                    return;
                }
                int alreadyInBasket = basket.GetValueOrDefault(item, 0);
                int remainingStock = item.Stock - alreadyInBasket;
                if (remainingStock <= 0)
                {
                    Console.WriteLine("Item is out of stock.");
                    InputHelper.WaitForKeyPress();
                    return;
                }
                int? quantity = InputHelper.ReadIntRange($"Enter quantity for {item.Name}" +
                    $" (Available: {remainingStock}): ", 1, remainingStock);
                if (quantity == null)
                {
                    Console.WriteLine("Invalid quantity.");
                    InputHelper.WaitForKeyPress();
                    return;
                }
                basket[item] = alreadyInBasket + quantity.Value;
                Console.WriteLine($"{quantity.Value} x {item.Name} added to order.");
            }
            if (basket.Count == 0)
            {
                Console.WriteLine("No items added to order.");
                InputHelper.WaitForKeyPress();
                return;
            }
            try
            {
                var newOrder = _orderService.CreateOrder(costumer, basket);
                Console.WriteLine($"Order created successfully: {newOrder.Describe()}");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating order: {ex.Message}");
            }
            InputHelper.WaitForKeyPress();
        }
        private void ChangeOrderStatus()
        {
            RenderHeader("Change Order Status");
            var ActiveOrders = _orderService.FetchActiveOrdersForEditing();
            if (ActiveOrders.Count == 0)
            {
                Console.WriteLine("No orders available.");
                InputHelper.WaitForKeyPress();
                return;
            }
            foreach (var order in ActiveOrders)
            {
                Console.WriteLine(order.Describe());
            }
            int? orderId = InputHelper.ReadPositiveInteger("Enter order ID to change status: ");
            if (orderId == null)
            {
                Console.WriteLine("Invalid order ID.");
                InputHelper.WaitForKeyPress();
                return;
            }
            var orderToUpdate = ActiveOrders.FirstOrDefault(o => o.Id == orderId.Value);
            if (orderToUpdate == null)
            {
                Console.WriteLine("Order not found.");
                InputHelper.WaitForKeyPress();
                return;
            }
            Console.WriteLine($"Current status: {orderToUpdate.Describe()}");
            Console.WriteLine("Available statuses:");
            foreach (var status in Enum.GetValues(typeof(OrderStatus)))
            {
                Console.WriteLine($"{(int)status}. {status}");
            }
            int? newStatusValue = InputHelper.ReadPositiveInteger("Enter new status number: ");
            if (newStatusValue == null || !Enum.IsDefined(typeof(OrderStatus), newStatusValue.Value))
            {
                Console.WriteLine("Invalid status.");
                InputHelper.WaitForKeyPress();
                return;
            }
            var newStatus = (OrderStatus)newStatusValue.Value;
            try
            {
                _orderService.UpdateOrderStatus(orderId.Value, newStatus);
                Console.WriteLine($"Order status updated successfully to {newStatus}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating order status: {ex.Message}");
            }
            InputHelper.WaitForKeyPress();
        }
    }
}