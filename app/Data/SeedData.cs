using WebshopApp.Models;
using WebshopApp.Services;

namespace WebshopApp.Data
{
    public static class SeedData
    {
        public static void Initialize(ItemService itemService, OrderService orderService)
        {
            var p1 = itemService.AddItem("Keyboard K1", Category.Perifery, 49.99m, 12);
            var p2 = itemService.AddItem("Mouse M2 Pro", Category.Perifery, 29.99m, 20);
            var p3 = itemService.AddItem("Monitor M3 Ultra", Category.Electronics, 199.99m, 5);
            var p4 = itemService.AddItem("Windows 11 Pro", Category.Softwere, 149.99m, 15);
            var p5 = itemService.AddItem("USB-C Hub", Category.Miscellaneous, 39.99m, 25);

            var ana = orderService.AddCostumer("Ana", "Anic", "ana.anic@email.com");
            var marko = orderService.AddCostumer("Marko", "Markovic", "marko.markovic@email.com");
            var ivan = orderService.AddCostumer("Ivan", "Ivanovic", "ivan.ivanic@email.com");

            var order1 = orderService.CreateOrder(ana, new Dictionary<Items, int>
            {
                { p1, 1 },
                { p2, 2 }
            }, new DateTime(2026, 12, 1));

            var order2 = orderService.CreateOrder(marko, new Dictionary<Items, int>
            {
                { p3, 2 },
                { p5, 3 }
            }, new DateTime(2026, 12, 3));
            orderService.UpdateOrderStatus(order2.Id, OrderStatus.Shipped);

            var order3 = orderService.CreateOrder(ivan, new Dictionary<Items, int>
            {
                { p4, 1 },
                { p5, 1 }
            }, new DateTime(2026, 12, 5));
            orderService.UpdateOrderStatus(order3.Id, OrderStatus.Delivered);

            var order4 = orderService.CreateOrder(ana, new Dictionary<Items, int>
            {
                { p1, 1 },
                { p3, 1 }
            }, new DateTime(2026, 12, 7));
            orderService.UpdateOrderStatus(order4.Id, OrderStatus.Canceled);
        }
    }
}