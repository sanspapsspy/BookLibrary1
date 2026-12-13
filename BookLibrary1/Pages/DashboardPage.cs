
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BookLibrary1.Pages
{
    public partial class DashboardPage : UserControl
    {
        public DashboardPage()
        {
            InitializeComponent();
            BuildPage();
        }

        private void BuildPage()
        {
            Controls.Clear();

            BackColor = ThemeManager.Background;
            Dock = DockStyle.Fill;

            // Заголовок
            Label title = new Label
            {
                Text = "Главная",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                Location = new Point(28, 22),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "Общая информация о работе библиотеки",
                Font = new Font("Segoe UI", 10),
                ForeColor = ThemeManager.SecondaryText,
                Location = new Point(30, 65),
                AutoSize = true
            };

            Controls.Add(title);
            Controls.Add(subtitle);

            // Карточки статистики
            FlowLayoutPanel statsPanel = new FlowLayoutPanel
            {
                Location = new Point(25, 115),
                Size = new Size(900, 125),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = ThemeManager.Background,
                WrapContents = false,
                AutoScroll = true
            };

            statsPanel.Controls.Add(CreateStatCard("Всего книг", "—"));
            statsPanel.Controls.Add(CreateStatCard("Читатели", "—"));
            statsPanel.Controls.Add(CreateStatCard("Книги на руках", "—"));
            statsPanel.Controls.Add(CreateStatCard("Просрочки", "—"));

            Controls.Add(statsPanel);

            // Нижние информационные панели
            TableLayoutPanel infoLayout = new TableLayoutPanel
            {
                Location = new Point(25, 265),
                Size = new Size(900, 300),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = ThemeManager.Background
            };

            infoLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            infoLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            infoLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            Panel loansPanel = CreateInfoPanel(
                "Последние выдачи книг",
                "Информация о выданных книгах появится после подключения базы данных."
            );

            Panel requestsPanel = CreateInfoPanel(
                "Последние заявки",
                "Информация о заявках читателей появится после подключения базы данных."
            );

            loansPanel.Margin = new Padding(0, 0, 10, 0);
            requestsPanel.Margin = new Padding(10, 0, 0, 0);

            infoLayout.Controls.Add(loansPanel, 0, 0);
            infoLayout.Controls.Add(requestsPanel, 1, 0);

            Controls.Add(infoLayout);
        }

        private Panel CreateStatCard(string cardTitle, string value)
        {
            Panel card = new Panel
            {
                Size = new Size(205, 105),
                BackColor = ThemeManager.PanelBackground,
                Margin = new Padding(0, 0, 15, 0)
            };

            Label title = new Label
            {
                Text = cardTitle,
                Font = new Font("Segoe UI", 10),
                ForeColor = ThemeManager.SecondaryText,
                Location = new Point(15, 15),
                AutoSize = true
            };

            Label number = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                Location = new Point(15, 43),
                AutoSize = true
            };

            card.Controls.Add(title);
            card.Controls.Add(number);

            return card;
        }

        private Panel CreateInfoPanel(string panelTitle, string message)
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeManager.PanelBackground,
                Padding = new Padding(15)
            };

            Label title = new Label
            {
                Text = panelTitle,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                Location = new Point(15, 15),
                AutoSize = true
            };

            Label description = new Label
            {
                Text = message,
                Font = new Font("Segoe UI", 10),
                ForeColor = ThemeManager.SecondaryText,
                Location = new Point(15, 60),
                MaximumSize = new Size(380, 0),
                AutoSize = true
            };

            panel.Controls.Add(title);
            panel.Controls.Add(description);

            return panel;
        }
    }
}
