using System;
using System.Data;
using System.Windows.Forms;

namespace FoodHubManagement
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Basic form setup
            this.Text = "Reports";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);

            // Create panel for buttons
            Panel buttonPanel = new Panel();
            buttonPanel.Size = new System.Drawing.Size(780, 100);
            buttonPanel.Location = new System.Drawing.Point(10, 10);
            buttonPanel.BackColor = System.Drawing.Color.White;

            // Create buttons for different reports
            Button customerReportBtn = CreateReportButton("Customer Report", 20, 20);
            Button orderReportBtn = CreateReportButton("Order Report", 150, 20);
            Button foodItemReportBtn = CreateReportButton("Food Items Report", 280, 20);
            Button salesReportBtn = CreateReportButton("Sales Report", 410, 20);

            customerReportBtn.Click += (s, e) => ShowCustomerReport();
            orderReportBtn.Click += (s, e) => ShowOrderReport();
            foodItemReportBtn.Click += (s, e) => ShowFoodItemReport();
            salesReportBtn.Click += (s, e) => ShowSalesReport();

            buttonPanel.Controls.Add(customerReportBtn);
            buttonPanel.Controls.Add(orderReportBtn);
            buttonPanel.Controls.Add(foodItemReportBtn);
            buttonPanel.Controls.Add(salesReportBtn);

            // Create DataGridView for reports
            DataGridView reportGridView = new DataGridView();
            reportGridView.Size = new System.Drawing.Size(780, 450);
            reportGridView.Location = new System.Drawing.Point(10, 120);
            reportGridView.BackgroundColor = System.Drawing.Color.White;
            reportGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.Controls.Add(buttonPanel);
            this.Controls.Add(reportGridView);
            
            this.ResumeLayout(false);
        }

        private Button CreateReportButton(string text, int x, int y)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new System.Drawing.Size(120, 35);
            btn.Location = new System.Drawing.Point(x, y);
            btn.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            btn.ForeColor = System.Drawing.Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            return btn;
        }

        private void ShowCustomerReport()
        {
            try
            {
                string query = @"SELECT CustomerName, NIC, ContactNumber, City, 
                               COUNT(o.OrderNo) as TotalOrders,
                               ISNULL(SUM(o.OrderAmount), 0) as TotalSpent
                               FROM Customers c
                               LEFT JOIN Orders o ON c.CustomerID = o.CustomerID
                               GROUP BY c.CustomerID, CustomerName, NIC, ContactNumber, City
                               ORDER BY TotalSpent DESC";
                
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                DataGridView grid = this.Controls[1] as DataGridView;
                grid.DataSource = dt;
                
                MessageBox.Show("Customer report loaded successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customer report: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowOrderReport()
        {
            try
            {
                string query = @"SELECT o.OrderNo, c.CustomerName, o.OrderDate, o.OrderStatus, 
                               o.PaymentMethod, o.OrderAmount, r.FirstName + ' ' + r.LastName as RiderName
                               FROM Orders o
                               INNER JOIN Customers c ON o.CustomerID = c.CustomerID
                               LEFT JOIN Riders r ON o.RiderEmployeeNumber = r.EmployeeNumber
                               ORDER BY o.OrderDate DESC";
                
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                DataGridView grid = this.Controls[1] as DataGridView;
                grid.DataSource = dt;
                
                MessageBox.Show("Order report loaded successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading order report: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowFoodItemReport()
        {
            try
            {
                string query = @"SELECT f.ItemName, f.ItemCategory, f.Price, f.IsActive,
                               COUNT(oi.OrderNo) as TimesOrdered,
                               ISNULL(SUM(oi.Quantity), 0) as TotalQuantitySold,
                               ISNULL(SUM(oi.TotalPrice), 0) as TotalRevenue
                               FROM FoodItems f
                               LEFT JOIN OrderItems oi ON f.ItemNumber = oi.ItemNumber
                               GROUP BY f.ItemNumber, f.ItemName, f.ItemCategory, f.Price, f.IsActive
                               ORDER BY TotalRevenue DESC";
                
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                DataGridView grid = this.Controls[1] as DataGridView;
                grid.DataSource = dt;
                
                MessageBox.Show("Food items report loaded successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading food items report: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowSalesReport()
        {
            try
            {
                string query = @"SELECT 
                               CONVERT(VARCHAR(10), OrderDate, 101) as Date,
                               COUNT(OrderNo) as TotalOrders,
                               SUM(OrderAmount) as TotalSales,
                               AVG(OrderAmount) as AverageOrderValue
                               FROM Orders
                               WHERE OrderStatus != 'Cancelled'
                               GROUP BY CONVERT(VARCHAR(10), OrderDate, 101)
                               ORDER BY Date DESC";
                
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                DataGridView grid = this.Controls[1] as DataGridView;
                grid.DataSource = dt;
                
                MessageBox.Show("Sales report loaded successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales report: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}