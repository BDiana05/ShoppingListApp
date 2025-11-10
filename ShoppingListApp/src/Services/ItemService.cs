using System.Collections.Generic;
using System.Linq;
using ShoppingListApp.Models;
using ShoppingListApp.Persistence;

namespace ShoppingListApp.Services
{
    public class ItemService
    {
        private readonly JsonItemRepository _repo;
        public ItemService(JsonItemRepository repo) { _repo = repo; }

        public IEnumerable<Item> GetAll() => _repo.Load();

        public void AddQuick(string text)
        {
            var parts = text.Split(' ');
            double qty = 1;
            string unit = "шт";
            string name = text;
            if (parts.Length >= 3 && double.TryParse(parts[parts.Length-2], out var q))
            {
                qty = q;
                unit = parts.Last();
                name = string.Join(" ", parts.Take(parts.Length-2));
            }
            _repo.SaveAppend(new Item { Name = name, Quantity = qty, Unit = unit });
        }

        public void Toggle(string id)
        {
            var all = _repo.Load().ToList();
            var it = all.FirstOrDefault(i => i.Id == id);
            if (it != null) { it.IsDone = !it.IsDone; _repo.SaveAll(all); }
        }
    }
}
