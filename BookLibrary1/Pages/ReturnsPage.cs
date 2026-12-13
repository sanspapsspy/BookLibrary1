
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BookLibrary1.Pages
{
    public partial class ReturnsPage : UserControl
    {
        private DataTable returnsTable = null!;
        private DataGridView returnsGrid = null!;
        private TextBox searchBox = null!;

        public ReturnsPage()
        {
            InitializePage();
            LoadReturns();
        }

        private void InitializePage()
        {
            BackColor = ThemeManager.Background;

            Label title = new Label
            {
                Text = "Возврат книг",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                Location = new Point(25, 20),
                AutoSize = true
            };

            searchBox = new TextBox
            {
                Location = new Point(25, 85),
                Size = new Size(300, 32),
                Font = new Font("Segoe UI", 10),
                BackColor = ThemeManager.PanelBackground,
                ForeColor = ThemeManager.TextColor
            };

            searchBox.TextChanged += SearchReturns;

            Button returnButton = CreateButton("Принять возврат", 340, 82);
            Button viewButton = CreateButton("Просмотреть", 460, 82);

            returnButton.Click += (s, e) => AcceptReturn();
            viewButton.Click += (s, e) => ViewReturn();

            returnsGrid = new DataGridView
            {
                Location = new Point(25, 135),
                Size = new Size(900, 450),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                BackgroundColor = ThemeManager.PanelBackground,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 10),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                ScrollBars = ScrollBars.Both,
                RowHeadersVisible = false
            };

            Controls.Add(title);
            Controls.Add(searchBox);
            Controls.Add(returnButton);
            Controls.Add(viewButton);
            Controls.Add(returnsGrid);
        }

        private Button CreateButton(string text, int x, int y)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(105, 35),
                BackColor = ThemeManager.ButtonColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
        }

        private void LoadReturns()
        {
            returnsTable = new DataTable();

            returnsTable.Columns.Add("ID");
            returnsTable.Columns.Add("Читатель");
            returnsTable.Columns.Add("Название книги");
            returnsTable.Columns.Add("Дата выдачи");
            returnsTable.Columns.Add("Дата возврата");
            returnsTable.Columns.Add("Статус");

            returnsTable.Rows.Add("1", "Иванов Иван",
                "Преступление и наказание",
                "10.12.2026", "24.12.2026", "Выдана");

            returnsTable.Rows.Add("2", "Петров Алексей",
                "Мастер и Маргарита",
                "11.12.2026", "25.12.2026", "Выдана");

            returnsTable.Rows.Add("3", "Сидорова Анна",
                "Война и мир",
                "01.12.2026", "15.12.2026", "Возвращена");

            returnsGrid.DataSource = returnsTable;

            returnsGrid.Columns[0].Width = 45;
            returnsGrid.Columns[1].Width = 145;
            returnsGrid.Columns[2].Width = 210;
            returnsGrid.Columns[3].Width = 115;
            returnsGrid.Columns[4].Width = 115;
            returnsGrid.Columns[5].Width = 120;
        }

        private void SearchReturns(object? sender, EventArgs e)
        {
            if (returnsTable == null)
                return;

            string search = searchBox.Text.Replace("'", "''");

            returnsTable.DefaultView.RowFilter =
                $"Convert([Читатель], 'System.String') LIKE '%{search}%' OR " +
                $"Convert([Название книги], 'System.String') LIKE '%{search}%' OR " +
                $"Convert([Статус], 'System.String') LIKE '%{search}%'";
        }

        private void AcceptReturn()
        {
            DataGridViewRow? row = returnsGrid.CurrentRow;

            if (row == null)
            {
                MessageBox.Show("Выберите книгу для возврата.");
                return;
            }

            string status =
                Convert.ToString(row.Cells["Статус"].Value) ?? "";

            if (status == "Возвращена")
            {
                MessageBox.Show("Эта книга уже возвращена.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Принять возврат книги?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                row.Cells["Статус"].Value = "Возвращена";
                row.Cells["Дата возврата"].Value =
                    DateTime.Today.ToString("dd.MM.yyyy");

                MessageBox.Show("Книга успешно возвращена.");
            }
        }

        private void ViewReturn()
        {
            DataGridViewRow? row = returnsGrid.CurrentRow;

            if (row == null)
            {
                MessageBox.Show("Выберите запись.");
                return;
            }

            MessageBox.Show(
                "Номер записи: " + row.Cells["ID"].Value + "\n" +
                "Читатель: " + row.Cells["Читатель"].Value + "\n" +
                "Книга: " + row.Cells["Название книги"].Value + "\n" +
                "Дата выдачи: " + row.Cells["Дата выдачи"].Value + "\n" +
                "Дата возврата: " + row.Cells["Дата возврата"].Value + "\n" +
                "Статус: " + row.Cells["Статус"].Value,
                "Информация о возврате",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
