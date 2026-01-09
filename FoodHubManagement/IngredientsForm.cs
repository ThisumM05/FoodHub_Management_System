using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FoodHubManagement
{
    public partial class IngredientsForm : Form
    {
        private int selectedIngredientId = -1;

        public IngredientsForm()
        {
            InitializeComponent();
            LoadIngredients();
        }

        private void LoadIngredients()
        {
            try
            {
                string query = @"SELECT IngredientID, IngredientName, Description, CreatedDate 
                               FROM Ingredients 
                               ORDER BY IngredientName";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                ingredientsDataGridView.DataSource = dt;

                // Format columns
                if (ingredientsDataGridView.Columns["IngredientID"] != null)
                    ingredientsDataGridView.Columns["IngredientID"].HeaderText = "ID";
                if (ingredientsDataGridView.Columns["IngredientName"] != null)
                    ingredientsDataGridView.Columns["IngredientName"].HeaderText = "Ingredient Name";
                if (ingredientsDataGridView.Columns["Description"] != null)
                    ingredientsDataGridView.Columns["Description"].HeaderText = "Description";
                if (ingredientsDataGridView.Columns["CreatedDate"] != null)
                    ingredientsDataGridView.Columns["CreatedDate"].HeaderText = "Created Date";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading ingredients: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ingredientsDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (ingredientsDataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow row = ingredientsDataGridView.SelectedRows[0];
                selectedIngredientId = Convert.ToInt32(row.Cells["IngredientID"].Value);
                
                ingredientNameTextBox.Text = row.Cells["IngredientName"].Value?.ToString();
                descriptionTextBox.Text = row.Cells["Description"].Value?.ToString();
                
                LoadIngredientUsage();
            }
        }

        private void LoadIngredientUsage()
        {
            if (selectedIngredientId == -1) return;

            try
            {
                string query = @"SELECT f.ItemName, fi.Quantity
                               FROM FoodItemIngredients fi
                               INNER JOIN FoodItems f ON fi.FoodItemID = f.ItemNumber
                               WHERE fi.IngredientID = @IngredientID
                               ORDER BY f.ItemName";

                SqlParameter[] parameters = {
                    new SqlParameter("@IngredientID", selectedIngredientId)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                usageDataGridView.DataSource = dt;

                // Format columns
                if (usageDataGridView.Columns["ItemName"] != null)
                    usageDataGridView.Columns["ItemName"].HeaderText = "Food Item";
                if (usageDataGridView.Columns["Quantity"] != null)
                    usageDataGridView.Columns["Quantity"].HeaderText = "Quantity Used";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading ingredient usage: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                string query = @"INSERT INTO Ingredients (IngredientName, Description) 
                               VALUES (@IngredientName, @Description)";

                SqlParameter[] parameters = {
                    new SqlParameter("@IngredientName", ingredientNameTextBox.Text.Trim()),
                    new SqlParameter("@Description", string.IsNullOrWhiteSpace(descriptionTextBox.Text) ? 
                        (object)DBNull.Value : descriptionTextBox.Text.Trim())
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Ingredient added successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadIngredients();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding ingredient: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (selectedIngredientId == -1)
            {
                MessageBox.Show("Please select an ingredient to update.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                string query = @"UPDATE Ingredients SET IngredientName = @IngredientName, 
                               Description = @Description 
                               WHERE IngredientID = @IngredientID";

                SqlParameter[] parameters = {
                    new SqlParameter("@IngredientID", selectedIngredientId),
                    new SqlParameter("@IngredientName", ingredientNameTextBox.Text.Trim()),
                    new SqlParameter("@Description", string.IsNullOrWhiteSpace(descriptionTextBox.Text) ? 
                        (object)DBNull.Value : descriptionTextBox.Text.Trim())
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Ingredient updated successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadIngredients();
                    LoadIngredientUsage();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating ingredient: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (selectedIngredientId == -1)
            {
                MessageBox.Show("Please select an ingredient to delete.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Check if ingredient is used in food items
                string checkQuery = "SELECT COUNT(*) FROM FoodItemIngredients WHERE IngredientID = @IngredientID";
                SqlParameter[] checkParameters = {
                    new SqlParameter("@IngredientID", selectedIngredientId)
                };

                int usageCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParameters));

                if (usageCount > 0)
                {
                    string message = $"This ingredient is used in {usageCount} food item(s). " +
                                   "Deleting this ingredient will remove it from all food items.\n\n" +
                                   "Would you like to:\n" +
                                   "• Cancel deletion (recommended) - Click No\n" +
                                   "• Proceed with deletion - Click Yes";

                    DialogResult result = MessageBox.Show(message, "Ingredient In Use", 
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result != DialogResult.Yes)
                        return;

                    // Force delete with cascade
                    if (MessageBox.Show("This will permanently remove the ingredient from all food items. Are you sure?", 
                        "Final Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes)
                        return;

                    // Use transaction for safe deletion
                    string[] queries = {
                        "DELETE FROM FoodItemIngredients WHERE IngredientID = @IngredientID",
                        "DELETE FROM Ingredients WHERE IngredientID = @IngredientID"
                    };

                    SqlParameter[][] parameters = {
                        checkParameters, checkParameters
                    };

                    if (DatabaseHelper.ExecuteTransaction(queries, parameters))
                    {
                        MessageBox.Show("Ingredient deleted successfully!", "Success", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        LoadIngredients();
                    }
                }
                else
                {
                    // No dependencies, safe to delete
                    if (MessageBox.Show("Are you sure you want to delete this ingredient?", "Confirm Delete", 
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string query = "DELETE FROM Ingredients WHERE IngredientID = @IngredientID";
                        int deleteResult = DatabaseHelper.ExecuteNonQuery(query, checkParameters);
                        if (deleteResult > 0)
                        {
                            MessageBox.Show("Ingredient deleted successfully!", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                            LoadIngredients();
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 547) // Foreign key constraint violation
                {
                    MessageBox.Show("Cannot delete this ingredient because it's being used in food items. " +
                                  "Please remove it from all food items first.", 
                                  "Cannot Delete - Ingredient In Use", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Database error deleting ingredient: " + sqlEx.Message, "Database Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting ingredient: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            LoadIngredients();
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
                string query = @"SELECT IngredientID, IngredientName, Description, CreatedDate 
                               FROM Ingredients 
                               WHERE IngredientName LIKE @SearchText OR Description LIKE @SearchText
                               ORDER BY IngredientName";

                SqlParameter[] parameters = {
                    new SqlParameter("@SearchText", "%" + searchText + "%")
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                ingredientsDataGridView.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching ingredients: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(ingredientNameTextBox.Text))
            {
                MessageBox.Show("Ingredient name is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ingredientNameTextBox.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            selectedIngredientId = -1;
            ingredientNameTextBox.Clear();
            descriptionTextBox.Clear();
            ingredientsDataGridView.ClearSelection();
            usageDataGridView.DataSource = null;
        }

        // Designer components
        private System.ComponentModel.IContainer components = null;
        private Panel topPanel;
        private Panel formPanel;
        private Panel buttonPanel;
        private Label titleLabel;
        private DataGridView ingredientsDataGridView;
        private DataGridView usageDataGridView;
        private GroupBox ingredientDetailsGroupBox;
        private GroupBox usageGroupBox;
        private Label ingredientNameLabel;
        private Label descriptionLabel;
        private TextBox ingredientNameTextBox;
        private TextBox descriptionTextBox;
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;
        private Button clearButton;
        private Button refreshButton;
        private Button closeButton;
        private TextBox searchTextBox;
        private Label searchLabel;

        private void InitializeComponent()
        {
            this.topPanel = new Panel();
            this.formPanel = new Panel();
            this.buttonPanel = new Panel();
            this.titleLabel = new Label();
            this.ingredientsDataGridView = new DataGridView();
            this.usageDataGridView = new DataGridView();
            this.ingredientDetailsGroupBox = new GroupBox();
            this.usageGroupBox = new GroupBox();
            this.ingredientNameLabel = new Label();
            this.descriptionLabel = new Label();
            this.ingredientNameTextBox = new TextBox();
            this.descriptionTextBox = new TextBox();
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
            this.ingredientDetailsGroupBox.SuspendLayout();
            this.usageGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ingredientsDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usageDataGridView)).BeginInit();
            this.SuspendLayout();

            // Form
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1200, 700);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "IngredientsForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Ingredients Management";

            // topPanel
            this.topPanel.BackColor = Color.FromArgb(41, 128, 185);
            this.topPanel.Controls.Add(this.titleLabel);
            this.topPanel.Dock = DockStyle.Top;
            this.topPanel.Size = new Size(1200, 60);

            // titleLabel
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.White;
            this.titleLabel.Location = new Point(20, 15);
            this.titleLabel.Text = "Ingredients Management";

            // formPanel
            this.formPanel.BackColor = Color.FromArgb(236, 240, 241);
            this.formPanel.Controls.Add(this.ingredientsDataGridView);
            this.formPanel.Controls.Add(this.usageDataGridView);
            this.formPanel.Controls.Add(this.ingredientDetailsGroupBox);
            this.formPanel.Controls.Add(this.usageGroupBox);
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

            // ingredientsDataGridView
            this.ingredientsDataGridView.AllowUserToAddRows = false;
            this.ingredientsDataGridView.AllowUserToDeleteRows = false;
            this.ingredientsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.ingredientsDataGridView.BackgroundColor = Color.White;
            this.ingredientsDataGridView.Location = new Point(20, 55);
            this.ingredientsDataGridView.ReadOnly = true;
            this.ingredientsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.ingredientsDataGridView.Size = new Size(450, 300);
            this.ingredientsDataGridView.SelectionChanged += new EventHandler(this.ingredientsDataGridView_SelectionChanged);

            // usageDataGridView
            this.usageDataGridView.AllowUserToAddRows = false;
            this.usageDataGridView.AllowUserToDeleteRows = false;
            this.usageDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.usageDataGridView.BackgroundColor = Color.White;
            this.usageDataGridView.Location = new Point(20, 385);
            this.usageDataGridView.ReadOnly = true;
            this.usageDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.usageDataGridView.Size = new Size(450, 200);

            // ingredientDetailsGroupBox
            this.ingredientDetailsGroupBox.BackColor = Color.White;
            this.ingredientDetailsGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.ingredientDetailsGroupBox.Location = new Point(490, 55);
            this.ingredientDetailsGroupBox.Size = new Size(320, 200);
            this.ingredientDetailsGroupBox.Text = "Ingredient Details";

            // usageGroupBox
            this.usageGroupBox.BackColor = Color.White;
            this.usageGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.usageGroupBox.Location = new Point(490, 275);
            this.usageGroupBox.Size = new Size(320, 100);
            this.usageGroupBox.Text = "Usage Information";

            // Form fields
            int labelLeft = 15;
            int textBoxLeft = 15;
            int fieldTop = 30;
            int fieldSpacing = 60;

            // ingredientNameLabel
            this.ingredientNameLabel.AutoSize = true;
            this.ingredientNameLabel.Font = new Font("Segoe UI", 9F);
            this.ingredientNameLabel.Location = new Point(labelLeft, fieldTop);
            this.ingredientNameLabel.Text = "Ingredient Name:";
            this.ingredientNameTextBox.Font = new Font("Segoe UI", 9F);
            this.ingredientNameTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.ingredientNameTextBox.Size = new Size(290, 23);

            // descriptionLabel
            fieldTop += fieldSpacing;
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Font = new Font("Segoe UI", 9F);
            this.descriptionLabel.Location = new Point(labelLeft, fieldTop);
            this.descriptionLabel.Text = "Description:";
            this.descriptionTextBox.Font = new Font("Segoe UI", 9F);
            this.descriptionTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.descriptionTextBox.Size = new Size(290, 80);
            this.descriptionTextBox.Multiline = true;
            this.descriptionTextBox.ScrollBars = ScrollBars.Vertical;

            // Add controls to groupboxes
            this.ingredientDetailsGroupBox.Controls.AddRange(new Control[] {
                this.ingredientNameLabel, this.ingredientNameTextBox,
                this.descriptionLabel, this.descriptionTextBox
            });

            Label usageInfoLabel = new Label();
            usageInfoLabel.Text = "This ingredient is used in the food items shown below.";
            usageInfoLabel.Font = new Font("Segoe UI", 9F);
            usageInfoLabel.Location = new Point(15, 30);
            usageInfoLabel.Size = new Size(290, 40);
            this.usageGroupBox.Controls.Add(usageInfoLabel);

            // buttonPanel
            this.buttonPanel.BackColor = Color.FromArgb(236, 240, 241);
            this.buttonPanel.Dock = DockStyle.Bottom;
            this.buttonPanel.Size = new Size(1200, 60);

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
            this.ingredientDetailsGroupBox.ResumeLayout(false);
            this.usageGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ingredientsDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usageDataGridView)).EndInit();
            this.ResumeLayout(false);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}