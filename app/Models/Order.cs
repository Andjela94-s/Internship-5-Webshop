using System.Globalization;

namespace WebshopApp.Models
{
    public class Order : BaseEntity
    {
        private readonly List<OrderItems> _Items;

        public Costumer costumer { get; }
        public DateTime Date_of_Purchase { get; }
        public OrderStatus status { get; private set; }
        public IReadOnlyList<OrderItems> Items => _Items.AsReadOnly();

        public decimal TotalPrice => _Items.Sum(item => item.TotalPrice);
        public int TotalQuantity => _Items.Count;

        public Order(int id, Costumer costumer, List<OrderItems> items, DateTime? date_of_Purchase = null) : base(id)
        {
            if (items == null || items.Count == 0)
                throw new ArgumentException("Order must contain at least one item.");

            this.costumer = costumer ?? throw new ArgumentNullException(nameof(costumer));
            Date_of_Purchase = date_of_Purchase ?? DateTime.Now;
            status = OrderStatus.In_progress;
            _Items = items;
        }
        public void UpdateStatus(OrderStatus newStatus)
        {
            if(status == OrderStatus.Canceled)
            {
                throw new InvalidOperationException("Cannot change status of a canceled order.");
            }
            if (newStatus == OrderStatus.In_progress && status != OrderStatus.In_progress)
            {
                throw new InvalidOperationException("Cannot revert to InProgress status.");
            }
            status = newStatus;
            MarkAsUpdated();
        }
        public override string Describe()
        {
            string FormatedPrice = TotalPrice.ToString("0.00", CultureInfo.GetCultureInfo("eu-ES"));
            string StringItem = TotalQuantity switch
            {
                1 => "item",
                >= 2 and <= 4 => "items",
                _ => "items"
            };
            return $"[{Id}] {costumer.FullName} | {Date_of_Purchase} | {status} | {FormatedPrice} EUR| {Date_of_Purchase:yyyy-MM-dd}| {status.ToFriendlyString()}";
        }
    }
}