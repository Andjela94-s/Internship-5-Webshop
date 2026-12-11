namespace WebshopApp.Models
{
    public class OrderItems
    {
        public Items Item { get; private set; }
        public int Quantity { get;}
        public decimal ItemPrice { get; }

        public decimal TotalPrice => ItemPrice * Quantity;

        public OrderItems(Items item, int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero.");
            }

            Item = item ?? throw new ArgumentNullException(nameof(item));
            Quantity = quantity;
            ItemPrice = item.Price;
        }
    }
}