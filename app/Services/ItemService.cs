using WebshopApp.Models;

namespace WebshopApp.Services
{
    public class ItemService
    {
        private readonly List<Items> _items=new();
        private int _nextId = 1;

        public IReadOnlyList<Items> ReachAll() => _items.AsReadOnly();

        public Items? FetchById(int id) => _items.FirstOrDefault(c => c.Id == id);

        public Items AddItem(string name, Category category, decimal price, int stock)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < Items.Min_name_length)
            {
                throw new ArgumentException($"Name must be at least {Items.Min_name_length} characters long.");
            }
            if (price < Items.Min_price)
            {
                throw new ArgumentException($"Price must be at least {Items.Min_price}.");
            }
            if (stock < Items.Min_stock)
            {
                throw new ArgumentException($"Stock must be at least {Items.Min_stock}.");
            }
            var newItem = new Items(_nextId++, name.Trim(), price, category, stock);
            _items.Add(newItem);
            return newItem;
        }
        public List<Items> FetchByName(string name) =>
            _items.Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();

        public List<Items> FetchByCategory(Category category) =>
            _items.Where(c => c.Product_Category == category).ToList();
    }
}