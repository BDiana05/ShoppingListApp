using System;
using System.Linq;
using System.Windows.Forms;
using ShoppingListApp.Models;
using ShoppingListApp.Services;

namespace ShoppingListApp
{
    public class MainForm : Form
    {
        private readonly ItemService _service;
        private TextBox _quickInput;
        private Button _addBtn;
        private DataGridView _grid;
        private StatusStrip _status;
        private ToolStripStatusLabel _counters;

        public MainForm(ItemService service)
        {
            _service = service;
            Text = "Список покупок";
            Width = 900;
            Height = 600;
            InitUi();
            ReloadData();
        }

        private void InitUi()
        {
            _quickInput = new TextBox { Left = 10, Top = 10, Width = 700 };
            _addBtn = new Button { Left = 720, Top = 10, Width = 140, Text = "Добавить" };
            _addBtn.Click += (s, e) => AddFromQuickInput();

            _grid = new DataGridView { Left = 10, Top = 50, Width = 850, Height = 450, ReadOnly = true, AutoGenerateColumns = false };
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Наименование", DataPropertyName = "Name", Width = 240 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Кол-во", DataPropertyName = "Quantity", Width = 80 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ед.", DataPropertyName = "Unit", Width = 60 });
            _grid.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Куплено", DataPropertyName = "IsDone", Width = 70 });
            _grid.CellDoubleClick += (s, e) => ToggleDone(e.RowIndex);

            _status = new StatusStrip();
            _counters = new ToolStripStatusLabel("Всего: 0 | Куплено: 0 | Осталось: 0");
            _status.Items.Add(_counters);

            Controls.AddRange(new Control[] { _quickInput, _addBtn, _grid, _status });
        }

        private void AddFromQuickInput()
        {
            var text = _quickInput.Text.Trim();
            if (string.IsNullOrEmpty(text)) return;
            _service.AddQuick(text);
            _quickInput.Clear();
            ReloadData();
        }

        private void ToggleDone(int rowIndex)
        {
            if (rowIndex < 0) return;
            var item = _grid.Rows[rowIndex].DataBoundItem as Item;
            if (item == null) return;
            _service.Toggle(item.Id);
            ReloadData();
        }

        private void ReloadData()
        {
            var items = _service.GetAll().ToList();
            _grid.DataSource = items;
            var total = items.Count;
            var done = items.Count(i => i.IsDone);
            var rest = total - done;
            _counters.Text = $"Всего: {total} | Куплено: {done} | Осталось: {rest}";
        }
    }
}
