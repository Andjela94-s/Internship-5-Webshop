using System.Globalization;

namespace WebshopApp.Models
{
    public class Items
    {
        public int Id { get;}
        public string Name { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public Category Product_Category { get; private set; }
        public int Stock { get; private set; }

        public Items(int id, string name, string description, decimal price, Category product_Category, int stock)
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
            Product_Category = product_Category;
            Stock = stock;
        }

        public bool IsInStock(int quantity) => Stock > 0 && quantity <= Stock;

        public void UpdateStock(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero.");
            }
            if (quantity > Stock)
            {
                throw new InvalidOperationException("Not enough stock available.");
            }
            Stock -= quantity;
        }
        public override string Describe()
        {
            string formattedPrice = Price.ToString("0.00", CultureInfo.GetCultureInfo("eu-ES"));
            return $"[{Id}] {Name} |{Product_Category}| {formattedPrice}EUR |in stock: {Stock}";
        }
    }
}