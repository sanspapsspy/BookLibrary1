
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BookLibrary1
{
    public class MainForm : Form
    {
        private TabControl tabs;

        public MainForm()
        {
            InitializeMainForm();
        }

        private void InitializeMainForm()
        {
            Text = "BookLibrary — Управление библиотекой";
            Size = new Size(1200, 750);
            MinimumSize = new Size(950, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);

            // Верхняя панель
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.FromArgb(35, 55, 80)
            };

            Label title = new Label
            {
                Text = "BookLibrary",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            Label userInfo = new Label
            {
                Text = "Пользователь: Администратор",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            header.Resize += (s, e) =>
            {
                userInfo.Location = new Point(
                    header.Width - userInfo.Width - 25, 23);
            };

            header.Controls.Add(title);
            header.Controls.Add(userInfo);

            // Вкладки
            tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10)
            };

            // 1. Каталог
            AddTab(
                "Каталог книг",
                new string[] { "ID", "Название", "Автор", "Год", "ISBN", "Доступно" },
                new string[] { "Добавить книгу", "Изменить", "Удалить", "Обновить" },
                true
            );

            // 2. Заявки
            AddTab(
                "Заявки",
                new string[] { "ID", "Читатель", "Книга", "Дата", "Статус" },
                new string[] { "Одобрить", "Отклонить", "Отменить", "Обновить" }
            );

            // 3. Выдача
            AddTab(
                "Выдача книг",
                new string[] { "ID", "Читатель", "Книга", "Инвентарный номер", "Дата выдачи", "Срок возврата" },
                new string[] { "Оформить выдачу", "Обновить" }
            );

            // 4. Возврат
            AddTab(
                "Возврат книг",
                new string[] { "ID", "Читатель", "Книга", "Дата выдачи", "Срок возврата" },
                new string[] { "Оформить возврат", "Обновить" },
                true
            );

            // 5. Просрочки
            AddTab(
                "Просрочки",
                new string[] { "ID", "Читатель", "Книга", "Инвентарный номер", "Срок возврата", "Дней просрочки" },
                new string[] { "Обновить" }
            );

            // 6. Квитанции
            AddTab(
                "Квитанции",
                new string[] { "ID", "Номер", "Читатель", "Тип", "Статус", "Дата создания" },
                new string[] { "Просмотреть", "Печать", "Обновить" },
                true
            );

            // 7. Пользователи
            AddTab(
                "Пользователи",
                new string[] { "ID", "ФИО", "Логин", "Роль", "Заблокирован", "Дата регистрации" },
                new string[] { "Добавить", "Изменить", "Заблокировать", "Обновить" },
                true
            );

            // 8. Резервное копирование
            AddTab(
                "Резервные копии",
                new string[] { "Название файла", "Дата создания", "Размер", "Статус" },
                new string[] { "Создать копию", "Восстановить", "Обновить" }
            );

            Controls.Add(tabs);
            Controls.Add(header);
        }

        private void AddTab(
            string tabName,
            string[] columns,
            string[] buttons,
            bool showSearch = false)
        {
            TabPage page = new TabPage(tabName)
            {
                BackColor = Color.White
            };

            // Панель управления
            Panel toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.FromArgb(248, 249, 252)
            };

            int x = 10;

            // Поиск
            if (showSearch)
            {
                TextBox search = new TextBox
                {
                    Location = new Point(x, 17),
                    Size = new Size(210, 30),
                    Font = new Font("Segoe UI", 10),
                    PlaceholderText = "Поиск..."
                };

                toolbar.Controls.Add(search);
                x += 220;
            }

            // Кнопки
            foreach (string buttonName in buttons)
            {
                Button button = new Button
                {
                    Text = buttonName,
                    Location = new Point(x, 13),
                    Size = new Size(125, 35),
                    BackColor = Color.FromArgb(45, 105, 165),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9)
                };

                button.FlatAppearance.BorderSize = 0;

                button.Click += (sender, e) =>
                {
                    MessageBox.Show(
                        "Функция «" + buttonName +
                        "» будет подключена к серверному API.",
                        "BookLibrary",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                };

                toolbar.Controls.Add(button);
                x += 135;
            }

            // Таблица
            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10),
                ColumnHeadersHeight = 40,
                RowTemplate = { Height = 35 }
            };

            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(230, 236, 244);
            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(35, 55, 80);
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            foreach (string column in columns)
            {
                grid.Columns.Add(column, column);
            }

            page.Controls.Add(grid);
            page.Controls.Add(toolbar);

            tabs.TabPages.Add(page);
        }
    }
}
