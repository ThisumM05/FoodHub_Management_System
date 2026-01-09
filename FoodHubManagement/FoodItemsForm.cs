using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace FoodHubManagement
{
    public partial class FoodItemsForm : Form
    {
        private int selectedItemNumber = -1;

        public FoodItemsForm()
        {
            InitializeComponent();
            LoadFoodItems();
        }

        private void LoadFoodItems()
        {
            try
            {
                string query = @"SELECT ItemNumber, ItemName, ItemCategory, Price, IsActive, CreatedDate 
                               FROM FoodItems 
                               ORDER BY ItemName";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                foodItemsDataGridView.DataSource = dt;

                // Format columns
                if (foodItemsDataGridView.Columns["ItemNumber"] != null)
                    foodItemsDataGridView.Columns["ItemNumber"].HeaderText = "Item #";
                if (foodItemsDataGridView.Columns["ItemName"] != null)
                    foodItemsDataGridView.Columns["ItemName"].HeaderText = "Item Name";
                if (foodItemsDataGridView.Columns["ItemCategory"] != null)
                    foodItemsDataGridView.Columns["ItemCategory"].HeaderText = "Category";
                if (foodItemsDataGridView.Columns["IsActive"] != null)
                    foodItemsDataGridView.Columns["IsActive"].HeaderText = "Active";
                if (foodItemsDataGridView.Columns["CreatedDate"] != null)
                    foodItemsDataGridView.Columns["CreatedDate"].HeaderText = "Created Date";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading food items: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void foodItemsDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (foodItemsDataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow row = foodItemsDataGridView.SelectedRows[0];
                selectedItemNumber = Convert.ToInt32(row.Cells["ItemNumber"].Value);
                
                itemNameTextBox.Text = row.Cells["ItemName"].Value?.ToString();
                categoryComboBox.Text = row.Cells["ItemCategory"].Value?.ToString();
                
                if (row.Cells["Price"].Value != DBNull.Value)
                    priceNumericUpDown.Value = Convert.ToDecimal(row.Cells["Price"].Value);
                
                if (row.Cells["IsActive"].Value != DBNull.Value)
                    isActiveCheckBox.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);
            }
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                string query = @"INSERT INTO FoodItems (ItemName, ItemCategory, Price, IsActive) 
                               VALUES (@ItemName, @ItemCategory, @Price, @IsActive)";

                SqlParameter[] parameters = {
                    new SqlParameter("@ItemName", itemNameTextBox.Text.Trim()),
                    new SqlParameter("@ItemCategory", categoryComboBox.Text),
                    new SqlParameter("@Price", priceNumericUpDown.Value),
                    new SqlParameter("@IsActive", isActiveCheckBox.Checked)
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Food item added successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadFoodItems();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding food item: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (selectedItemNumber == -1)
            {
                MessageBox.Show("Please select a food item to update.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                string query = @"UPDATE FoodItems SET ItemName = @ItemName, ItemCategory = @ItemCategory, 
                               Price = @Price, IsActive = @IsActive 
                               WHERE ItemNumber = @ItemNumber";

                SqlParameter[] parameters = {
                    new SqlParameter("@ItemNumber", selectedItemNumber),
                    new SqlParameter("@ItemName", itemNameTextBox.Text.Trim()),
                    new SqlParameter("@ItemCategory", categoryComboBox.Text),
                    new SqlParameter("@Price", priceNumericUpDown.Value),
                    new SqlParameter("@IsActive", isActiveCheckBox.Checked)
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Food item updated successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadFoodItems();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating food item: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (selectedItemNumber == -1)
            {
                MessageBox.Show("Please select a food item to delete.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Check if food item is used in orders or has ingredients
                string checkOrdersQuery = "SELECT COUNT(*) FROM OrderItems WHERE ItemNumber = @ItemNumber";
                string checkIngredientsQuery = "SELECT COUNT(*) FROM FoodItemIngredients WHERE FoodItemID = @ItemNumber";
                
                SqlParameter[] checkParameters = {
                    new SqlParameter("@ItemNumber", selectedItemNumber)
                };

                int orderCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkOrdersQuery, checkParameters));
                int ingredientCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkIngredientsQuery, checkParameters));

                if (orderCount > 0 || ingredientCount > 0)
                {
                    string message = "This food item cannot be deleted because it has:\n";
                    if (orderCount > 0)
                        message += $"- {orderCount} order item(s)\n";
                    if (ingredientCount > 0)
                        message += $"- {ingredientCount} ingredient relationship(s)\n";
                    
                    message += "\nWould you like to:\n" +
                              "• Set this item as Inactive (recommended) - Click Yes\n" +
                              "• Force delete with all relationships - Click No\n" +
                              "• Cancel - Click Cancel";

                    DialogResult result = MessageBox.Show(message, "Food Item Has Dependencies", 
                        MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        // Set as inactive instead of deleting
                        string updateQuery = "UPDATE FoodItems SET IsActive = 0 WHERE ItemNumber = @ItemNumber";
                        int updateResult = DatabaseHelper.ExecuteNonQuery(updateQuery, checkParameters);
                        if (updateResult > 0)
                        {
                            MessageBox.Show("Food item has been set as inactive.", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadFoodItems();
                        }
                        return;
                    }
                    else if (result == DialogResult.No)
                    {
                        // Force delete with cascade
                        if (MessageBox.Show("WARNING: This will permanently delete the food item and all its relationships. Are you sure?", 
                            "Force Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes)
                            return;

                        // Use transaction for safe deletion
                        string[] queries = {
                            "DELETE FROM OrderItems WHERE ItemNumber = @ItemNumber",
                            "DELETE FROM FoodItemIngredients WHERE FoodItemID = @ItemNumber",
                            "DELETE FROM FoodItems WHERE ItemNumber = @ItemNumber"
                        };

                        SqlParameter[][] parameters = {
                            checkParameters, checkParameters, checkParameters
                        };

                        if (DatabaseHelper.ExecuteTransaction(queries, parameters))
                        {
                            MessageBox.Show("Food item and all relationships deleted successfully!", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                            LoadFoodItems();
                        }
                    }
                    // Cancel - do nothing
                }
                else
                {
                    // No dependencies, safe to delete
                    if (MessageBox.Show("Are you sure you want to delete this food item?", "Confirm Delete", 
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string query = "DELETE FROM FoodItems WHERE ItemNumber = @ItemNumber";
                        int deleteResult = DatabaseHelper.ExecuteNonQuery(query, checkParameters);
                        if (deleteResult > 0)
                        {
                            MessageBox.Show("Food item deleted successfully!", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                            LoadFoodItems();
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 547) // Foreign key constraint violation
                {
                    MessageBox.Show("Cannot delete this food item because it's being used in orders or has ingredient relationships. " +
                                  "Consider setting it as inactive instead.", 
                                  "Cannot Delete - Item In Use", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Database error deleting food item: " + sqlEx.Message, "Database Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting food item: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            LoadFoodItems();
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
                string query = @"SELECT ItemNumber, ItemName, ItemCategory, Price, IsActive, CreatedDate 
                               FROM FoodItems 
                               WHERE ItemName LIKE @SearchText OR ItemCategory LIKE @SearchText
                               ORDER BY ItemName";

                SqlParameter[] parameters = {
                    new SqlParameter("@SearchText", "%" + searchText + "%")
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                foodItemsDataGridView.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching food items: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(itemNameTextBox.Text))
            {
                MessageBox.Show("Item name is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                itemNameTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(categoryComboBox.Text))
            {
                MessageBox.Show("Category is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                categoryComboBox.Focus();
                return false;
            }

            if (priceNumericUpDown.Value <= 0)
            {
                MessageBox.Show("Price must be greater than zero.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                priceNumericUpDown.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            selectedItemNumber = -1;
            itemNameTextBox.Clear();
            categoryComboBox.SelectedIndex = -1;
            priceNumericUpDown.Value = 0;
            isActiveCheckBox.Checked = true;
            foodItemsDataGridView.ClearSelection();
        }
    }
}