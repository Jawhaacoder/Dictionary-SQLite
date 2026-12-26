using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace DictionaryApp
{
    public sealed class MainForm : Form
    {
        private readonly WordRepository repository;
        private readonly TextBox search = new TextBox();
        private readonly ComboBox searchMode = new ComboBox();
        private readonly TextBox english = new TextBox();
        private readonly TextBox mongolian = new TextBox();
        private readonly TextBox russian = new TextBox();
        private readonly TextBox description = new TextBox();
        private readonly DataGridView grid = new DataGridView();
        private readonly Label status = new Label();
        private readonly Button favorites = new Button();
        private List<WordEntry> all = new List<WordEntry>();
        private List<WordEntry> visible = new List<WordEntry>();
        private long? selectedId;
        private bool favoritesOnly;
        private bool refreshing;

        public MainForm()
        {
            Text = "Толь бичиг | У.Жавхлан";
            Font = new Font("Segoe UI", 9F);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(930, 540);
            MinimumSize = new Size(860, 530);
            StartPosition = FormStartPosition.CenterScreen;
            BuildLayout();
            repository = new WordRepository(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dict.db"));
            Reload();
            Shown += (s, e) => { grid.ClearSelection(); search.Focus(); };
        }

        private void BuildLayout()
        {
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10), ColumnCount = 1, RowCount = 6 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 49));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 33));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            Controls.Add(layout);

            var top = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 1, Margin = Padding.Empty };
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 122));
            top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            top.Controls.Add(Caption("Хайх:"), 0, 0);
            search.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            search.MaxLength = 200;
            search.AccessibleName = "Үг хайх";
            top.Controls.Add(search, 1, 0);
            searchMode.DropDownStyle = ComboBoxStyle.DropDownList;
            searchMode.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            searchMode.Items.AddRange(new object[] { "Хэсэгчлэн", "Яг таарсан", "Эхлэлээр" });
            searchMode.SelectedIndex = 0;
            searchMode.AccessibleName = "Хайлтын төрөл";
            top.Controls.Add(searchMode, 2, 0);
            top.Controls.Add(MakeButton("★ Санах", ToggleFavorite), 3, 0);
            favorites.Text = "Санасан үгс";
            favorites.Dock = DockStyle.Fill;
            favorites.Margin = new Padding(6, 7, 0, 7);
            favorites.Click += (s, e) => {
                favoritesOnly = !favoritesOnly;
                favorites.Text = favoritesOnly ? "Бүх үгс" : "Санасан үгс";
                RefreshGrid();
            };
            top.Controls.Add(favorites, 4, 0);
            layout.Controls.Add(top, 0, 0);

            grid.Dock = DockStyle.Fill;
            grid.Margin = Padding.Empty;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 25;
            grid.RowTemplate.Height = 25;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "English", HeaderText = "Англи", FillWeight = 100, SortMode = DataGridViewColumnSortMode.NotSortable });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Mongolian", HeaderText = "Монгол", FillWeight = 100, SortMode = DataGridViewColumnSortMode.NotSortable });
            grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "Russian", HeaderText = "Орос", FillWeight = 100, SortMode = DataGridViewColumnSortMode.NotSortable });
            grid.Columns.Add(new DataGridViewCheckBoxColumn { Name = "Favorite", HeaderText = "★", AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Width = 65, SortMode = DataGridViewColumnSortMode.NotSortable });
            grid.SelectionChanged += (s, e) => SelectRow();
            grid.CellClick += (s, e) => {
                if (e.RowIndex >= 0 && e.ColumnIndex == 3) ToggleFavorite();
            };
            grid.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.Space && grid.CurrentCell != null && grid.CurrentCell.ColumnIndex == 3) {
                    ToggleFavorite(); e.Handled = true; e.SuppressKeyPress = true;
                }
            };
            layout.Controls.Add(grid, 0, 1);

            var inputs = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 6, RowCount = 1, Margin = new Padding(0, 8, 0, 0) };
            string[] labels = { "Англи:", "Монгол:", "Орос:" };
            TextBox[] boxes = { english, mongolian, russian };
            for (int i = 0; i < 3; i++) {
                inputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, i == 1 ? 76 : 58));
                inputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
                inputs.Controls.Add(Caption(labels[i]), i * 2, 0);
                boxes[i].Anchor = AnchorStyles.Left | AnchorStyles.Right;
                boxes[i].MaxLength = i == 0 ? 100 : 200;
                boxes[i].AccessibleName = labels[i];
                inputs.Controls.Add(boxes[i], i * 2 + 1, 0);
            }
            layout.Controls.Add(inputs, 0, 2);
            var detail = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Margin = Padding.Empty };
            detail.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 58));
            detail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            detail.Controls.Add(Caption("Тайлбар:"), 0, 0);
            description.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            description.MaxLength = 1000;
            description.AccessibleName = "Үгийн тайлбар";
            detail.Controls.Add(description, 1, 0);
            layout.Controls.Add(detail, 0, 3);

            var actions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 7, Margin = Padding.Empty };
            for (int i = 0; i < 4; i++) actions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
            actions.Controls.Add(MakeButton("Нэмэх", () => Save(true)), 0, 0);
            actions.Controls.Add(MakeButton("Засах", () => Save(false)), 1, 0);
            actions.Controls.Add(MakeButton("Устгах", Delete), 2, 0);
            actions.Controls.Add(MakeButton("Цэвэрлэх", ClearInputs), 3, 0);
            actions.Controls.Add(MakeButton("Тухай", About), 5, 0);
            actions.Controls.Add(MakeButton("Гарах", Close), 6, 0);
            layout.Controls.Add(actions, 0, 4);
            status.Dock = DockStyle.Fill;
            status.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(status, 0, 5);
            search.TextChanged += (s, e) => RefreshGrid();
            searchMode.SelectedIndexChanged += (s, e) => RefreshGrid();
        }
        private static Label Caption(string text) {
            return new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, AutoSize = false, Margin = Padding.Empty };
        }
        private static Button MakeButton(string text, Action action) {
            var button = new Button { Text = text, Dock = DockStyle.Fill, Margin = new Padding(0, 5, 10, 5), UseVisualStyleBackColor = true };
            button.Click += (s, e) => action(); return button;
        }
        private void Reload(long? keep = null) {
            all = repository.ReadAll(); RefreshGrid(keep);
        }
        private void RefreshGrid(long? keep = null)
        {
            if (refreshing) return;
            refreshing = true;
            try {
                visible = WordRepository.Filter(all, search.Text, (SearchMode)searchMode.SelectedIndex, favoritesOnly);
                grid.Rows.Clear();
                foreach (var word in visible) grid.Rows.Add(word.Word, word.Meaning, word.Russian, word.Favorite);
                grid.ClearSelection(); grid.CurrentCell = null;
                selectedId = null;
                english.Clear(); mongolian.Clear(); russian.Clear(); description.Clear();
                if (keep.HasValue) {
                    int index = visible.FindIndex(w => w.Id == keep.Value);
                    if (index >= 0) { grid.CurrentCell = grid.Rows[index].Cells[0]; grid.Rows[index].Selected = true; }
                }
                status.Text = "Нийт: " + all.Count + "   |   Харагдаж буй: " + visible.Count + "   |   Санасан: " + all.Count(w => w.Favorite);
            } finally { refreshing = false; }
            SelectRow();
        }
        private void SelectRow()
        {
            if (refreshing || grid.SelectedRows.Count == 0) return;
            int index = grid.SelectedRows[0].Index;
            if (index < 0 || index >= visible.Count) return;
            var word = visible[index]; selectedId = word.Id;
            english.Text = word.Word; mongolian.Text = word.Meaning; russian.Text = word.Russian; description.Text = word.Description;
        }
        private void ClearInputs()
        {
            selectedId = null;
            grid.ClearSelection(); grid.CurrentCell = null;
            english.Clear(); mongolian.Clear(); russian.Clear(); description.Clear(); english.Focus();
        }
        private void Save(bool isNew)
        {
            if (!isNew && !selectedId.HasValue) { Inform("Засах үгээ жагсаалтаас сонгоно уу."); return; }
            Try(() => {
                long id = selectedId ?? 0;
                repository.Save(new WordEntry { Id = id, Word = english.Text, Meaning = mongolian.Text,
                    Russian = russian.Text, Description = description.Text,
                    Favorite = !isNew && all.Any(w => w.Id == id && w.Favorite) }, isNew);
                Reload(); ClearInputs();
            });
        }
        private void Delete()
        {
            if (!selectedId.HasValue) { Inform("Устгах үгээ сонгоно уу."); return; }
            if (MessageBox.Show("“" + english.Text + "” үгийг устгах уу?", "Устгах", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            Try(() => { repository.Delete(selectedId.Value); Reload(); });
        }
        private void ToggleFavorite()
        {
            if (!selectedId.HasValue) { Inform("Санах үгээ сонгоно уу."); return; }
            long id = selectedId.Value;
            Try(() => { repository.SetFavorite(id, !all.First(w => w.Id == id).Favorite); Reload(id); });
        }
        private void About()
        {
            MessageBox.Show("Толь бичиг 1.0\nАнгли / Монгол / Орос\n\nОюутны код: M.SW23D028\n" +
                "GitHub: Jawhaacoder\nSQLite · Интернетгүй ажиллана\n\nӨгөгдлийн сан:\n" + repository.DatabasePath,
                "Программын тухай", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Try(Action action) {
            try { action(); }
            catch (Exception ex) { MessageBox.Show("Үйлдлийг гүйцэтгэж чадсангүй.\n" + ex.Message,
                "Алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void Inform(string message) { MessageBox.Show(message, "Толь бичиг", MessageBoxButtons.OK, MessageBoxIcon.Information); }
    }
}
