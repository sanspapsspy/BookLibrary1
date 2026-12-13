
using System;
using System.Drawing;
using System.Windows.Forms;
using BookLibrary1.Pages;

namespace BookLibrary1
{
    public class MainForm : Form
    {
        private Panel sidebar = null!;
        private Panel contentPanel = null!;
        private Label pageTitle = null!;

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

            BackColor = ThemeManager.Background;
            ForeColor = ThemeManager.TextColor;

            // Боковое меню
            sidebar = new Panel
            {
                Name = "sidebar",
                Dock = DockStyle.Left,
                Width = 235,
                BackColor = ThemeManager.SidebarBackground
            };

            Label logo = new Label
            {
                Text = "BookLibrary",
                ForeColor = ThemeManager.TextColor,
                BackColor = ThemeManager.SidebarBackground,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 85,
                TextAlign = ContentAlignment.MiddleCenter
            };

            sidebar.Controls.Add(logo);

            // Верхняя панель
            Panel header = new Panel
            {
                Name = "header",
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = ThemeManager.PanelBackground
            };

            pageTitle = new Label
            {
                Text = "Главная",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                AutoSize = true,
                Location = new Point(25, 17)
            };

            Label userInfo = new Label
            {
                Text = "Пользователь: Администратор",
                Font = new Font("Segoe UI", 10),
                ForeColor = ThemeManager.SecondaryText,
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            header.Controls.Add(pageTitle);
            header.Controls.Add(userInfo);

            header.Resize += (s, e) =>
            {
                userInfo.Location = new Point(
                    header.Width - userInfo.Width - 25, 23);
            };

            // Область страниц
            contentPanel = new Panel
            {
                Name = "contentPanel",
                Dock = DockStyle.Fill,
                BackColor = ThemeManager.Background
            };

            // Разделы меню
            string[] menuItems =
            {
                "Главная",
                "Каталог книг",
                "Заявки",
                "Выдача книг",
                "Возврат книг",
                "Просрочки",
                "Квитанции",
                "Пользователи",
                "Резервные копии",
                "Настройки"
            };

            int y = 105;

            foreach (string item in menuItems)
            {
                Button button = new Button
                {
                    Name = "menuButton_" + item,
                    Text = item,
                    Location = new Point(10, y),
                    Size = new Size(215, 43),
                    Font = new Font("Segoe UI", 10),
                    ForeColor = ThemeManager.TextColor,
                    BackColor = ThemeManager.SidebarBackground,
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(15, 0, 0, 0),
                    Cursor = Cursors.Hand
                };

                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor =
                    ThemeManager.ButtonColor;

                button.Click += (sender, e) =>
                {
                    ShowPage(item);
                };

                sidebar.Controls.Add(button);
                y += 47;
            }

            Controls.Add(contentPanel);
            Controls.Add(header);
            Controls.Add(sidebar);

            ShowPage("Главная");
        }

        // Переключение страниц
        private void ShowPage(string pageName)
        {
            contentPanel.Controls.Clear();
            pageTitle.Text = pageName;

            if (pageName == "Главная")
            {
                DashboardPage page = new DashboardPage
                {
                    Dock = DockStyle.Fill
                };

                contentPanel.Controls.Add(page);
            }
            else if (pageName == "Каталог книг")
            {
                BooksPage page = new BooksPage
                {
                    Dock = DockStyle.Fill
                };

                contentPanel.Controls.Add(page);
            }
            else if (pageName == "Заявки")
            {
                RequestsPage page = new RequestsPage
                {
                    Dock = DockStyle.Fill
                };

                contentPanel.Controls.Add(page);
            }
            else if (pageName == "Выдача книг")
            {
                LoansPage page = new LoansPage
                {
                    Dock = DockStyle.Fill
                };

                contentPanel.Controls.Add(page);
            }
            else if (pageName == "Возврат книг")
            {
                ReturnsPage page = new ReturnsPage
                {
                    Dock = DockStyle.Fill
                };

                contentPanel.Controls.Add(page);
            }
            else if (pageName == "Просрочки")
            {
                OverduePage page = new OverduePage
                {
                    Dock = DockStyle.Fill
                };

                contentPanel.Controls.Add(page);
            }
            else if (pageName == "Квитанции")
            {
                ReceiptsPage page = new ReceiptsPage
                {
                    Dock = DockStyle.Fill
                };

                contentPanel.Controls.Add(page);
            }
            else if (pageName == "Пользователи")
            {
                UsersPage page = new UsersPage
                {
                    Dock = DockStyle.Fill
                };

                contentPanel.Controls.Add(page);
            }
            else if (pageName == "Резервные копии")
            {
                BackupsPage page = new BackupsPage
                {
                    Dock = DockStyle.Fill
                };

                contentPanel.Controls.Add(page);
            }
            else if (pageName == "Настройки")
            {
                CreateSettingsPage();
            }
        }

        // Страница настроек
        private void CreateSettingsPage()
        {
            Panel settingsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = ThemeManager.Background
            };

            Label title = new Label
            {
                Text = "Настройки приложения",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                Location = new Point(25, 25),
                AutoSize = true
            };

            Label description = new Label
            {
                Text = "Информация о приложении и подключении",
                Font = new Font("Segoe UI", 11),
                ForeColor = ThemeManager.SecondaryText,
                Location = new Point(28, 75),
                AutoSize = true
            };

            // Информация о приложении
            Panel infoPanel = new Panel
            {
                Location = new Point(25, 120),
                Size = new Size(650, 310),
                BackColor = ThemeManager.PanelBackground
            };

            Label appTitle = new Label
            {
                Text = "Информация о приложении",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                Location = new Point(20, 20),
                AutoSize = true
            };

            Label appInfo = new Label
            {
                Text = "Название: BookLibrary\n" +
                       "Версия: 1.0\n" +
                       "Тип приложения: Windows Forms\n" +
                       "Назначение: Управление библиотекой",
                Font = new Font("Segoe UI", 10),
                ForeColor = ThemeManager.SecondaryText,
                Location = new Point(20, 60),
                AutoSize = true
            };

            Label userTitle = new Label
            {
                Text = "Текущий пользователь",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                Location = new Point(20, 155),
                AutoSize = true
            };

            Label userInfo = new Label
            {
                Text = "Пользователь: Администратор\n" +
                       "Роль: Администратор",
                Font = new Font("Segoe UI", 10),
                ForeColor = ThemeManager.SecondaryText,
                Location = new Point(20, 195),
                AutoSize = true
            };

            Label themeTitle = new Label
            {
                Text = "Внешний вид",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                Location = new Point(20, 250),
                AutoSize = true
            };

            Label themeInfo = new Label
            {
                Text = "Текущая тема: Тёмно-синяя",
                Font = new Font("Segoe UI", 10),
                ForeColor = ThemeManager.SecondaryText,
                Location = new Point(20, 285),
                AutoSize = true
            };

            infoPanel.Controls.Add(appTitle);
            infoPanel.Controls.Add(appInfo);
            infoPanel.Controls.Add(userTitle);
            infoPanel.Controls.Add(userInfo);
            infoPanel.Controls.Add(themeTitle);
            infoPanel.Controls.Add(themeInfo);

            // Информация о сервере
            Panel serverPanel = new Panel
            {
                Location = new Point(25, 450),
                Size = new Size(650, 150),
                BackColor = ThemeManager.PanelBackground
            };

            Label serverTitle = new Label
            {
                Text = "Подключение к серверу",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                Location = new Point(20, 20),
                AutoSize = true
            };

            Label serverAddress = new Label
            {
                Text = "Адрес API: Пока не настроен",
                Font = new Font("Segoe UI", 10),
                ForeColor = ThemeManager.SecondaryText,
                Location = new Point(20, 60),
                AutoSize = true
            };

            Label serverStatus = new Label
            {
                Text = "Состояние: Сервер не подключён",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Orange,
                Location = new Point(20, 95),
                AutoSize = true
            };

            serverPanel.Controls.Add(serverTitle);
            serverPanel.Controls.Add(serverAddress);
            serverPanel.Controls.Add(serverStatus);

            settingsPanel.Controls.Add(title);
            settingsPanel.Controls.Add(description);
            settingsPanel.Controls.Add(infoPanel);
            settingsPanel.Controls.Add(serverPanel);

            contentPanel.Controls.Add(settingsPanel);
        }
    }
}
