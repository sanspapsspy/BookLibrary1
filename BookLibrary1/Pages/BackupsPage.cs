
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BookLibrary1.Pages
{
    public partial class BackupsPage : UserControl
    {
        private DataTable backupsTable = null!;
        private DataGridView backupsGrid = null!;

        public BackupsPage()
        {
            InitializePage();
            LoadBackups();
        }

        private void InitializePage()
        {
            Dock = DockStyle.Fill;
            BackColor = ThemeManager.Background;

            Label title = new Label
            {
                Text = "Резервные копии",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                Location = new Point(25, 20),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "Создание и управление резервными копиями базы данных",
                Font = new Font("Segoe UI", 10),
                ForeColor = ThemeManager.SecondaryText,
                Location = new Point(27, 58),
                AutoSize = true
            };

            Button createButton = CreateButton("Создать копию", 25, 100);
            Button restoreButton = CreateButton("Восстановить", 155, 100);
            Button deleteButton = CreateButton("Удалить", 285, 100);
            Button refreshButton = CreateButton("Обновить", 415, 100);

            createButton.Click += (s, e) => CreateBackup();
            restoreButton.Click += (s, e) => RestoreBackup();
            deleteButton.Click += (s, e) => DeleteBackup();
            refreshButton.Click += (s, e) => LoadBackups();

            backupsGrid = new DataGridView
            {
                Location = new Point(25, 155),
                Size = new Size(900, 420),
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
            Controls.Add(createButton);
            Controls.Add(restoreButton);
            Controls.Add(deleteButton);
            Controls.Add(refreshButton);
            Controls.Add(backupsGrid);
        }

        private Button CreateButton(string text, int x, int y)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(120, 35),
                BackColor = ThemeManager.ButtonColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            return button;
        }

        private void LoadBackups()
        {
            backupsTable = new DataTable();

            backupsTable.Columns.Add("ID");
            backupsTable.Columns.Add("Название");
            backupsTable.Columns.Add("Дата создания");
            backupsTable.Columns.Add("Размер");
            backupsTable.Columns.Add("Статус");

            backupsTable.Rows.Add(
                "1",
                "backup_10_12_2026",
                "10.12.2026 14:30",
                "2,5 МБ",
                "Готова");

            backupsTable.Rows.Add(
                "2",
                "backup_12_12_2026",
                "12.12.2026 16:45",
                "2,8 МБ",
                "Готова");

            backupsGrid.DataSource = backupsTable;

            ApplyTheme();
        }

        private void ApplyTheme()
        {
            backupsGrid.BackgroundColor = ThemeManager.PanelBackground;
            backupsGrid.GridColor = ThemeManager.BorderColor;

            backupsGrid.DefaultCellStyle.BackColor =
                ThemeManager.PanelBackground;

            backupsGrid.DefaultCellStyle.ForeColor =
                ThemeManager.TextColor;

            backupsGrid.DefaultCellStyle.SelectionBackColor =
                ThemeManager.ButtonColor;

            backupsGrid.DefaultCellStyle.SelectionForeColor =
                Color.White;

            backupsGrid.AlternatingRowsDefaultCellStyle.BackColor =
                ThemeManager.Background;

            backupsGrid.ColumnHeadersDefaultCellStyle.BackColor =
                ThemeManager.SidebarBackground;

            backupsGrid.ColumnHeadersDefaultCellStyle.ForeColor =
                ThemeManager.TextColor;

            backupsGrid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            backupsGrid.RowTemplate.Height = 35;

            int[] widths = { 45, 230, 190, 110, 120 };

            for (int i = 0; i < widths.Length; i++)
            {
                backupsGrid.Columns[i].Width = widths[i];
            }
        }

        private void CreateBackup()
        {
            DialogResult result = MessageBox.Show(
                "Создать новую резервную копию?",
                "Создание резервной копии",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            int nextId = GetNextId();

            string name =
                "backup_" + DateTime.Now.ToString("dd_MM_yyyy_HH_mm");

            backupsTable.Rows.Add(
                nextId.ToString(),
                name,
                DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                "Не определён",
                "Демонстрационная");

            MessageBox.Show(
                "Запись резервной копии добавлена.\n\n" +
                "Реальное копирование базы будет подключено через API.",
                "Информация",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void RestoreBackup()
        {
            DataGridViewRow? row = backupsGrid.CurrentRow;

            if (row == null)
            {
                MessageBox.Show("Выберите резервную копию.");
                return;
            }

            string status =
                Convert.ToString(row.Cells["Статус"].Value) ?? "";

            if (status != "Готова")
            {
                MessageBox.Show(
                    "Эта запись пока не содержит реальной резервной копии.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Вы действительно хотите восстановить выбранную копию?\n" +
                "Текущие данные базы могут быть заменены.",
                "Подтверждение восстановления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                MessageBox.Show(
                    "Восстановление будет доступно после подключения API.",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void DeleteBackup()
        {
            DataGridViewRow? row = backupsGrid.CurrentRow;

            if (row == null)
            {
                MessageBox.Show("Выберите резервную копию.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Удалить выбранную запись резервной копии?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                backupsGrid.Rows.Remove(row);
                MessageBox.Show("Запись удалена.");
            }
        }

        private int GetNextId()
        {
            int maxId = 0;

            foreach (DataRow row in backupsTable.Rows)
            {
                if (int.TryParse(
                    Convert.ToString(row["ID"]), out int id))
                {
                    if (id > maxId)
                        maxId = id;
                }
            }

            return maxId + 1;
        }
    }
}
