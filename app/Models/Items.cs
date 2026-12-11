using System.Globalization;

namespace WebshopApp.Models
{
    public class Items : BaseEntity
    {
        public const int Min_name_length = 2;
        public const decimal Min_price = 0.01m;
        public const int Min_stock = 0;

        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public Category Product_Category { get; private set; }
        public int Stock { get; private set; }

        public Items(int id, string name, string description, decimal price, Category product_Category, int stock) : base(id)
        {
            if(string.IsNullOrWhiteSpace(name) || name.Trim().Length < Min_name_length)
            {
                throw new ArgumentException($"Name must be at least {Min_name_length} characters long.");
            }
            if(price < Min_price)
            {
                throw new ArgumentException($"Price must be at least {Min_price}.");
            }
            if(stock < Min_stock)
            {
                throw new ArgumentException($"Stock must be at least {Min_stock}.");
            }
            Name = name.Trim();
            Price = price;
            Product_Category = product_Category;
            Stock = stock;
        }

        public bool IsInStock(int quantity) => Stock > 0 && quantity <= Stock;

        public void LowerStock(int quantity)
        {
            if(!IsInStock(quantity))
            {
                throw new InvalidOperationException($"Not enough stock available for '{Name}'.");
            }
            Stock -= quantity;
            MarkAsUpdated();
        }
        public void IncreaseStock(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity to increase must be greater than zero.");
            }
            Stock += quantity;
            MarkAsUpdated();
        }
        protected override string Describe()
        {
            string formattedPrice = Price.ToString("0.00", CultureInfo.GetCultureInfo("eu-ES"));
            return $"[{Id}] {Name} |{Product_Category}| {formattedPrice}EUR |in stock: {Stock}";
        }
    }
}