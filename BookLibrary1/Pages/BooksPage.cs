
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BookLibrary1.Pages
{
    public partial class BooksPage : UserControl
    {
        private DataTable booksTable = null!;
        private DataGridView booksGrid = null!;
        private TextBox searchBox = null!;

        public BooksPage()
        {
            InitializePage();
            LoadBooks();
        }

        private void InitializePage()
        {
            BackColor = ThemeManager.Background;

            Label title = new Label
            {
                Text = "Каталог книг",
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

            searchBox.TextChanged += SearchBooks;

            Button addButton = CreateButton("Добавить", 340, 82);
            Button editButton = CreateButton("Изменить", 460, 82);
            Button deleteButton = CreateButton("Удалить", 580, 82);

            addButton.Click += (s, e) => AddBook();
            editButton.Click += (s, e) => EditBook();
            deleteButton.Click += (s, e) => DeleteBook();

            booksGrid = new DataGridView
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
            Controls.Add(editButton);
            Controls.Add(deleteButton);
            Controls.Add(booksGrid);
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

        private void LoadBooks()
        {
            booksTable = new DataTable();

            booksTable.Columns.Add("ID");
            booksTable.Columns.Add("Название");
            booksTable.Columns.Add("Автор");
            booksTable.Columns.Add("ISBN");
            booksTable.Columns.Add("Год издания");

            booksTable.Rows.Add("1", "Преступление и наказание",
                "Фёдор Достоевский", "978-5-17-090000-1", "1866");

            booksTable.Rows.Add("2", "Мастер и Маргарита",
                "Михаил Булгаков", "978-5-17-090000-2", "1967");

            booksTable.Rows.Add("3", "Война и мир",
                "Лев Толстой", "978-5-17-090000-3", "1869");

            booksTable.Rows.Add("4", "Отцы и дети",
                "Иван Тургенев", "978-5-17-090000-4", "1862");

            booksGrid.DataSource = booksTable;

            booksGrid.Columns[0].Width = 45;
            booksGrid.Columns[1].Width = 260;
            booksGrid.Columns[2].Width = 200;
            booksGrid.Columns[3].Width = 190;
            booksGrid.Columns[4].Width = 110;
        }

        private void SearchBooks(object? sender, EventArgs e)
        {
            if (booksTable == null)
                return;

            string search = searchBox.Text.Replace("'", "''");

            booksTable.DefaultView.RowFilter =
                $"Convert([Название], 'System.String') LIKE '%{search}%' OR " +
                $"Convert([Автор], 'System.String') LIKE '%{search}%' OR " +
                $"Convert([ISBN], 'System.String') LIKE '%{search}%'";
        }

        private void AddBook()
        {
            if (!ShowBookDialog("Добавление книги", null,
                out string bookTitle, out string author,
                out string isbn, out string year))
                return;

            string id = GetNextId();

            booksTable.Rows.Add(id, bookTitle, author, isbn, year);
        }

        private void EditBook()
        {
            DataGridViewRow? row = booksGrid.CurrentRow;

            if (row == null)
            {
                MessageBox.Show("Выберите книгу.");
                return;
            }

            if (!ShowBookDialog("Изменение книги", row,
                out string bookTitle, out string author,
                out string isbn, out string year))
                return;

            row.Cells["Название"].Value = bookTitle;
            row.Cells["Автор"].Value = author;
            row.Cells["ISBN"].Value = isbn;
            row.Cells["Год издания"].Value = year;
        }

        private void DeleteBook()
        {
            DataGridViewRow? row = booksGrid.CurrentRow;

            if (row == null)
            {
                MessageBox.Show("Выберите книгу.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Удалить выбранную книгу?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                booksGrid.Rows.Remove(row);
            }
        }

        private string GetNextId()
        {
            int maxId = 0;

            foreach (DataRow row in booksTable.Rows)
            {
                if (int.TryParse(Convert.ToString(row["ID"]), out int id))
                {
                    if (id > maxId)
                        maxId = id;
                }
            }

            return (maxId + 1).ToString();
        }

        private bool ShowBookDialog(
            string title,
            DataGridViewRow? row,
            out string resultTitle,
            out string resultAuthor,
            out string resultIsbn,
            out string resultYear)
        {
            resultTitle = "";
            resultAuthor = "";
            resultIsbn = "";
            resultYear = "";

            Form dialog = new Form
            {
                Text = title,
                Size = new Size(400, 390),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = ThemeManager.Background
            };

            TextBox titleBox = new TextBox();
            TextBox authorBox = new TextBox();
            TextBox isbnBox = new TextBox();
            TextBox yearBox = new TextBox();

            AddField(dialog, "Название книги", titleBox, 25);
            AddField(dialog, "Автор", authorBox, 90);
            AddField(dialog, "ISBN", isbnBox, 155);
            AddField(dialog, "Год издания", yearBox, 220);

            if (row != null)
            {
                titleBox.Text = Convert.ToString(
                    row.Cells["Название"].Value) ?? "";

                authorBox.Text = Convert.ToString(
                    row.Cells["Автор"].Value) ?? "";

                isbnBox.Text = Convert.ToString(
                    row.Cells["ISBN"].Value) ?? "";

                yearBox.Text = Convert.ToString(
                    row.Cells["Год издания"].Value) ?? "";
            }

            Button saveButton = CreateButton("Сохранить", 55, 295);
            Button cancelButton = CreateButton("Отмена", 200, 295);

            saveButton.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(titleBox.Text) ||
                    string.IsNullOrWhiteSpace(authorBox.Text))
                {
                    MessageBox.Show("Заполните название и автора.");
                    return;
                }

                if (!int.TryParse(yearBox.Text, out int year) ||
                    year < 1 || year > 2100)
                {
                    MessageBox.Show("Введите корректный год издания.");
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

            DialogResult dialogResult = dialog.ShowDialog(this);

            if (dialogResult == DialogResult.OK)
            {
                resultTitle = titleBox.Text.Trim();
                resultAuthor = authorBox.Text.Trim();
                resultIsbn = isbnBox.Text.Trim();
                resultYear = yearBox.Text.Trim();
            }

            return dialogResult == DialogResult.OK;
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
