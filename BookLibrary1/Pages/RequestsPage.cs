
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BookLibrary1.Pages
{
    public partial class RequestsPage : UserControl
    {
        private DataTable requestsTable = null!;
        private DataGridView requestsGrid = null!;
        private TextBox searchBox = null!;

        public RequestsPage()
        {
            InitializePage();
            LoadRequests();
        }

        private void InitializePage()
        {
            BackColor = ThemeManager.Background;

            Label title = new Label
            {
                Text = "Заявки на получение книг",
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

            searchBox.TextChanged += SearchRequests;

            Button viewButton = CreateButton("Просмотреть", 340, 82);
            Button approveButton = CreateButton("Одобрить", 460, 82);
            Button rejectButton = CreateButton("Отклонить", 580, 82);
            Button cancelButton = CreateButton("Отменить", 700, 82);

            viewButton.Click += (s, e) => ViewRequest();
            approveButton.Click += (s, e) => ChangeStatus("Одобрена");
            rejectButton.Click += (s, e) => ChangeStatus("Отклонена");
            cancelButton.Click += (s, e) => ChangeStatus("Отменена");

            requestsGrid = new DataGridView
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
            Controls.Add(viewButton);
            Controls.Add(approveButton);
            Controls.Add(rejectButton);
            Controls.Add(cancelButton);
            Controls.Add(requestsGrid);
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

        private void LoadRequests()
        {
            requestsTable = new DataTable();

            requestsTable.Columns.Add("ID");
            requestsTable.Columns.Add("Читатель");
            requestsTable.Columns.Add("Название книги");
            requestsTable.Columns.Add("Дата заявки");
            requestsTable.Columns.Add("Статус");

            requestsTable.Rows.Add("1", "Иванов Иван",
                "Преступление и наказание", "10.12.2026", "Новая");

            requestsTable.Rows.Add("2", "Петров Алексей",
                "Мастер и Маргарита", "11.12.2026", "Одобрена");

            requestsTable.Rows.Add("3", "Сидорова Анна",
                "Война и мир", "12.12.2026", "Новая");

            requestsTable.Rows.Add("4", "Смирнов Павел",
                "Отцы и дети", "13.12.2026", "Отклонена");

            requestsGrid.DataSource = requestsTable;

            requestsGrid.Columns[0].Width = 45;
            requestsGrid.Columns[1].Width = 160;
            requestsGrid.Columns[2].Width = 260;
            requestsGrid.Columns[3].Width = 140;
            requestsGrid.Columns[4].Width = 120;
        }

        private void SearchRequests(object? sender, EventArgs e)
        {
            if (requestsTable == null)
                return;

            string search = searchBox.Text.Replace("'", "''");

            requestsTable.DefaultView.RowFilter =
                $"Convert([Читатель], 'System.String') LIKE '%{search}%' OR " +
                $"Convert([Название книги], 'System.String') LIKE '%{search}%' OR " +
                $"Convert([Статус], 'System.String') LIKE '%{search}%'";
        }

        private DataGridViewRow? GetSelectedRequest()
        {
            if (requestsGrid.CurrentRow == null)
            {
                MessageBox.Show("Выберите заявку.");
                return null;
            }

            return requestsGrid.CurrentRow;
        }

        private void ViewRequest()
        {
            DataGridViewRow? row = GetSelectedRequest();

            if (row == null)
                return;

            MessageBox.Show(
                "Номер заявки: " + row.Cells["ID"].Value + "\n" +
                "Читатель: " + row.Cells["Читатель"].Value + "\n" +
                "Книга: " + row.Cells["Название книги"].Value + "\n" +
                "Дата заявки: " + row.Cells["Дата заявки"].Value + "\n" +
                "Статус: " + row.Cells["Статус"].Value,
                "Информация о заявке",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ChangeStatus(string newStatus)
        {
            DataGridViewRow? row = GetSelectedRequest();

            if (row == null)
                return;

            string currentStatus =
                Convert.ToString(row.Cells["Статус"].Value) ?? "";

            if (currentStatus == "Отменена" ||
                currentStatus == "Отклонена")
            {
                MessageBox.Show(
                    "Нельзя изменить статус этой заявки.");

                return;
            }

            DialogResult result = MessageBox.Show(
                "Изменить статус заявки на «" + newStatus + "»?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                row.Cells["Статус"].Value = newStatus;

                MessageBox.Show("Статус заявки изменён.");
            }
        }
    }
}
