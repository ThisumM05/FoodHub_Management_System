using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FoodHubManagement
{
    public partial class OrdersForm : Form
    {
        private int selectedOrderNo = -1;

        public OrdersForm()
        {
            InitializeComponent();
            LoadOrders();
            LoadCustomers();
            LoadRiders();
            LoadFoodItems();
        }

        private void LoadOrders()
        {
            try
            {
                string query = @"SELECT o.OrderNo, c.CustomerName, o.OrderDate, o.OrderTime, 
                               o.OrderStatus, o.PaymentMethod, o.OrderAmount, 
                               ISNULL(r.FirstName + ' ' + r.LastName, 'Not Assigned') as RiderName
                               FROM Orders o 
                               INNER JOIN Customers c ON o.CustomerID = c.CustomerID
                               LEFT JOIN Riders r ON o.RiderEmployeeNumber = r.EmployeeNumber
                               ORDER BY o.OrderNo DESC";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                ordersDataGridView.DataSource = dt;

                // Format columns
                if (ordersDataGridView.Columns["OrderNo"] != null)
                    ordersDataGridView.Columns["OrderNo"].HeaderText = "Order #";
                if (ordersDataGridView.Columns["CustomerName"] != null)
                    ordersDataGridView.Columns["CustomerName"].HeaderText = "Customer";
                if (ordersDataGridView.Columns["OrderDate"] != null)
                    ordersDataGridView.Columns["OrderDate"].HeaderText = "Date";
                if (ordersDataGridView.Columns["OrderTime"] != null)
                    ordersDataGridView.Columns["OrderTime"].HeaderText = "Time";
                if (ordersDataGridView.Columns["OrderStatus"] != null)
                    ordersDataGridView.Columns["OrderStatus"].HeaderText = "Status";
                if (ordersDataGridView.Columns["PaymentMethod"] != null)
                    ordersDataGridView.Columns["PaymentMethod"].HeaderText = "Payment";
                if (ordersDataGridView.Columns["OrderAmount"] != null)
                    ordersDataGridView.Columns["OrderAmount"].HeaderText = "Amount";
                if (ordersDataGridView.Columns["RiderName"] != null)
                    ordersDataGridView.Columns["RiderName"].HeaderText = "Rider";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCustomers()
        {
            try
            {
                string query = "SELECT CustomerID, CustomerName FROM Customers ORDER BY CustomerName";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                customerComboBox.DataSource = dt;
                customerComboBox.DisplayMember = "CustomerName";
                customerComboBox.ValueMember = "CustomerID";
                customerComboBox.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRiders()
        {
            try
            {
                string query = "SELECT EmployeeNumber, FirstName + ' ' + LastName as RiderName FROM Riders WHERE IsActive = 1 ORDER BY FirstName";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                riderComboBox.DataSource = dt;
                riderComboBox.DisplayMember = "RiderName";
                riderComboBox.ValueMember = "EmployeeNumber";
                riderComboBox.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading riders: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFoodItems()
        {
            try
            {
                string query = "SELECT ItemNumber, ItemName, Price FROM FoodItems WHERE IsActive = 1 ORDER BY ItemName";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                foodItemsListBox.DataSource = dt;
                foodItemsListBox.DisplayMember = "ItemName";
                foodItemsListBox.ValueMember = "ItemNumber";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading food items: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOrderItems()
        {
            if (selectedOrderNo == -1) return;

            try
            {
                string query = @"SELECT oi.ItemNumber, f.ItemName, oi.Quantity, oi.UnitPrice, oi.TotalPrice
                               FROM OrderItems oi
                               INNER JOIN FoodItems f ON oi.ItemNumber = f.ItemNumber
                               WHERE oi.OrderNo = @OrderNo";

                SqlParameter[] parameters = {
                    new SqlParameter("@OrderNo", selectedOrderNo)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                orderItemsDataGridView.DataSource = dt;

                // Format columns
                if (orderItemsDataGridView.Columns["ItemNumber"] != null)
                    orderItemsDataGridView.Columns["ItemNumber"].HeaderText = "Item #";
                if (orderItemsDataGridView.Columns["ItemName"] != null)
                    orderItemsDataGridView.Columns["ItemName"].HeaderText = "Item Name";
                if (orderItemsDataGridView.Columns["Quantity"] != null)
                    orderItemsDataGridView.Columns["Quantity"].HeaderText = "Qty";
                if (orderItemsDataGridView.Columns["UnitPrice"] != null)
                    orderItemsDataGridView.Columns["UnitPrice"].HeaderText = "Unit Price";
                if (orderItemsDataGridView.Columns["TotalPrice"] != null)
                    orderItemsDataGridView.Columns["TotalPrice"].HeaderText = "Total";

                // Calculate and display total amount
                decimal totalAmount = 0;
                foreach (DataRow row in dt.Rows)
                {
                    totalAmount += Convert.ToDecimal(row["TotalPrice"]);
                }
                amountNumericUpDown.Value = totalAmount;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading order items: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ordersDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (ordersDataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow row = ordersDataGridView.SelectedRows[0];
                selectedOrderNo = Convert.ToInt32(row.Cells["OrderNo"].Value);
                LoadOrderDetails();
                LoadOrderItems();
            }
        }

        private void LoadOrderDetails()
        {
            try
            {
                string query = @"SELECT o.*, c.CustomerName, r.FirstName + ' ' + r.LastName as RiderName
                               FROM Orders o 
                               INNER JOIN Customers c ON o.CustomerID = c.CustomerID
                               LEFT JOIN Riders r ON o.RiderEmployeeNumber = r.EmployeeNumber
                               WHERE o.OrderNo = @OrderNo";

                SqlParameter[] parameters = {
                    new SqlParameter("@OrderNo", selectedOrderNo)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    
                    // Find and select customer in combobox
                    for (int i = 0; i < customerComboBox.Items.Count; i++)
                    {
                        DataRowView drv = customerComboBox.Items[i] as DataRowView;
                        if (Convert.ToInt32(drv["CustomerID"]) == Convert.ToInt32(row["CustomerID"]))
                        {
                            customerComboBox.SelectedIndex = i;
                            break;
                        }
                    }
                    
                    orderDatePicker.Value = Convert.ToDateTime(row["OrderDate"]);
                    orderTimePicker.Value = DateTime.Parse(row["OrderTime"].ToString());
                    statusComboBox.Text = row["OrderStatus"].ToString();
                    paymentComboBox.Text = row["PaymentMethod"].ToString();
                    
                    if (row["RiderEmployeeNumber"] != DBNull.Value)
                    {
                        for (int i = 0; i < riderComboBox.Items.Count; i++)
                        {
                            DataRowView drv = riderComboBox.Items[i] as DataRowView;
                            if (Convert.ToInt32(drv["EmployeeNumber"]) == Convert.ToInt32(row["RiderEmployeeNumber"]))
                            {
                                riderComboBox.SelectedIndex = i;
                                break;
                            }
                        }
                    }
                    else
                        riderComboBox.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading order details: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void addItemButton_Click(object sender, EventArgs e)
        {
            if (selectedOrderNo == -1)
            {
                MessageBox.Show("Please select an order first.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (foodItemsListBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a food item.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (quantityNumericUpDown.Value <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int itemNumber = Convert.ToInt32(foodItemsListBox.SelectedValue);
                int quantity = Convert.ToInt32(quantityNumericUpDown.Value);

                // Get item price
                string priceQuery = "SELECT Price FROM FoodItems WHERE ItemNumber = @ItemNumber";
                SqlParameter[] priceParams = {
                    new SqlParameter("@ItemNumber", itemNumber)
                };
                object priceResult = DatabaseHelper.ExecuteScalar(priceQuery, priceParams);
                decimal unitPrice = Convert.ToDecimal(priceResult);

                // Check if item already exists in order
                string checkQuery = "SELECT COUNT(*) FROM OrderItems WHERE OrderNo = @OrderNo AND ItemNumber = @ItemNumber";
                SqlParameter[] checkParams = {
                    new SqlParameter("@OrderNo", selectedOrderNo),
                    new SqlParameter("@ItemNumber", itemNumber)
                };
                int existingCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams));

                if (existingCount > 0)
                {
                    // Update existing item quantity
                    string updateQuery = @"UPDATE OrderItems SET Quantity = Quantity + @Quantity, UnitPrice = @UnitPrice 
                                         WHERE OrderNo = @OrderNo AND ItemNumber = @ItemNumber";
                    SqlParameter[] updateParams = {
                        new SqlParameter("@OrderNo", selectedOrderNo),
                        new SqlParameter("@ItemNumber", itemNumber),
                        new SqlParameter("@Quantity", quantity),
                        new SqlParameter("@UnitPrice", unitPrice)
                    };
                    DatabaseHelper.ExecuteNonQuery(updateQuery, updateParams);
                }
                else
                {
                    // Insert new item
                    string insertQuery = @"INSERT INTO OrderItems (OrderNo, ItemNumber, Quantity, UnitPrice) 
                                         VALUES (@OrderNo, @ItemNumber, @Quantity, @UnitPrice)";
                    SqlParameter[] insertParams = {
                        new SqlParameter("@OrderNo", selectedOrderNo),
                        new SqlParameter("@ItemNumber", itemNumber),
                        new SqlParameter("@Quantity", quantity),
                        new SqlParameter("@UnitPrice", unitPrice)
                    };
                    DatabaseHelper.ExecuteNonQuery(insertQuery, insertParams);
                }

                // Update order total
                UpdateOrderTotal();
                LoadOrderItems();
                LoadOrders();
                quantityNumericUpDown.Value = 1;

                MessageBox.Show("Item added to order successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding item to order: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void removeItemButton_Click(object sender, EventArgs e)
        {
            if (orderItemsDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to remove.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to remove this item from the order?", 
                "Confirm Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    DataGridViewRow row = orderItemsDataGridView.SelectedRows[0];
                    int itemNumber = Convert.ToInt32(row.Cells["ItemNumber"].Value);

                    string query = "DELETE FROM OrderItems WHERE OrderNo = @OrderNo AND ItemNumber = @ItemNumber";
                    SqlParameter[] parameters = {
                        new SqlParameter("@OrderNo", selectedOrderNo),
                        new SqlParameter("@ItemNumber", itemNumber)
                    };

                    int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                    if (result > 0)
                    {
                        UpdateOrderTotal();
                        LoadOrderItems();
                        LoadOrders();
                        MessageBox.Show("Item removed successfully!", "Success", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error removing item: " + ex.Message, "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void UpdateOrderTotal()
        {
            try
            {
                string query = @"UPDATE Orders SET OrderAmount = (
                               SELECT ISNULL(SUM(Quantity * UnitPrice), 0) 
                               FROM OrderItems WHERE OrderNo = @OrderNo)
                               WHERE OrderNo = @OrderNo";
                SqlParameter[] parameters = {
                    new SqlParameter("@OrderNo", selectedOrderNo)
                };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating order total: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                // Set a default order amount of 1.00 to satisfy the CHECK constraint
                // The amount will be updated when items are added to the order
                string query = @"INSERT INTO Orders (CustomerID, OrderDate, OrderTime, OrderStatus, 
                               PaymentMethod, OrderAmount, RiderEmployeeNumber) 
                               VALUES (@CustomerID, @OrderDate, @OrderTime, @OrderStatus, 
                               @PaymentMethod, @OrderAmount, @RiderEmployeeNumber)";

                SqlParameter[] parameters = {
                    new SqlParameter("@CustomerID", customerComboBox.SelectedValue),
                    new SqlParameter("@OrderDate", orderDatePicker.Value.Date),
                    new SqlParameter("@OrderTime", orderTimePicker.Value.TimeOfDay),
                    new SqlParameter("@OrderStatus", statusComboBox.Text),
                    new SqlParameter("@PaymentMethod", paymentComboBox.Text),
                    new SqlParameter("@OrderAmount", 1.00m), // Default amount to satisfy CHECK constraint
                    new SqlParameter("@RiderEmployeeNumber", riderComboBox.SelectedValue ?? (object)DBNull.Value)
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Order added successfully! Now you can add items to this order.", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                    
                    // Select the newly created order
                    if (ordersDataGridView.Rows.Count > 0)
                    {
                        ordersDataGridView.Rows[0].Selected = true;
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 547) // Foreign key constraint violation
                {
                    MessageBox.Show("Cannot add order: Invalid customer or rider selection. Please verify your selections.", 
                        "Foreign Key Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (sqlEx.Number == 2627) // Unique constraint violation
                {
                    MessageBox.Show("Cannot add order: Duplicate order information.", 
                        "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (sqlEx.Number == 515) // Cannot insert NULL
                {
                    MessageBox.Show("Cannot add order: Required information is missing.", 
                        "Missing Data Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (sqlEx.Message.Contains("CHECK constraint"))
                {
                    MessageBox.Show("Cannot add order: Order amount must be greater than 0. Please add items to the order.", 
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Database error adding order: " + sqlEx.Message, "Database Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding order: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (selectedOrderNo == -1)
            {
                MessageBox.Show("Please select an order to update.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                string query = @"UPDATE Orders SET CustomerID = @CustomerID, OrderDate = @OrderDate, 
                               OrderTime = @OrderTime, OrderStatus = @OrderStatus, PaymentMethod = @PaymentMethod, 
                               RiderEmployeeNumber = @RiderEmployeeNumber 
                               WHERE OrderNo = @OrderNo";

                SqlParameter[] parameters = {
                    new SqlParameter("@OrderNo", selectedOrderNo),
                    new SqlParameter("@CustomerID", customerComboBox.SelectedValue),
                    new SqlParameter("@OrderDate", orderDatePicker.Value.Date),
                    new SqlParameter("@OrderTime", orderTimePicker.Value.TimeOfDay),
                    new SqlParameter("@OrderStatus", statusComboBox.Text),
                    new SqlParameter("@PaymentMethod", paymentComboBox.Text),
                    new SqlParameter("@RiderEmployeeNumber", riderComboBox.SelectedValue ?? (object)DBNull.Value)
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Order updated successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating order: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (selectedOrderNo == -1)
            {
                MessageBox.Show("Please select an order to delete.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this order and all its items?", "Confirm Delete", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // Delete order items first (handled by CASCADE)
                    string query = "DELETE FROM Orders WHERE OrderNo = @OrderNo";
                    SqlParameter[] parameters = {
                        new SqlParameter("@OrderNo", selectedOrderNo)
                    };

                    int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                    if (result > 0)
                    {
                        MessageBox.Show("Order deleted successfully!", "Success", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        LoadOrders();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting order: " + ex.Message, "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool ValidateInput()
        {
            if (customerComboBox.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                customerComboBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(statusComboBox.Text))
            {
                MessageBox.Show("Order status is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                statusComboBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(paymentComboBox.Text))
            {
                MessageBox.Show("Payment method is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                paymentComboBox.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            selectedOrderNo = -1;
            customerComboBox.SelectedIndex = -1;
            orderDatePicker.Value = DateTime.Now;
            orderTimePicker.Value = DateTime.Now;
            statusComboBox.SelectedIndex = -1;
            paymentComboBox.SelectedIndex = -1;
            amountNumericUpDown.Value = 0;
            riderComboBox.SelectedIndex = -1;
            quantityNumericUpDown.Value = 1;
            ordersDataGridView.ClearSelection();
            orderItemsDataGridView.DataSource = null;
        }
    }
}