using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ShoppingListApp.Models;

namespace ShoppingListApp.Persistence
{
    public class JsonItemRepository
    {
        private readonly string _file;

        public JsonItemRepository()
        {
            var dir = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "ShoppingListApp");
            Directory.CreateDirectory(dir);
            _file = Path.Combine(dir, "items.json");
            if (!File.Exists(_file)) File.WriteAllText(_file, "[]");
        }

        public IEnumerable<Item> Load()
        {
            var json = File.ReadAllText(_file);
            return JsonSerializer.Deserialize<List<Item>>(json) ?? new List<Item>();
        }

        public void SaveAll(IEnumerable<Item> items)
        {
            var tmp = _file + ".tmp";
            var json = JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(tmp, json);
            File.Copy(tmp, _file, true);
            File.Delete(tmp);
        }

        public void SaveAppend(Item item)
        {
            var list = Load().ToList();
            list.Add(item);
            SaveAll(list);
        }
    }
}
