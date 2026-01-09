using System;
using System.Windows.Forms;

namespace FoodHubManagement
{
    public partial class LoginForm : Form
    {
        private const string VALID_USERNAME = "admin";
        private const string VALID_PASSWORD = "admin123";

        public LoginForm()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += LoginForm_KeyDown;
        }

        private void LoginForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                loginButton_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                exitButton_Click(sender, e);
            }
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            string username = usernameTextBox.Text.Trim();
            string password = passwordTextBox.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (username == VALID_USERNAME && password == VALID_PASSWORD)
            {
                // Test database connection before proceeding
                if (DatabaseHelper.TestConnection())
                {
                    MessageBox.Show("Login successful!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Open main dashboard
                    MainDashboard dashboard = new MainDashboard();
                    this.Hide();
                    dashboard.ShowDialog();
                    this.Show();
                }
                else
                {
                    MessageBox.Show("Database connection failed. Please check your database setup.", 
                        "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Invalid username or password!", "Login Failed", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                passwordTextBox.Clear();
                usernameTextBox.Focus();
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}