
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BookLibrary1.Pages
{
    public partial class UsersPage : UserControl
    {
        private DataTable usersTable = null!;
        private DataGridView usersGrid = null!;
        private TextBox searchBox = null!;

        public UsersPage()
        {
            InitializePage();
            LoadUsers();
        }

        private void InitializePage()
        {
            Dock = DockStyle.Fill;
            BackColor = ThemeManager.Background;

            Label title = new Label
            {
                Text = "Пользователи",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                Location = new Point(25, 20),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "Управление читателями и администраторами библиотеки",
                Font = new Font("Segoe UI", 10),
                ForeColor = ThemeManager.SecondaryText,
                Location = new Point(27, 58),
                AutoSize = true
            };

            searchBox = new TextBox
            {
                Location = new Point(25, 100),
                Size = new Size(280, 32),
                Font = new Font("Segoe UI", 10),
                BackColor = ThemeManager.PanelBackground,
                ForeColor = ThemeManager.TextColor
            };

            searchBox.TextChanged += SearchUsers;

            Button addButton = CreateButton("Добавить", 320, 97);
            Button editButton = CreateButton("Изменить", 435, 97);
            Button deleteButton = CreateButton("Удалить", 550, 97);
            Button viewButton = CreateButton("Просмотреть", 665, 97);

            addButton.Click += (s, e) => AddUser();
            editButton.Click += (s, e) => EditUser();
            deleteButton.Click += (s, e) => DeleteUser();
            viewButton.Click += (s, e) => ViewUser();

            usersGrid = new DataGridView
            {
                Location = new Point(25, 150),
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
            Controls.Add(editButton);
            Controls.Add(deleteButton);
            Controls.Add(viewButton);
            Controls.Add(usersGrid);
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

        private void LoadUsers()
        {
            usersTable = new DataTable();

            usersTable.Columns.Add("ID");
            usersTable.Columns.Add("ФИО");
            usersTable.Columns.Add("Электронная почта");
            usersTable.Columns.Add("Роль");
            usersTable.Columns.Add("Статус");

            usersTable.Rows.Add(
                "1", "Иванов Иван",
                "ivanov@mail.ru", "Читатель", "Активен");

            usersTable.Rows.Add(
                "2", "Петров Алексей",
                "petrov@mail.ru", "Читатель", "Активен");

            usersTable.Rows.Add(
                "3", "Сидорова Анна",
                "sidorova@mail.ru", "Читатель", "Активен");

            usersTable.Rows.Add(
                "4", "Администратор",
                "admin@mail.ru", "Администратор", "Активен");

            usersGrid.DataSource = usersTable;

            ApplyTheme();
        }

        private void ApplyTheme()
        {
            usersGrid.BackgroundColor = ThemeManager.PanelBackground;
            usersGrid.GridColor = ThemeManager.BorderColor;

            usersGrid.DefaultCellStyle.BackColor =
                ThemeManager.PanelBackground;

            usersGrid.DefaultCellStyle.ForeColor =
                ThemeManager.TextColor;

            usersGrid.DefaultCellStyle.SelectionBackColor =
                ThemeManager.ButtonColor;

            usersGrid.DefaultCellStyle.SelectionForeColor =
                Color.White;

            usersGrid.AlternatingRowsDefaultCellStyle.BackColor =
                ThemeManager.Background;

            usersGrid.ColumnHeadersDefaultCellStyle.BackColor =
                ThemeManager.SidebarBackground;

            usersGrid.ColumnHeadersDefaultCellStyle.ForeColor =
                ThemeManager.TextColor;

            usersGrid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            usersGrid.RowTemplate.Height = 35;

            int[] widths = { 45, 190, 220, 160, 120 };

            for (int i = 0; i < widths.Length; i++)
            {
                usersGrid.Columns[i].Width = widths[i];
            }
        }

        private void SearchUsers(object? sender, EventArgs e)
        {
            if (usersTable == null)
                return;

            string search = searchBox.Text.Replace("'", "''");

            usersTable.DefaultView.RowFilter =
                $"[ФИО] LIKE '%{search}%' OR " +
                $"[Электронная почта] LIKE '%{search}%' OR " +
                $"[Роль] LIKE '%{search}%' OR " +
                $"[Статус] LIKE '%{search}%'";
        }

        private DataGridViewRow? GetSelectedUser()
        {
            if (usersGrid.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя.");
                return null;
            }

            return usersGrid.CurrentRow;
        }

        private void AddUser()
        {
            ShowUserDialog(null);
        }

        private void EditUser()
        {
            DataGridViewRow? row = GetSelectedUser();

            if (row == null)
                return;

            ShowUserDialog(row);
        }

        private void ShowUserDialog(DataGridViewRow? row)
        {
            bool isEdit = row != null;

            Form dialog = new Form
            {
                Text = isEdit ? "Изменение пользователя" :
                                "Добавление пользователя",
                Size = new Size(410, 390),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = ThemeManager.Background
            };

            TextBox nameBox = new TextBox
            {
                Text = isEdit ? Convert.ToString(row!.Cells["ФИО"].Value) : ""
            };

            TextBox emailBox = new TextBox
            {
                Text = isEdit ? Convert.ToString(
                    row!.Cells["Электронная почта"].Value) : ""
            };

            ComboBox roleBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = ThemeManager.PanelBackground,
                ForeColor = ThemeManager.TextColor
            };

            roleBox.Items.Add("Читатель");
            roleBox.Items.Add("Администратор");

            roleBox.SelectedItem = isEdit
                ? Convert.ToString(row!.Cells["Роль"].Value)
                : "Читатель";

            ComboBox statusBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = ThemeManager.PanelBackground,
                ForeColor = ThemeManager.TextColor
            };

            statusBox.Items.Add("Активен");
            statusBox.Items.Add("Заблокирован");

            statusBox.SelectedItem = isEdit
                ? Convert.ToString(row!.Cells["Статус"].Value)
                : "Активен";

            AddField(dialog, "ФИО пользователя", nameBox, 20);
            AddField(dialog, "Электронная почта", emailBox, 85);

            AddComboField(dialog, "Роль", roleBox, 150);
            AddComboField(dialog, "Статус", statusBox, 215);

            Button saveButton = CreateButton("Сохранить", 65, 295);
            Button cancelButton = CreateButton("Отмена", 210, 295);

            saveButton.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(nameBox.Text) ||
                    string.IsNullOrWhiteSpace(emailBox.Text))
                {
                    MessageBox.Show("Заполните все поля.");
                    return;
                }

                if (!emailBox.Text.Contains("@") ||
                    !emailBox.Text.Contains("."))
                {
                    MessageBox.Show("Введите корректную электронную почту.");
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

            dialog.Controls.Add(saveButton);
            dialog.Controls.Add(cancelButton);

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            if (isEdit)
            {
                row!.Cells["ФИО"].Value = nameBox.Text.Trim();
                row.Cells["Электронная почта"].Value =
                    emailBox.Text.Trim();
                row.Cells["Роль"].Value = roleBox.SelectedItem;
                row.Cells["Статус"].Value = statusBox.SelectedItem;
            }
            else
            {
                usersTable.Rows.Add(
                    GetNextId(),
                    nameBox.Text.Trim(),
                    emailBox.Text.Trim(),
                    roleBox.SelectedItem,
                    statusBox.SelectedItem);
            }

            MessageBox.Show(
                isEdit ? "Данные пользователя изменены." :
                         "Пользователь добавлен.");
        }

        private void DeleteUser()
        {
            DataGridViewRow? row = GetSelectedUser();

            if (row == null)
                return;

            string role = Convert.ToString(
                row.Cells["Роль"].Value) ?? "";

            if (role == "Администратор")
            {
                MessageBox.Show(
                    "Нельзя удалить администратора через эту страницу.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Вы действительно хотите удалить этого пользователя?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                usersGrid.Rows.Remove(row);
                MessageBox.Show("Пользователь удалён.");
            }
        }

        private void ViewUser()
        {
            DataGridViewRow? row = GetSelectedUser();

            if (row == null)
                return;

            MessageBox.Show(
                "ID: " + row.Cells["ID"].Value + "\n" +
                "ФИО: " + row.Cells["ФИО"].Value + "\n" +
                "Электронная почта: " +
                row.Cells["Электронная почта"].Value + "\n" +
                "Роль: " + row.Cells["Роль"].Value + "\n" +
                "Статус: " + row.Cells["Статус"].Value,
                "Информация о пользователе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private string GetNextId()
        {
            int maxId = 0;

            foreach (DataRow row in usersTable.Rows)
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
            textBox.Size = new Size(335, 25);
            textBox.BackColor = ThemeManager.PanelBackground;
            textBox.ForeColor = ThemeManager.TextColor;

            form.Controls.Add(label);
            form.Controls.Add(textBox);
        }

        private void AddComboField(
            Form form,
            string labelText,
            ComboBox comboBox,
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

            comboBox.Location = new Point(25, y + 22);
            comboBox.Size = new Size(335, 28);

            form.Controls.Add(label);
            form.Controls.Add(comboBox);
        }
    }
}
