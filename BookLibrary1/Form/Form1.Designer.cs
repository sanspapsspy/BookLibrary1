namespace BookLibrary1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PanelLogin = new Panel();
            lblLogin = new Label();
            lblTitle = new Label();
            txtPassword = new TextBox();
            lblPassword = new Label();
            btnLogin = new Button();
            txtLogin = new TextBox();
            PanelLogin.SuspendLayout();
            SuspendLayout();
            // 
            // PanelLogin
            // 
            PanelLogin.Controls.Add(lblLogin);
            PanelLogin.Controls.Add(lblTitle);
            PanelLogin.Controls.Add(txtPassword);
            PanelLogin.Location = new Point(170, 12);
            PanelLogin.Name = "PanelLogin";
            PanelLogin.Size = new Size(420, 400);
            PanelLogin.TabIndex = 0;
            PanelLogin.Paint += panel1_Paint;
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(195, 168);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(41, 15);
            lblLogin.TabIndex = 4;
            lblLogin.Text = "Логин";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(185, 26);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(70, 15);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "BookLibrary";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(170, 289);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Введите пароль";
            txtPassword.Size = new Size(100, 23);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TextChanged += textBox1_TextChanged;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(365, 259);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(49, 15);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Пароль";
            lblPassword.Click += label2_Click;
            // 
            // btnLogin
            // 
            btnLogin.ImageAlign = ContentAlignment.TopRight;
            btnLogin.Location = new Point(291, 361);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(209, 24);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Войти";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(340, 210);
            txtLogin.Name = "txtLogin";
            txtLogin.PlaceholderText = "Введите логин";
            txtLogin.Size = new Size(100, 23);
            txtLogin.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtLogin);
            Controls.Add(btnLogin);
            Controls.Add(lblPassword);
            Controls.Add(PanelLogin);
            Name = "Form1";
            Text = "Form1";
            PanelLogin.ResumeLayout(false);
            PanelLogin.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel PanelLogin;
        private Label lblTitle;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private TextBox txtLogin;
        private Label lblLogin;
    }
}
