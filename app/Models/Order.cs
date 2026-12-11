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

        public Order(int id, Costumer costumer, DateTime date_of_Purchase, OrderStatus status, List<OrderItems> items) : base(id)
        {
            if(Items == null || Items.Count == 0)
            {
                throw new ArgumentException("Order must contain at least one item.");
            }

            this.costumer = costumer ?? throw new ArgumentNullException(nameof(costumer));
            Date_of_Purchase = date_of_Purchase ?? DateTime.Now;
            this.status = status.InProgress;
            _Items = items;
        }
        public void UpdateStatus(OrderStatus newStatus)
        {
            if (newStatus == OrderStatus.InProgress && status != OrderStatus.InProgress)
            {
                throw new InvalidOperationException("Cannot revert to InProgress status.");
            }
            status = newStatus;
            MarkAsUpdated();
        }
        protected override string Describe()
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