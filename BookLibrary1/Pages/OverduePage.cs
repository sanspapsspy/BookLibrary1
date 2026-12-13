
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Globalization;

namespace BookLibrary1.Pages
{
    public partial class OverduePage : UserControl
    {
        private DataTable overdueTable = null!;
        private DataView overdueView = null!;
        private DataGridView overdueGrid = null!;
        private TextBox searchBox = null!;

        public OverduePage()
        {
            BuildPage();
        }

        private void BuildPage()
        {
            Controls.Clear();

            Dock = DockStyle.Fill;
            BackColor = ThemeManager.Background;

            Label title = new Label
            {
                Text = "Просрочки",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                Location = new Point(28, 22),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "Книги, которые читатели не вернули в установленный срок",
                Font = new Font("Segoe UI", 10),
                ForeColor = ThemeManager.SecondaryText,
                Location = new Point(30, 65),
                AutoSize = true
            };

            searchBox = new TextBox
            {
                Location = new Point(28, 115),
                Size = new Size(280, 32),
                Font = new Font("Segoe UI", 10),
                BackColor = ThemeManager.PanelBackground,
                ForeColor = ThemeManager.TextColor
            };

            searchBox.TextChanged += (s, e) => SearchOverdue();

            Button viewButton = CreateButton("Просмотреть", 325, 110);
            Button refreshButton = CreateButton("Обновить", 490, 110);

            viewButton.Click += (s, e) => ViewOverdue();
            refreshButton.Click += (s, e) => LoadOverdue();

            overdueGrid = new DataGridView
            {
                Location = new Point(28, 165),
                Size = new Size(900, 450),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                BackgroundColor = ThemeManager.PanelBackground,
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                ScrollBars = ScrollBars.Both
            };

            Controls.Add(title);
            Controls.Add(subtitle);
            Controls.Add(searchBox);
            Controls.Add(viewButton);
            Controls.Add(refreshButton);
            Controls.Add(overdueGrid);

            LoadOverdue();
            ApplyTheme();
        }

        private Button CreateButton(string text, int x, int y)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(150, 38),
                Font = new Font("Segoe UI", 9),
                BackColor = ThemeManager.ButtonColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(60, 115, 170);

            return button;
        }

        private void LoadOverdue()
        {
            overdueTable = new DataTable();

            overdueTable.Columns.Add("ID");
            overdueTable.Columns.Add("Читатель");
            overdueTable.Columns.Add("Название книги");
            overdueTable.Columns.Add("Дата выдачи");
            overdueTable.Columns.Add("Срок возврата");
            overdueTable.Columns.Add("Дней просрочки");

            overdueTable.Rows.Add(
                "1", "Иванов Иван",
                "Преступление и наказание",
                "20.11.2026", "04.12.2026",
                CalculateDays("04.12.2026"));

            overdueTable.Rows.Add(
                "2", "Петров Алексей",
                "Мастер и Маргарита",
                "25.11.2026", "09.12.2026",
                CalculateDays("09.12.2026"));

            overdueTable.Rows.Add(
                "3", "Сидорова Анна",
                "Война и мир",
                "01.12.2026", "10.12.2026",
                CalculateDays("10.12.2026"));

            overdueView = new DataView(overdueTable);
            overdueGrid.DataSource = overdueView;

            ApplyTheme();
            SearchOverdue();
        }

        private string CalculateDays(string dueDate)
        {
            DateTime date = DateTime.ParseExact(
                dueDate,
                "dd.MM.yyyy",
                CultureInfo.InvariantCulture);

            int days = (DateTime.Today - date).Days;

            return Math.Max(0, days).ToString();
        }

        private void SearchOverdue()
        {
            if (overdueView == null || searchBox == null)
                return;

            string search = searchBox.Text.Replace("'", "''");

            overdueView.RowFilter =
                $"[Читатель] LIKE '%{search}%' OR " +
                $"[Название книги] LIKE '%{search}%'";
        }

        private void ViewOverdue()
        {
            if (overdueGrid.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись из списка.");
                return;
            }

            DataGridViewRow row = overdueGrid.CurrentRow;

            MessageBox.Show(
                $"Читатель: {row.Cells["Читатель"].Value}\n" +
                $"Книга: {row.Cells["Название книги"].Value}\n" +
                $"Дата выдачи: {row.Cells["Дата выдачи"].Value}\n" +
                $"Срок возврата: {row.Cells["Срок возврата"].Value}\n" +
                $"Дней просрочки: {row.Cells["Дней просрочки"].Value}",
                "Информация о просрочке",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ApplyTheme()
        {
            if (overdueGrid == null || overdueGrid.Columns.Count == 0)
                return;

            overdueGrid.BackgroundColor = ThemeManager.PanelBackground;
            overdueGrid.GridColor = ThemeManager.BorderColor;

            overdueGrid.DefaultCellStyle.BackColor =
                ThemeManager.PanelBackground;

            overdueGrid.DefaultCellStyle.ForeColor =
                ThemeManager.TextColor;

            overdueGrid.DefaultCellStyle.SelectionBackColor =
                ThemeManager.ButtonColor;

            overdueGrid.DefaultCellStyle.SelectionForeColor =
                Color.White;

            overdueGrid.AlternatingRowsDefaultCellStyle.BackColor =
                ThemeManager.Background;

            overdueGrid.ColumnHeadersDefaultCellStyle.BackColor =
                ThemeManager.SidebarBackground;

            overdueGrid.ColumnHeadersDefaultCellStyle.ForeColor =
                ThemeManager.TextColor;

            overdueGrid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            overdueGrid.RowTemplate.Height = 35;

            int[] columnWidths = { 45, 145, 210, 115, 115, 120 };

            for (int i = 0; i < columnWidths.Length; i++)
            {
                overdueGrid.Columns[i].Width = columnWidths[i];
            }
        }
    }
}
