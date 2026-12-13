
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BookLibrary1.Pages
{
    public partial class ReceiptsPage : UserControl
    {
        private DataTable receiptsTable = null!;
        private DataGridView receiptsGrid = null!;
        private TextBox searchBox = null!;

        public ReceiptsPage()
        {
            InitializePage();
            LoadReceipts();
        }

        private void InitializePage()
        {
            Dock = DockStyle.Fill;
            BackColor = ThemeManager.Background;

            Label title = new Label
            {
                Text = "Квитанции",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                Location = new Point(25, 20),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "Информация о получении и возврате книг",
                Font = new Font("Segoe UI", 10),
                ForeColor = ThemeManager.SecondaryText,
                Location = new Point(27, 58),
                AutoSize = true
            };

            searchBox = new TextBox
            {
                Location = new Point(25, 95),
                Size = new Size(300, 32),
                Font = new Font("Segoe UI", 10),
                BackColor = ThemeManager.PanelBackground,
                ForeColor = ThemeManager.TextColor
            };

            searchBox.TextChanged += SearchReceipts;

            Button addButton = CreateButton("Добавить", 340, 92);
            Button viewButton = CreateButton("Просмотреть", 460, 92);

            addButton.Click += (s, e) => AddReceipt();
            viewButton.Click += (s, e) => ViewReceipt();

            receiptsGrid = new DataGridView
            {
                Location = new Point(25, 145),
                Size = new Size(900, 450),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                BackgroundColor = ThemeManager.PanelBackground,
                Font = new Font("Segoe UI", 10),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                ScrollBars = ScrollBars.Both,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false
            };

            Controls.Add(title);
            Controls.Add(subtitle);
            Controls.Add(searchBox);
            Controls.Add(addButton);
            Controls.Add(viewButton);
            Controls.Add(receiptsGrid);
        }

        private Button CreateButton(string text, int x, int y)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(105, 35),
                BackColor = ThemeManager.ButtonColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        private void LoadReceipts()
        {
            receiptsTable = new DataTable();

            receiptsTable.Columns.Add("ID");
            receiptsTable.Columns.Add("Читатель");
            receiptsTable.Columns.Add("Название книги");
            receiptsTable.Columns.Add("Дата выдачи");
            receiptsTable.Columns.Add("Срок возврата");
            receiptsTable.Columns.Add("Статус");

            receiptsTable.Rows.Add(
                "1",
                "Иванов Иван",
                "Преступление и наказание",
                "20.11.2026",
                "04.12.2026",
                "Просрочено");

            receiptsTable.Rows.Add(
                "2",
                "Петров Алексей",
                "Мастер и Маргарита",
                "11.12.2026",
                "25.12.2026",
                "Получено");

            receiptsTable.Rows.Add(
                "3",
                "Сидорова Анна",
                "Война и мир",
                "01.12.2026",
                "10.12.2026",
                "Просрочено");

            receiptsGrid.DataSource = receiptsTable;

            ApplyTheme();
        }

        private void ApplyTheme()
        {
            receiptsGrid.BackgroundColor = ThemeManager.PanelBackground;
            receiptsGrid.GridColor = ThemeManager.BorderColor;

            receiptsGrid.DefaultCellStyle.BackColor =
                ThemeManager.PanelBackground;

            receiptsGrid.DefaultCellStyle.ForeColor =
                ThemeManager.TextColor;

            receiptsGrid.DefaultCellStyle.SelectionBackColor =
                ThemeManager.ButtonColor;

            receiptsGrid.DefaultCellStyle.SelectionForeColor =
                Color.White;

            receiptsGrid.AlternatingRowsDefaultCellStyle.BackColor =
                ThemeManager.Background;

            receiptsGrid.ColumnHeadersDefaultCellStyle.BackColor =
                ThemeManager.SidebarBackground;

            receiptsGrid.ColumnHeadersDefaultCellStyle.ForeColor =
                ThemeManager.TextColor;

            receiptsGrid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            receiptsGrid.RowTemplate.Height = 35;

            int[] widths = { 45, 160, 240, 120, 120, 130 };

            for (int i = 0; i < widths.Length; i++)
            {
                receiptsGrid.Columns[i].Width = widths[i];
            }
        }

        private void SearchReceipts(object? sender, EventArgs e)
        {
            if (receiptsTable == null)
                return;

            string search = searchBox.Text.Replace("'", "''");

            receiptsTable.DefaultView.RowFilter =
                $"[Читатель] LIKE '%{search}%' OR " +
                $"[Название книги] LIKE '%{search}%' OR " +
                $"[Статус] LIKE '%{search}%'";
        }

        private void AddReceipt()
        {
            Form dialog = new Form
            {
                Text = "Добавление квитанции",
                Size = new Size(400, 390),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = ThemeManager.Background
            };

            TextBox readerBox = new TextBox();
            TextBox bookBox = new TextBox();

            AddField(dialog, "ФИО читателя", readerBox, 25);
            AddField(dialog, "Название книги", bookBox, 95);

            Label issueLabel = new Label
            {
                Text = "Дата выдачи",
                Location = new Point(25, 165),
                AutoSize = true,
                ForeColor = ThemeManager.TextColor
            };

            DateTimePicker issueDate = new DateTimePicker
            {
                Location = new Point(25, 188),
                Size = new Size(330, 25),
                Format = DateTimePickerFormat.Short
            };

            Label dueLabel = new Label
            {
                Text = "Срок возврата",
                Location = new Point(25, 225),
                AutoSize = true,
                ForeColor = ThemeManager.TextColor
            };

            DateTimePicker dueDate = new DateTimePicker
            {
                Location = new Point(25, 248),
                Size = new Size(330, 25),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddDays(14),
                MinDate = DateTime.Today
            };

            Button saveButton = CreateButton("Сохранить", 55, 295);
            Button cancelButton = CreateButton("Отмена", 200, 295);

            saveButton.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(readerBox.Text) ||
                    string.IsNullOrWhiteSpace(bookBox.Text))
                {
                    MessageBox.Show("Заполните все поля.");
                    return;
                }

                if (dueDate.Value.Date < issueDate.Value.Date)
                {
                    MessageBox.Show(
                        "Срок возврата не может быть раньше даты выдачи.");
                    return;
                }

                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            };

            cancelButton.Click += (s, e) =>
            {
                dialog.DialogResult = DialogResult.Cancel;
                dialog.Close();
            };

            dialog.Controls.Add(issueLabel);
            dialog.Controls.Add(issueDate);
            dialog.Controls.Add(dueLabel);
            dialog.Controls.Add(dueDate);
            dialog.Controls.Add(saveButton);
            dialog.Controls.Add(cancelButton);

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            string status = dueDate.Value.Date < DateTime.Today
                ? "Просрочено"
                : "Получено";

            receiptsTable.Rows.Add(
                GetNextId(),
                readerBox.Text.Trim(),
                bookBox.Text.Trim(),
                issueDate.Value.ToString("dd.MM.yyyy"),
                dueDate.Value.ToString("dd.MM.yyyy"),
                status);

            MessageBox.Show("Квитанция добавлена.");
        }

        private void ViewReceipt()
        {
            DataGridViewRow? row = receiptsGrid.CurrentRow;

            if (row == null)
            {
                MessageBox.Show("Выберите квитанцию.");
                return;
            }

            MessageBox.Show(
                "Номер квитанции: " +
                row.Cells["ID"].Value + "\n" +
                "Читатель: " +
                row.Cells["Читатель"].Value + "\n" +
                "Книга: " +
                row.Cells["Название книги"].Value + "\n" +
                "Дата выдачи: " +
                row.Cells["Дата выдачи"].Value + "\n" +
                "Срок возврата: " +
                row.Cells["Срок возврата"].Value + "\n" +
                "Статус: " +
                row.Cells["Статус"].Value,
                "Информация о квитанции",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private string GetNextId()
        {
            int maxId = 0;

            foreach (DataRow row in receiptsTable.Rows)
            {
                if (int.TryParse(
                    Convert.ToString(row["ID"]), out int id))
                {
                    if (id > maxId)
                        maxId = id;
                }
            }

            return (maxId + 1).ToString();
        }

        private void AddField(
            Form form,
            string labelText,
            TextBox textBox,
            int y)
        {
            Label label = new Label
            {
                Text = labelText,
                Location = new Point(25, y),
                AutoSize = true,
                ForeColor = ThemeManager.TextColor,
                Font = new Font("Segoe UI", 9)
            };

            textBox.Location = new Point(25, y + 22);
            textBox.Size = new Size(330, 25);
            textBox.BackColor = ThemeManager.PanelBackground;
            textBox.ForeColor = ThemeManager.TextColor;

            form.Controls.Add(label);
            form.Controls.Add(textBox);
        }
    }
}
