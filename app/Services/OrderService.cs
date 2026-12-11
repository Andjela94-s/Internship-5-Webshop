using WebshopApp.Models;
using WebshopApp.Helpers;

namespace WebshopApp.Services
{ 
    public class OrderService
    {
        private readonly List<Order> _orders = new();
        private readonly List<Costumer> _costumer= new();
        private int _nextOrderId = 1;
        private int _nextCostumerId = 1;

        public IReadOnlyList <Costumer> ReachAllCostumers() => _costumer.AsReadOnly();
        public Costumer? FetchCostumerById(int id) => _costumer.FirstOrDefault(c => c.Id == id);
        public IReadOnlyList<Order> ReachAll() => _orders.AsReadOnly();
        public Order? FetchById(int id) => _orders.FirstOrDefault(o => o.Id == id);

        public List<Order> FetchActiveOrdersForEditing() => _orders.Where(o => o.Status != OrderStatus.Cancelled).ToList();

        public Costumer AddCostumer(string name, string lastname, string email)
        {
            if (!InputHelper.IsValidEmail(email))
                {
                    throw new ArgumentException("Invalid email format.");
                }
             if(_costumer.Any(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new ArgumentException("Email {email} already exists.");
                }
                var costumer = new Costumer(_nextCostumerId++, name, lastname, email);
                _costumer.Add(costumer);
                return costumer;
        }
        public Order CreateOrder(Costumer costumer, Dictionary<Category, int> chosenItem, DateTime? orderDate = null)
        {
            if(chosenItem.Count == 0)
            {
                throw new ArgumentException("Order must contain at least one item.");
            }
            foreach (var (item, quantity) in chosenItem)
            {
                if (!item.IsInStock(quantity))
                {
                throw new ArgumentException($"Insufficient stock for item {item.Name}.");
                }
            }
            var orderItem=new List<OrderItems>();
            foreach(var (item, quantity) in chosenItem)
            {
                orderItem.Add(new OrderItems(item, quantity));
                item.LowerStock(quantity);
            }
            var order=new Order(_nextOrderId++, costumer, orderItem, orderDate);
             _orders.Add(order);
            return order;   
    }
    public void UpdateOrderStatus(int orderId, OrderStatus newStatus)
    {
        var order = FetchById(orderId) ?? throw new KeyNotFoundException($"Order with ID {orderId} not found.");

        if (order.Status == newStatus)
            return;
        order.UpdateStatus(newStatus);

        if(newStatus == OrderStatus.Cancelled)
        {
            foreach (var orderItem in order.Items)
            {
                orderItem.Item.IncreaseStock(orderItem.Quantity);
            }
        }
    }
  }
}