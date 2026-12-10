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
            itemService.AddItem("Windows 11 Pro", Category.Softwere, 149.99m, 15);

            var ana = orderService.AddCostumer("Ana", "Anic", "ana.anic@email.com");
            orderService.AddCostumer("Marko", "Markovic", "marko.markovic@email.com");

            orderService.CreateOrder(ana, new Dictionary<Category, int>
            {
                { p1, 1 },
                { p2, 2 }
            }, new DateTime(2026, 12, 1));
        }
    }
}