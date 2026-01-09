using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FoodHubManagement
{
    public partial class CustomersForm : Form
    {
        private int selectedCustomerId = -1;

        public CustomersForm()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                string query = @"SELECT CustomerID, CustomerName, NIC, DateOfBirth, ContactNumber, 
                               LocationNo, Lane, Street, City, CreatedDate 
                               FROM Customers 
                               ORDER BY CustomerName";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                customersDataGridView.DataSource = dt;

                // Format columns
                if (customersDataGridView.Columns["CustomerID"] != null)
                    customersDataGridView.Columns["CustomerID"].HeaderText = "ID";
                if (customersDataGridView.Columns["CustomerName"] != null)
                    customersDataGridView.Columns["CustomerName"].HeaderText = "Customer Name";
                if (customersDataGridView.Columns["DateOfBirth"] != null)
                    customersDataGridView.Columns["DateOfBirth"].HeaderText = "Date of Birth";
                if (customersDataGridView.Columns["ContactNumber"] != null)
                    customersDataGridView.Columns["ContactNumber"].HeaderText = "Contact";
                if (customersDataGridView.Columns["LocationNo"] != null)
                    customersDataGridView.Columns["LocationNo"].HeaderText = "Location No";
                if (customersDataGridView.Columns["CreatedDate"] != null)
                    customersDataGridView.Columns["CreatedDate"].HeaderText = "Created Date";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void customersDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (customersDataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow row = customersDataGridView.SelectedRows[0];
                selectedCustomerId = Convert.ToInt32(row.Cells["CustomerID"].Value);
                
                customerNameTextBox.Text = row.Cells["CustomerName"].Value?.ToString();
                nicTextBox.Text = row.Cells["NIC"].Value?.ToString();
                
                if (row.Cells["DateOfBirth"].Value != DBNull.Value)
                    dobDateTimePicker.Value = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
                
                contactTextBox.Text = row.Cells["ContactNumber"].Value?.ToString();
                locationTextBox.Text = row.Cells["LocationNo"].Value?.ToString();
                laneTextBox.Text = row.Cells["Lane"].Value?.ToString();
                streetTextBox.Text = row.Cells["Street"].Value?.ToString();
                cityTextBox.Text = row.Cells["City"].Value?.ToString();
            }
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                string query = @"INSERT INTO Customers (CustomerName, NIC, DateOfBirth, ContactNumber, 
                               LocationNo, Lane, Street, City) 
                               VALUES (@CustomerName, @NIC, @DateOfBirth, @ContactNumber, 
                               @LocationNo, @Lane, @Street, @City)";

                SqlParameter[] parameters = {
                    new SqlParameter("@CustomerName", customerNameTextBox.Text.Trim()),
                    new SqlParameter("@NIC", nicTextBox.Text.Trim()),
                    new SqlParameter("@DateOfBirth", dobDateTimePicker.Value.Date),
                    new SqlParameter("@ContactNumber", contactTextBox.Text.Trim()),
                    new SqlParameter("@LocationNo", locationTextBox.Text.Trim()),
                    new SqlParameter("@Lane", laneTextBox.Text.Trim()),
                    new SqlParameter("@Street", streetTextBox.Text.Trim()),
                    new SqlParameter("@City", cityTextBox.Text.Trim())
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Customer added successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadCustomers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding customer: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == -1)
            {
                MessageBox.Show("Please select a customer to update.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                string query = @"UPDATE Customers SET CustomerName = @CustomerName, NIC = @NIC, 
                               DateOfBirth = @DateOfBirth, ContactNumber = @ContactNumber, 
                               LocationNo = @LocationNo, Lane = @Lane, Street = @Street, City = @City 
                               WHERE CustomerID = @CustomerID";

                SqlParameter[] parameters = {
                    new SqlParameter("@CustomerID", selectedCustomerId),
                    new SqlParameter("@CustomerName", customerNameTextBox.Text.Trim()),
                    new SqlParameter("@NIC", nicTextBox.Text.Trim()),
                    new SqlParameter("@DateOfBirth", dobDateTimePicker.Value.Date),
                    new SqlParameter("@ContactNumber", contactTextBox.Text.Trim()),
                    new SqlParameter("@LocationNo", locationTextBox.Text.Trim()),
                    new SqlParameter("@Lane", laneTextBox.Text.Trim()),
                    new SqlParameter("@Street", streetTextBox.Text.Trim()),
                    new SqlParameter("@City", cityTextBox.Text.Trim())
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Customer updated successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCustomers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating customer: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == -1)
            {
                MessageBox.Show("Please select a customer to delete.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Check if customer has any orders
                string checkQuery = "SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID";
                SqlParameter[] checkParameters = {
                    new SqlParameter("@CustomerID", selectedCustomerId)
                };

                object orderCount = DatabaseHelper.ExecuteScalar(checkQuery, checkParameters);
                int count = Convert.ToInt32(orderCount);

                if (count > 0)
                {
                    DialogResult result = MessageBox.Show(
                        $"This customer has {count} order(s) in the system. " +
                        "Deleting this customer will also delete all their orders and order items. " +
                        "Are you sure you want to proceed?", 
                        "Confirm Delete", 
                        MessageBoxButtons.YesNo, 
                        MessageBoxIcon.Warning);

                    if (result != DialogResult.Yes)
                        return;

                    // Use transaction for safe deletion
                    using (var connection = DatabaseHelper.GetConnection())
                    {
                        connection.Open();
                        using (var transaction = connection.BeginTransaction())
                        {
                            try
                            {
                                // Delete order items first
                                string deleteOrderItemsQuery = @"DELETE FROM OrderItems WHERE OrderNo IN 
                                                               (SELECT OrderNo FROM Orders WHERE CustomerID = @CustomerID)";
                                using (var cmd = new SqlCommand(deleteOrderItemsQuery, connection, transaction))
                                {
                                    cmd.Parameters.Add(new SqlParameter("@CustomerID", selectedCustomerId));
                                    cmd.ExecuteNonQuery();
                                }

                                // Delete orders
                                string deleteOrdersQuery = "DELETE FROM Orders WHERE CustomerID = @CustomerID";
                                using (var cmd = new SqlCommand(deleteOrdersQuery, connection, transaction))
                                {
                                    cmd.Parameters.Add(new SqlParameter("@CustomerID", selectedCustomerId));
                                    cmd.ExecuteNonQuery();
                                }

                                // Delete customer
                                string deleteCustomerQuery = "DELETE FROM Customers WHERE CustomerID = @CustomerID";
                                using (var cmd = new SqlCommand(deleteCustomerQuery, connection, transaction))
                                {
                                    cmd.Parameters.Add(new SqlParameter("@CustomerID", selectedCustomerId));
                                    int deleteResult = cmd.ExecuteNonQuery();
                                    
                                    if (deleteResult > 0)
                                    {
                                        transaction.Commit();
                                        MessageBox.Show("Customer and all related data deleted successfully!", "Success", 
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                                        ClearForm();
                                        LoadCustomers();
                                    }
                                    else
                                    {
                                        transaction.Rollback();
                                        MessageBox.Show("Failed to delete customer.", "Error", 
                                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                }
                            }
                            catch
                            {
                                transaction.Rollback();
                                throw;
                            }
                        }
                    }
                }
                else
                {
                    // No orders, direct delete
                    if (MessageBox.Show("Are you sure you want to delete this customer?", "Confirm Delete", 
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string query = "DELETE FROM Customers WHERE CustomerID = @CustomerID";
                        SqlParameter[] parameters = {
                            new SqlParameter("@CustomerID", selectedCustomerId)
                        };

                        int deleteResult = DatabaseHelper.ExecuteNonQuery(query, parameters);
                        if (deleteResult > 0)
                        {
                            MessageBox.Show("Customer deleted successfully!", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                            LoadCustomers();
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 547) // Foreign key constraint violation
                {
                    MessageBox.Show("Cannot delete this customer because they have related records in the system. " +
                                  "Please remove all orders and related data first, or contact your administrator.", 
                                  "Cannot Delete - Related Data Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Database error deleting customer: " + sqlEx.Message, "Database Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting customer: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void searchTextBox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string searchText = searchTextBox.Text.Trim();
                string query = @"SELECT CustomerID, CustomerName, NIC, DateOfBirth, ContactNumber, 
                               LocationNo, Lane, Street, City, CreatedDate 
                               FROM Customers 
                               WHERE CustomerName LIKE @SearchText OR NIC LIKE @SearchText 
                               OR ContactNumber LIKE @SearchText OR City LIKE @SearchText
                               ORDER BY CustomerName";

                SqlParameter[] parameters = {
                    new SqlParameter("@SearchText", "%" + searchText + "%")
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                customersDataGridView.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching customers: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(customerNameTextBox.Text))
            {
                MessageBox.Show("Customer name is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                customerNameTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(nicTextBox.Text))
            {
                MessageBox.Show("NIC is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nicTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(contactTextBox.Text))
            {
                MessageBox.Show("Contact number is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                contactTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cityTextBox.Text))
            {
                MessageBox.Show("City is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cityTextBox.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            selectedCustomerId = -1;
            customerNameTextBox.Clear();
            nicTextBox.Clear();
            dobDateTimePicker.Value = DateTime.Now;
            contactTextBox.Clear();
            locationTextBox.Clear();
            laneTextBox.Clear();
            streetTextBox.Clear();
            cityTextBox.Clear();
            customersDataGridView.ClearSelection();
        }

        private void InitializeComponent()
        {
            this.topPanel = new Panel();
            this.formPanel = new Panel();
            this.buttonPanel = new Panel();
            this.titleLabel = new Label();
            this.customersDataGridView = new DataGridView();
            this.customerDetailsGroupBox = new GroupBox();
            this.customerNameLabel = new Label();
            this.nicLabel = new Label();
            this.dobLabel = new Label();
            this.contactLabel = new Label();
            this.locationLabel = new Label();
            this.laneLabel = new Label();
            this.streetLabel = new Label();
            this.cityLabel = new Label();
            this.customerNameTextBox = new TextBox();
            this.nicTextBox = new TextBox();
            this.dobDateTimePicker = new DateTimePicker();
            this.contactTextBox = new TextBox();
            this.locationTextBox = new TextBox();
            this.laneTextBox = new TextBox();
            this.streetTextBox = new TextBox();
            this.cityTextBox = new TextBox();
            this.addButton = new Button();
            this.updateButton = new Button();
            this.deleteButton = new Button();
            this.clearButton = new Button();
            this.refreshButton = new Button();
            this.closeButton = new Button();
            this.searchTextBox = new TextBox();
            this.searchLabel = new Label();
            
            this.topPanel.SuspendLayout();
            this.formPanel.SuspendLayout();
            this.buttonPanel.SuspendLayout();
            this.customerDetailsGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.customersDataGridView)).BeginInit();
            this.SuspendLayout();

            // Form
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 660);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomersForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Customer Management";

            // topPanel
            this.topPanel.BackColor = Color.FromArgb(41, 128, 185);
            this.topPanel.Controls.Add(this.titleLabel);
            this.topPanel.Dock = DockStyle.Top;
            this.topPanel.Size = new Size(1000, 60);

            // titleLabel
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.White;
            this.titleLabel.Location = new Point(20, 15);
            this.titleLabel.Text = "Customer Management";

            // formPanel
            this.formPanel.BackColor = Color.FromArgb(236, 240, 241);
            this.formPanel.Controls.Add(this.customersDataGridView);
            this.formPanel.Controls.Add(this.customerDetailsGroupBox);
            this.formPanel.Controls.Add(this.searchLabel);
            this.formPanel.Controls.Add(this.searchTextBox);
            this.formPanel.Dock = DockStyle.Fill;

            // searchLabel
            this.searchLabel.AutoSize = true;
            this.searchLabel.Font = new Font("Segoe UI", 10F);
            this.searchLabel.Location = new Point(20, 20);
            this.searchLabel.Text = "Search:";

            // searchTextBox
            this.searchTextBox.Font = new Font("Segoe UI", 10F);
            this.searchTextBox.Location = new Point(80, 17);
            this.searchTextBox.Size = new Size(200, 25);
            this.searchTextBox.TextChanged += new EventHandler(this.searchTextBox_TextChanged);

            // customersDataGridView
            this.customersDataGridView.AllowUserToAddRows = false;
            this.customersDataGridView.AllowUserToDeleteRows = false;
            this.customersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.customersDataGridView.BackgroundColor = Color.White;
            this.customersDataGridView.Location = new Point(20, 55);
            this.customersDataGridView.ReadOnly = true;
            this.customersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.customersDataGridView.Size = new Size(650, 470);
            this.customersDataGridView.SelectionChanged += new EventHandler(this.customersDataGridView_SelectionChanged);

            // customerDetailsGroupBox
            this.customerDetailsGroupBox.BackColor = Color.White;
            this.customerDetailsGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.customerDetailsGroupBox.Location = new Point(690, 55);
            this.customerDetailsGroupBox.Size = new Size(290, 400);
            this.customerDetailsGroupBox.Text = "Customer Details";

            // Form fields
            int labelLeft = 15;
            int textBoxLeft = 15;
            int fieldTop = 30;
            int fieldSpacing = 45;

            // customerNameLabel
            this.customerNameLabel.AutoSize = true;
            this.customerNameLabel.Font = new Font("Segoe UI", 9F);
            this.customerNameLabel.Location = new Point(labelLeft, fieldTop);
            this.customerNameLabel.Text = "Customer Name:";
            this.customerNameTextBox.Font = new Font("Segoe UI", 9F);
            this.customerNameTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.customerNameTextBox.Size = new Size(260, 23);

            // nicLabel
            fieldTop += fieldSpacing;
            this.nicLabel.AutoSize = true;
            this.nicLabel.Font = new Font("Segoe UI", 9F);
            this.nicLabel.Location = new Point(labelLeft, fieldTop);
            this.nicLabel.Text = "NIC:";
            this.nicTextBox.Font = new Font("Segoe UI", 9F);
            this.nicTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.nicTextBox.Size = new Size(260, 23);

            // dobLabel
            fieldTop += fieldSpacing;
            this.dobLabel.AutoSize = true;
            this.dobLabel.Font = new Font("Segoe UI", 9F);
            this.dobLabel.Location = new Point(labelLeft, fieldTop);
            this.dobLabel.Text = "Date of Birth:";
            this.dobDateTimePicker.Font = new Font("Segoe UI", 9F);
            this.dobDateTimePicker.Format = DateTimePickerFormat.Short;
            this.dobDateTimePicker.Location = new Point(textBoxLeft, fieldTop + 20);
            this.dobDateTimePicker.Size = new Size(260, 23);

            // contactLabel
            fieldTop += fieldSpacing;
            this.contactLabel.AutoSize = true;
            this.contactLabel.Font = new Font("Segoe UI", 9F);
            this.contactLabel.Location = new Point(labelLeft, fieldTop);
            this.contactLabel.Text = "Contact Number:";
            this.contactTextBox.Font = new Font("Segoe UI", 9F);
            this.contactTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.contactTextBox.Size = new Size(260, 23);

            // locationLabel
            fieldTop += fieldSpacing;
            this.locationLabel.AutoSize = true;
            this.locationLabel.Font = new Font("Segoe UI", 9F);
            this.locationLabel.Location = new Point(labelLeft, fieldTop);
            this.locationLabel.Text = "Location No:";
            this.locationTextBox.Font = new Font("Segoe UI", 9F);
            this.locationTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.locationTextBox.Size = new Size(260, 23);

            // laneLabel
            fieldTop += fieldSpacing;
            this.laneLabel.AutoSize = true;
            this.laneLabel.Font = new Font("Segoe UI", 9F);
            this.laneLabel.Location = new Point(labelLeft, fieldTop);
            this.laneLabel.Text = "Lane:";
            this.laneTextBox.Font = new Font("Segoe UI", 9F);
            this.laneTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.laneTextBox.Size = new Size(260, 23);

            // streetLabel
            fieldTop += fieldSpacing;
            this.streetLabel.AutoSize = true;
            this.streetLabel.Font = new Font("Segoe UI", 9F);
            this.streetLabel.Location = new Point(labelLeft, fieldTop);
            this.streetLabel.Text = "Street:";
            this.streetTextBox.Font = new Font("Segoe UI", 9F);
            this.streetTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.streetTextBox.Size = new Size(260, 23);

            // cityLabel
            fieldTop += fieldSpacing;
            this.cityLabel.AutoSize = true;
            this.cityLabel.Font = new Font("Segoe UI", 9F);
            this.cityLabel.Location = new Point(labelLeft, fieldTop);
            this.cityLabel.Text = "City:";
            this.cityTextBox.Font = new Font("Segoe UI", 9F);
            this.cityTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.cityTextBox.Size = new Size(260, 23);

            // Add all controls to groupbox
            this.customerDetailsGroupBox.Controls.AddRange(new Control[] {
                this.customerNameLabel, this.customerNameTextBox,
                this.nicLabel, this.nicTextBox,
                this.dobLabel, this.dobDateTimePicker,
                this.contactLabel, this.contactTextBox,
                this.locationLabel, this.locationTextBox,
                this.laneLabel, this.laneTextBox,
                this.streetLabel, this.streetTextBox,
                this.cityLabel, this.cityTextBox
            });

            // buttonPanel
            this.buttonPanel.BackColor = Color.FromArgb(236, 240, 241);
            this.buttonPanel.Dock = DockStyle.Bottom;
            this.buttonPanel.Size = new Size(1000, 60);

            // Buttons
            int buttonLeft = 20;
            int buttonTop = 15;
            int buttonWidth = 100;
            int buttonHeight = 30;
            int buttonSpacing = 120;

            this.addButton.BackColor = Color.FromArgb(39, 174, 96);
            this.addButton.FlatStyle = FlatStyle.Flat;
            this.addButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.addButton.ForeColor = Color.White;
            this.addButton.Location = new Point(buttonLeft, buttonTop);
            this.addButton.Size = new Size(buttonWidth, buttonHeight);
            this.addButton.Text = "Add";
            this.addButton.Click += new EventHandler(this.addButton_Click);

            buttonLeft += buttonSpacing;
            this.updateButton.BackColor = Color.FromArgb(52, 152, 219);
            this.updateButton.FlatStyle = FlatStyle.Flat;
            this.updateButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.updateButton.ForeColor = Color.White;
            this.updateButton.Location = new Point(buttonLeft, buttonTop);
            this.updateButton.Size = new Size(buttonWidth, buttonHeight);
            this.updateButton.Text = "Update";
            this.updateButton.Click += new EventHandler(this.updateButton_Click);

            buttonLeft += buttonSpacing;
            this.deleteButton.BackColor = Color.FromArgb(231, 76, 60);
            this.deleteButton.FlatStyle = FlatStyle.Flat;
            this.deleteButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.deleteButton.ForeColor = Color.White;
            this.deleteButton.Location = new Point(buttonLeft, buttonTop);
            this.deleteButton.Size = new Size(buttonWidth, buttonHeight);
            this.deleteButton.Text = "Delete";
            this.deleteButton.Click += new EventHandler(this.deleteButton_Click);

            buttonLeft += buttonSpacing;
            this.clearButton.BackColor = Color.FromArgb(149, 165, 166);
            this.clearButton.FlatStyle = FlatStyle.Flat;
            this.clearButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.clearButton.ForeColor = Color.White;
            this.clearButton.Location = new Point(buttonLeft, buttonTop);
            this.clearButton.Size = new Size(buttonWidth, buttonHeight);
            this.clearButton.Text = "Clear";
            this.clearButton.Click += new EventHandler(this.clearButton_Click);

            buttonLeft += buttonSpacing;
            this.refreshButton.BackColor = Color.FromArgb(155, 89, 182);
            this.refreshButton.FlatStyle = FlatStyle.Flat;
            this.refreshButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.refreshButton.ForeColor = Color.White;
            this.refreshButton.Location = new Point(buttonLeft, buttonTop);
            this.refreshButton.Size = new Size(buttonWidth, buttonHeight);
            this.refreshButton.Text = "Refresh";
            this.refreshButton.Click += new EventHandler(this.refreshButton_Click);

            buttonLeft += buttonSpacing;
            this.closeButton.BackColor = Color.FromArgb(127, 140, 141);
            this.closeButton.FlatStyle = FlatStyle.Flat;
            this.closeButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.closeButton.ForeColor = Color.White;
            this.closeButton.Location = new Point(buttonLeft, buttonTop);
            this.closeButton.Size = new Size(buttonWidth, buttonHeight);
            this.closeButton.Text = "Close";
            this.closeButton.Click += new EventHandler(this.closeButton_Click);

            this.buttonPanel.Controls.AddRange(new Control[] {
                this.addButton, this.updateButton, this.deleteButton,
                this.clearButton, this.refreshButton, this.closeButton
            });

            // Add panels to form
            this.Controls.Add(this.formPanel);
            this.Controls.Add(this.buttonPanel);
            this.Controls.Add(this.topPanel);

            this.topPanel.ResumeLayout(false);
            this.formPanel.ResumeLayout(false);
            this.buttonPanel.ResumeLayout(false);
            this.customerDetailsGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.customersDataGridView)).EndInit();
            this.ResumeLayout(false);
        }

        private void CustomersForm_Load(object sender, EventArgs e)
        {

        }
    }
}