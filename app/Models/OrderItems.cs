namespace WebshopApp.Models
{
    public class OrderItems
    {
        public Category Category { get; private set; }
        public int Quantity { get;}
        public decimal ItemPrice { get; }

        public decimal TotalPrice => ItemPrice * Quantity;

        public OrderItems(Category category, int quantity, decimal itemPrice)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero.");
            }
            if (itemPrice < 0)
            {
                throw new ArgumentException("Item price cannot be negative.");
            }
            Category = category ?? throw new ArgumentNullException(nameof(category));
            Quantity = quantity;
            ItemPrice = itemPrice;
        }
    }
}