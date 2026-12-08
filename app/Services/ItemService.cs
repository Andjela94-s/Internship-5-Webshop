using WebshopApp.Models;

namespace WebshopApp.Services
{
    public class ItemService
    {
        private readonly List<Category> _categories=new();
        private int _nextId = 1;

        public IReadOnlyList<Category> ReachAll() => _categories.AsReadonly();

        public Category? FetchById(int id) => _categories.FirstOrDefault(c => c.Id == id);

        public Category AddItem(string name, Category category, decimal price, int stock)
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
            var newItem = new Category(_nextId++, name.Trim(), category, price, stock);
            _categories.Add(newItem);
            return newItem;
        }
        public List<Category> FetchByCategory(Category category) =>
            _categories.Where(c => c.Category.Contains(category, StringComparison.OrdinalIgnoreCase)).ToList();

        public List<Category> FetchByCategory(Category category) =>
            _categories.Where(c => c.Category == category).ToList();
    }
}