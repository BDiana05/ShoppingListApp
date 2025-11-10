using System;
using System.Windows.Forms;

namespace ShoppingListApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            var repo = new Persistence.JsonItemRepository();
            var service = new Services.ItemService(repo);
            using var main = new MainForm(service);
            Application.Run(main);
        }
    }
}
