using System;
using System.Drawing;
using System.Windows.Forms;

namespace FoodHubManagement
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel mainPanel;
        private Panel loginPanel;
        private Label titleLabel;
        private Label usernameLabel;
        private Label passwordLabel;
        private TextBox usernameTextBox;
        private TextBox passwordTextBox;
        private Button loginButton;
        private Button exitButton;
        private PictureBox logoPictureBox;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.mainPanel = new Panel();
            this.loginPanel = new Panel();
            this.titleLabel = new Label();
            this.usernameLabel = new Label();
            this.passwordLabel = new Label();
            this.usernameTextBox = new TextBox();
            this.passwordTextBox = new TextBox();
            this.loginButton = new Button();
            this.exitButton = new Button();
            this.logoPictureBox = new PictureBox();
            this.mainPanel.SuspendLayout();
            this.loginPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.SuspendLayout();

            // mainPanel
            this.mainPanel.BackColor = Color.FromArgb(41, 128, 185);
            this.mainPanel.Controls.Add(this.loginPanel);
            this.mainPanel.Dock = DockStyle.Fill;
            this.mainPanel.Location = new Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new Size(800, 600);
            this.mainPanel.TabIndex = 0;

            // loginPanel
            this.loginPanel.BackColor = Color.White;
            this.loginPanel.Controls.Add(this.logoPictureBox);
            this.loginPanel.Controls.Add(this.titleLabel);
            this.loginPanel.Controls.Add(this.usernameLabel);
            this.loginPanel.Controls.Add(this.usernameTextBox);
            this.loginPanel.Controls.Add(this.passwordLabel);
            this.loginPanel.Controls.Add(this.passwordTextBox);
            this.loginPanel.Controls.Add(this.loginButton);
            this.loginPanel.Controls.Add(this.exitButton);
            this.loginPanel.Location = new Point(250, 150);
            this.loginPanel.Name = "loginPanel";
            this.loginPanel.Size = new Size(300, 300);
            this.loginPanel.TabIndex = 0;
            this.loginPanel.Paint += new PaintEventHandler(this.loginPanel_Paint);

            // logoPictureBox
            this.logoPictureBox.BackColor = Color.FromArgb(41, 128, 185);
            this.logoPictureBox.Location = new Point(125, 20);
            this.logoPictureBox.Name = "logoPictureBox";
            this.logoPictureBox.Size = new Size(50, 50);
            this.logoPictureBox.TabIndex = 0;
            this.logoPictureBox.TabStop = false;

            // titleLabel
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.FromArgb(41, 128, 185);
            this.titleLabel.Location = new Point(85, 80);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new Size(130, 30);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "FoodHub";

            // usernameLabel
            this.usernameLabel.AutoSize = true;
            this.usernameLabel.Font = new Font("Segoe UI", 10F);
            this.usernameLabel.Location = new Point(30, 130);
            this.usernameLabel.Name = "usernameLabel";
            this.usernameLabel.Size = new Size(74, 19);
            this.usernameLabel.TabIndex = 2;
            this.usernameLabel.Text = "Username:";

            // usernameTextBox
            this.usernameTextBox.Font = new Font("Segoe UI", 10F);
            this.usernameTextBox.Location = new Point(30, 150);
            this.usernameTextBox.Name = "usernameTextBox";
            this.usernameTextBox.Size = new Size(240, 25);
            this.usernameTextBox.TabIndex = 0;

            // passwordLabel
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new Font("Segoe UI", 10F);
            this.passwordLabel.Location = new Point(30, 185);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new Size(70, 19);
            this.passwordLabel.TabIndex = 4;
            this.passwordLabel.Text = "Password:";

            // passwordTextBox
            this.passwordTextBox.Font = new Font("Segoe UI", 10F);
            this.passwordTextBox.Location = new Point(30, 205);
            this.passwordTextBox.Name = "passwordTextBox";
            this.passwordTextBox.PasswordChar = '*';
            this.passwordTextBox.Size = new Size(240, 25);
            this.passwordTextBox.TabIndex = 1;

            // loginButton
            this.loginButton.BackColor = Color.FromArgb(39, 174, 96);
            this.loginButton.FlatAppearance.BorderSize = 0;
            this.loginButton.FlatStyle = FlatStyle.Flat;
            this.loginButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.loginButton.ForeColor = Color.White;
            this.loginButton.Location = new Point(30, 245);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new Size(110, 35);
            this.loginButton.TabIndex = 2;
            this.loginButton.Text = "Login";
            this.loginButton.UseVisualStyleBackColor = false;
            this.loginButton.Click += new EventHandler(this.loginButton_Click);

            // exitButton
            this.exitButton.BackColor = Color.FromArgb(231, 76, 60);
            this.exitButton.FlatAppearance.BorderSize = 0;
            this.exitButton.FlatStyle = FlatStyle.Flat;
            this.exitButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.exitButton.ForeColor = Color.White;
            this.exitButton.Location = new Point(160, 245);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new Size(110, 35);
            this.exitButton.TabIndex = 3;
            this.exitButton.Text = "Exit";
            this.exitButton.UseVisualStyleBackColor = false;
            this.exitButton.Click += new EventHandler(this.exitButton_Click);

            // LoginForm
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 600);
            this.Controls.Add(this.mainPanel);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "LoginForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "FoodHub Management - Login";
            this.mainPanel.ResumeLayout(false);
            this.loginPanel.ResumeLayout(false);
            this.loginPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.ResumeLayout(false);
        }

        private void loginPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            using (Pen pen = new Pen(Color.FromArgb(41, 128, 185), 2))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
            }
        }
    }
}