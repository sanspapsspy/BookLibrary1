
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BookLibrary1.Pages
{
    public partial class LoansPage : UserControl
    {
        private DataTable loansTable = null!;
        private DataGridView loansGrid = null!;
        private TextBox searchBox = null!;

        public LoansPage()
        {
            InitializePage();
            LoadLoans();
        }

        private void InitializePage()
        {
            BackColor = ThemeManager.Background;

            Label title = new Label
            {
                Text = "Выдача книг",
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

            searchBox.TextChanged += SearchLoans;

            Button addButton = CreateButton("Выдать книгу", 340, 82);
            Button viewButton = CreateButton("Просмотреть", 460, 82);

            addButton.Click += (s, e) => AddLoan();
            viewButton.Click += (s, e) => ViewLoan();

            loansGrid = new DataGridView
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
            Controls.Add(addButton);
            Controls.Add(viewButton);
            Controls.Add(loansGrid);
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

        private void LoadLoans()
        {
            loansTable = new DataTable();

            loansTable.Columns.Add("ID");
            loansTable.Columns.Add("Читатель");
            loansTable.Columns.Add("Название книги");
            loansTable.Columns.Add("Дата выдачи");
            loansTable.Columns.Add("Дата возврата");
            loansTable.Columns.Add("Статус");

            loansTable.Rows.Add("1", "Иванов Иван",
                "Преступление и наказание",
                "10.12.2026", "24.12.2026", "Выдана");

            loansTable.Rows.Add("2", "Петров Алексей",
                "Мастер и Маргарита",
                "11.12.2026", "25.12.2026", "Выдана");

            loansTable.Rows.Add("3", "Сидорова Анна",
                "Война и мир",
                "01.12.2026", "15.12.2026", "Возвращена");

            loansGrid.DataSource = loansTable;

            loansGrid.Columns[0].Width = 45;
            loansGrid.Columns[1].Width = 145;
            loansGrid.Columns[2].Width = 210;
            loansGrid.Columns[3].Width = 115;
            loansGrid.Columns[4].Width = 115;
            loansGrid.Columns[5].Width = 120;
        }

        private void SearchLoans(object? sender, EventArgs e)
        {
            if (loansTable == null)
                return;

            string search = searchBox.Text.Replace("'", "''");

            loansTable.DefaultView.RowFilter =
                $"Convert([Читатель], 'System.String') LIKE '%{search}%' OR " +
                $"Convert([Название книги], 'System.String') LIKE '%{search}%' OR " +
                $"Convert([Статус], 'System.String') LIKE '%{search}%'";
        }

        private void AddLoan()
        {
            Form dialog = new Form
            {
                Text = "Выдача книги",
                Size = new Size(400, 360),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = ThemeManager.Background
            };

            TextBox readerBox = new TextBox();
            TextBox bookBox = new TextBox();
            DateTimePicker returnDatePicker = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today,
                Value = DateTime.Today.AddDays(14)
            };

            AddField(dialog, "ФИО читателя", readerBox, 25);
            AddField(dialog, "Название книги", bookBox, 95);

            Label dateLabel = new Label
            {
                Text = "Дата возврата",
                Location = new Point(25, 165),
                AutoSize = true,
                ForeColor = ThemeManager.TextColor
            };

            returnDatePicker.Location = new Point(25, 190);
            returnDatePicker.Size = new Size(330, 25);

            Button saveButton = CreateButton("Выдать", 55, 250);
            Button cancelButton = CreateButton("Отмена", 200, 250);

            saveButton.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(readerBox.Text) ||
                    string.IsNullOrWhiteSpace(bookBox.Text))
                {
                    MessageBox.Show("Заполните ФИО читателя и название книги.");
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

            dialog.Controls.Add(dateLabel);
            dialog.Controls.Add(returnDatePicker);
            dialog.Controls.Add(saveButton);
            dialog.Controls.Add(cancelButton);

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            string id = GetNextId();

            loansTable.Rows.Add(
                id,
                readerBox.Text.Trim(),
                bookBox.Text.Trim(),
                DateTime.Today.ToString("dd.MM.yyyy"),
                returnDatePicker.Value.ToString("dd.MM.yyyy"),
                "Выдана");

            MessageBox.Show("Книга успешно выдана.");
        }

        private void ViewLoan()
        {
            DataGridViewRow? row = loansGrid.CurrentRow;

            if (row == null)
            {
                MessageBox.Show("Выберите запись о выдаче.");
                return;
            }

            MessageBox.Show(
                "Номер выдачи: " + row.Cells["ID"].Value + "\n" +
                "Читатель: " + row.Cells["Читатель"].Value + "\n" +
                "Книга: " + row.Cells["Название книги"].Value + "\n" +
                "Дата выдачи: " + row.Cells["Дата выдачи"].Value + "\n" +
                "Дата возврата: " + row.Cells["Дата возврата"].Value + "\n" +
                "Статус: " + row.Cells["Статус"].Value,
                "Информация о выдаче",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private string GetNextId()
        {
            int maxId = 0;

            foreach (DataRow row in loansTable.Rows)
            {
                if (int.TryParse(Convert.ToString(row["ID"]), out int id))
                {
                    if (id > maxId)
                        maxId = id;
                }
            }

            return (maxId + 1).ToString();
        }

        private void AddField(Form form, string labelText,
            TextBox textBox, int y)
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
