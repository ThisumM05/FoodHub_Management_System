using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FoodHubManagement
{
    public partial class RidersForm : Form
    {
        private int selectedEmployeeNumber = -1;

        public RidersForm()
        {
            InitializeComponent();
            LoadRiders();
        }

        private void LoadRiders()
        {
            try
            {
                string query = @"SELECT EmployeeNumber, FirstName, MiddleName, LastName, NIC, 
                               DateOfBirth, ContactNumber, LicenseNumber, LocationNo, Lane, Street, City, 
                               Age, IsActive, CreatedDate 
                               FROM Riders 
                               ORDER BY FirstName, LastName";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                ridersDataGridView.DataSource = dt;

                // Format columns
                if (ridersDataGridView.Columns["EmployeeNumber"] != null)
                    ridersDataGridView.Columns["EmployeeNumber"].HeaderText = "Emp #";
                if (ridersDataGridView.Columns["FirstName"] != null)
                    ridersDataGridView.Columns["FirstName"].HeaderText = "First Name";
                if (ridersDataGridView.Columns["MiddleName"] != null)
                    ridersDataGridView.Columns["MiddleName"].HeaderText = "Middle Name";
                if (ridersDataGridView.Columns["LastName"] != null)
                    ridersDataGridView.Columns["LastName"].HeaderText = "Last Name";
                if (ridersDataGridView.Columns["DateOfBirth"] != null)
                    ridersDataGridView.Columns["DateOfBirth"].HeaderText = "DOB";
                if (ridersDataGridView.Columns["ContactNumber"] != null)
                    ridersDataGridView.Columns["ContactNumber"].HeaderText = "Contact";
                if (ridersDataGridView.Columns["LicenseNumber"] != null)
                    ridersDataGridView.Columns["LicenseNumber"].HeaderText = "License";
                if (ridersDataGridView.Columns["IsActive"] != null)
                    ridersDataGridView.Columns["IsActive"].HeaderText = "Active";
                if (ridersDataGridView.Columns["CreatedDate"] != null)
                    ridersDataGridView.Columns["CreatedDate"].HeaderText = "Created Date";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading riders: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ridersDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (ridersDataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow row = ridersDataGridView.SelectedRows[0];
                selectedEmployeeNumber = Convert.ToInt32(row.Cells["EmployeeNumber"].Value);
                
                firstNameTextBox.Text = row.Cells["FirstName"].Value?.ToString();
                middleNameTextBox.Text = row.Cells["MiddleName"].Value?.ToString();
                lastNameTextBox.Text = row.Cells["LastName"].Value?.ToString();
                nicTextBox.Text = row.Cells["NIC"].Value?.ToString();
                
                if (row.Cells["DateOfBirth"].Value != DBNull.Value)
                    dobDateTimePicker.Value = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
                
                contactTextBox.Text = row.Cells["ContactNumber"].Value?.ToString();
                licenseTextBox.Text = row.Cells["LicenseNumber"].Value?.ToString();
                locationTextBox.Text = row.Cells["LocationNo"].Value?.ToString();
                laneTextBox.Text = row.Cells["Lane"].Value?.ToString();
                streetTextBox.Text = row.Cells["Street"].Value?.ToString();
                cityTextBox.Text = row.Cells["City"].Value?.ToString();
                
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
                string query = @"INSERT INTO Riders (FirstName, MiddleName, LastName, NIC, DateOfBirth, 
                               ContactNumber, LicenseNumber, LocationNo, Lane, Street, City, IsActive) 
                               VALUES (@FirstName, @MiddleName, @LastName, @NIC, @DateOfBirth, 
                               @ContactNumber, @LicenseNumber, @LocationNo, @Lane, @Street, @City, @IsActive)";

                SqlParameter[] parameters = {
                    new SqlParameter("@FirstName", firstNameTextBox.Text.Trim()),
                    new SqlParameter("@MiddleName", middleNameTextBox.Text.Trim()),
                    new SqlParameter("@LastName", lastNameTextBox.Text.Trim()),
                    new SqlParameter("@NIC", nicTextBox.Text.Trim()),
                    new SqlParameter("@DateOfBirth", dobDateTimePicker.Value.Date),
                    new SqlParameter("@ContactNumber", contactTextBox.Text.Trim()),
                    new SqlParameter("@LicenseNumber", licenseTextBox.Text.Trim()),
                    new SqlParameter("@LocationNo", locationTextBox.Text.Trim()),
                    new SqlParameter("@Lane", laneTextBox.Text.Trim()),
                    new SqlParameter("@Street", streetTextBox.Text.Trim()),
                    new SqlParameter("@City", cityTextBox.Text.Trim()),
                    new SqlParameter("@IsActive", isActiveCheckBox.Checked)
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Rider added successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadRiders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding rider: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeNumber == -1)
            {
                MessageBox.Show("Please select a rider to update.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                string query = @"UPDATE Riders SET FirstName = @FirstName, MiddleName = @MiddleName, 
                               LastName = @LastName, NIC = @NIC, DateOfBirth = @DateOfBirth, 
                               ContactNumber = @ContactNumber, LicenseNumber = @LicenseNumber, 
                               LocationNo = @LocationNo, Lane = @Lane, Street = @Street, City = @City, 
                               IsActive = @IsActive 
                               WHERE EmployeeNumber = @EmployeeNumber";

                SqlParameter[] parameters = {
                    new SqlParameter("@EmployeeNumber", selectedEmployeeNumber),
                    new SqlParameter("@FirstName", firstNameTextBox.Text.Trim()),
                    new SqlParameter("@MiddleName", middleNameTextBox.Text.Trim()),
                    new SqlParameter("@LastName", lastNameTextBox.Text.Trim()),
                    new SqlParameter("@NIC", nicTextBox.Text.Trim()),
                    new SqlParameter("@DateOfBirth", dobDateTimePicker.Value.Date),
                    new SqlParameter("@ContactNumber", contactTextBox.Text.Trim()),
                    new SqlParameter("@LicenseNumber", licenseTextBox.Text.Trim()),
                    new SqlParameter("@LocationNo", locationTextBox.Text.Trim()),
                    new SqlParameter("@Lane", laneTextBox.Text.Trim()),
                    new SqlParameter("@Street", streetTextBox.Text.Trim()),
                    new SqlParameter("@City", cityTextBox.Text.Trim()),
                    new SqlParameter("@IsActive", isActiveCheckBox.Checked)
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Rider updated successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRiders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating rider: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeNumber == -1)
            {
                MessageBox.Show("Please select a rider to delete.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Check if rider has any orders, assignments, or dependents
                string checkOrdersQuery = "SELECT COUNT(*) FROM Orders WHERE RiderEmployeeNumber = @EmployeeNumber";
                string checkAssignmentsQuery = "SELECT COUNT(*) FROM BikeAssignments WHERE RiderEmployeeNumber = @EmployeeNumber";
                string checkDependentsQuery = "SELECT COUNT(*) FROM Dependents WHERE RiderEmployeeNumber = @EmployeeNumber";
                
                SqlParameter[] checkParameters = {
                    new SqlParameter("@EmployeeNumber", selectedEmployeeNumber)
                };

                int orderCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkOrdersQuery, checkParameters));
                int assignmentCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkAssignmentsQuery, checkParameters));
                int dependentCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkDependentsQuery, checkParameters));

                if (orderCount > 0 || assignmentCount > 0 || dependentCount > 0)
                {
                    string message = "This rider cannot be deleted because they have:\n";
                    if (orderCount > 0)
                        message += $"- {orderCount} order(s)\n";
                    if (assignmentCount > 0)
                        message += $"- {assignmentCount} bike assignment(s)\n";
                    if (dependentCount > 0)
                        message += $"- {dependentCount} dependent(s)\n";
                    
                    message += "\nWould you like to:\n" +
                              "• Set this rider as Inactive (recommended) - Click Yes\n" +
                              "• Force delete with all relationships - Click No\n" +
                              "• Cancel - Click Cancel";

                    DialogResult result = MessageBox.Show(message, "Rider Has Dependencies", 
                        MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        // Set as inactive instead of deleting
                        string updateQuery = "UPDATE Riders SET IsActive = 0 WHERE EmployeeNumber = @EmployeeNumber";
                        int updateResult = DatabaseHelper.ExecuteNonQuery(updateQuery, checkParameters);
                        if (updateResult > 0)
                        {
                            MessageBox.Show("Rider has been set as inactive.", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadRiders();
                        }
                        return;
                    }
                    else if (result == DialogResult.No)
                    {
                        // Force delete with cascade
                        if (MessageBox.Show("WARNING: This will permanently delete the rider and all their relationships including orders, assignments, and dependents. Are you sure?", 
                            "Force Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes)
                            return;

                        // Use transaction for safe deletion
                        string[] queries = {
                            "DELETE FROM OrderItems WHERE OrderNo IN (SELECT OrderNo FROM Orders WHERE RiderEmployeeNumber = @EmployeeNumber)",
                            "DELETE FROM Orders WHERE RiderEmployeeNumber = @EmployeeNumber",
                            "UPDATE BikeAssignments SET ReturnedDate = GETDATE() WHERE RiderEmployeeNumber = @EmployeeNumber AND ReturnedDate IS NULL",
                            "DELETE FROM Dependents WHERE RiderEmployeeNumber = @EmployeeNumber",
                            "DELETE FROM Riders WHERE EmployeeNumber = @EmployeeNumber"
                        };

                        SqlParameter[][] parameters = {
                            checkParameters, checkParameters, checkParameters, checkParameters, checkParameters
                        };

                        if (DatabaseHelper.ExecuteTransaction(queries, parameters))
                        {
                            MessageBox.Show("Rider and all relationships deleted successfully!", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                            LoadRiders();
                        }
                    }
                    // Cancel - do nothing
                }
                else
                {
                    // No dependencies, safe to delete
                    if (MessageBox.Show("Are you sure you want to delete this rider?", "Confirm Delete", 
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string query = "DELETE FROM Riders WHERE EmployeeNumber = @EmployeeNumber";
                        int deleteResult = DatabaseHelper.ExecuteNonQuery(query, checkParameters);
                        if (deleteResult > 0)
                        {
                            MessageBox.Show("Rider deleted successfully!", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                            LoadRiders();
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 547) // Foreign key constraint violation
                {
                    MessageBox.Show("Cannot delete this rider because they have related records in the system. " +
                                  "Consider setting them as inactive instead.", 
                                  "Cannot Delete - Rider Has Related Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Database error deleting rider: " + sqlEx.Message, "Database Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting rider: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            LoadRiders();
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
                string query = @"SELECT EmployeeNumber, FirstName, MiddleName, LastName, NIC, 
                               DateOfBirth, ContactNumber, LicenseNumber, LocationNo, Lane, Street, City, 
                               Age, IsActive, CreatedDate 
                               FROM Riders 
                               WHERE FirstName LIKE @SearchText OR LastName LIKE @SearchText 
                               OR NIC LIKE @SearchText OR ContactNumber LIKE @SearchText 
                               OR LicenseNumber LIKE @SearchText OR City LIKE @SearchText
                               ORDER BY FirstName, LastName";

                SqlParameter[] parameters = {
                    new SqlParameter("@SearchText", "%" + searchText + "%")
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                ridersDataGridView.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching riders: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(firstNameTextBox.Text))
            {
                MessageBox.Show("First name is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                firstNameTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(lastNameTextBox.Text))
            {
                MessageBox.Show("Last name is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lastNameTextBox.Focus();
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

            if (string.IsNullOrWhiteSpace(licenseTextBox.Text))
            {
                MessageBox.Show("License number is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                licenseTextBox.Focus();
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
            selectedEmployeeNumber = -1;
            firstNameTextBox.Clear();
            middleNameTextBox.Clear();
            lastNameTextBox.Clear();
            nicTextBox.Clear();
            dobDateTimePicker.Value = DateTime.Now;
            contactTextBox.Clear();
            licenseTextBox.Clear();
            locationTextBox.Clear();
            laneTextBox.Clear();
            streetTextBox.Clear();
            cityTextBox.Clear();
            isActiveCheckBox.Checked = true;
            ridersDataGridView.ClearSelection();
        }

        // Designer components
        private System.ComponentModel.IContainer components = null;
        private Panel topPanel;
        private Panel formPanel;
        private Panel buttonPanel;
        private Label titleLabel;
        private DataGridView ridersDataGridView;
        private GroupBox riderDetailsGroupBox;
        private Label firstNameLabel;
        private Label middleNameLabel;
        private Label lastNameLabel;
        private Label nicLabel;
        private Label dobLabel;
        private Label contactLabel;
        private Label licenseLabel;
        private Label locationLabel;
        private Label laneLabel;
        private Label streetLabel;
        private Label cityLabel;
        private TextBox firstNameTextBox;
        private TextBox middleNameTextBox;
        private TextBox lastNameTextBox;
        private TextBox nicTextBox;
        private DateTimePicker dobDateTimePicker;
        private TextBox contactTextBox;
        private TextBox licenseTextBox;
        private TextBox locationTextBox;
        private TextBox laneTextBox;
        private TextBox streetTextBox;
        private TextBox cityTextBox;
        private CheckBox isActiveCheckBox;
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
            this.ridersDataGridView = new DataGridView();
            this.riderDetailsGroupBox = new GroupBox();
            this.searchLabel = new Label();
            this.searchTextBox = new TextBox();
            
            // Initialize all controls
            this.firstNameLabel = new Label();
            this.middleNameLabel = new Label();
            this.lastNameLabel = new Label();
            this.nicLabel = new Label();
            this.dobLabel = new Label();
            this.contactLabel = new Label();
            this.licenseLabel = new Label();
            this.locationLabel = new Label();
            this.laneLabel = new Label();
            this.streetLabel = new Label();
            this.cityLabel = new Label();
            this.firstNameTextBox = new TextBox();
            this.middleNameTextBox = new TextBox();
            this.lastNameTextBox = new TextBox();
            this.nicTextBox = new TextBox();
            this.dobDateTimePicker = new DateTimePicker();
            this.contactTextBox = new TextBox();
            this.licenseTextBox = new TextBox();
            this.locationTextBox = new TextBox();
            this.laneTextBox = new TextBox();
            this.streetTextBox = new TextBox();
            this.cityTextBox = new TextBox();
            this.isActiveCheckBox = new CheckBox();
            this.addButton = new Button();
            this.updateButton = new Button();
            this.deleteButton = new Button();
            this.clearButton = new Button();
            this.refreshButton = new Button();
            this.closeButton = new Button();
            
            this.topPanel.SuspendLayout();
            this.formPanel.SuspendLayout();
            this.buttonPanel.SuspendLayout();
            this.riderDetailsGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ridersDataGridView)).BeginInit();
            this.SuspendLayout();

            // Basic form setup
            this.Text = "Riders Management";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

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
            this.titleLabel.Text = "Riders Management";

            // formPanel
            this.formPanel.BackColor = Color.FromArgb(236, 240, 241);
            this.formPanel.Controls.Add(this.ridersDataGridView);
            this.formPanel.Controls.Add(this.riderDetailsGroupBox);
            this.formPanel.Controls.Add(this.searchLabel);
            this.formPanel.Controls.Add(this.searchTextBox);
            this.formPanel.Dock = DockStyle.Fill;

            // searchLabel and searchTextBox
            this.searchLabel.AutoSize = true;
            this.searchLabel.Font = new Font("Segoe UI", 10F);
            this.searchLabel.Location = new Point(20, 20);
            this.searchLabel.Text = "Search:";

            this.searchTextBox.Font = new Font("Segoe UI", 10F);
            this.searchTextBox.Location = new Point(80, 17);
            this.searchTextBox.Size = new Size(200, 25);
            this.searchTextBox.TextChanged += new EventHandler(this.searchTextBox_TextChanged);

            // ridersDataGridView
            this.ridersDataGridView.AllowUserToAddRows = false;
            this.ridersDataGridView.AllowUserToDeleteRows = false;
            this.ridersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.ridersDataGridView.BackgroundColor = Color.White;
            this.ridersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ridersDataGridView.Location = new Point(20, 55);
            this.ridersDataGridView.ReadOnly = true;
            this.ridersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.ridersDataGridView.Size = new Size(750, 470);
            this.ridersDataGridView.SelectionChanged += new EventHandler(this.ridersDataGridView_SelectionChanged);

            // riderDetailsGroupBox
            this.riderDetailsGroupBox.BackColor = Color.White;
            this.riderDetailsGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.riderDetailsGroupBox.Location = new Point(790, 55);
            this.riderDetailsGroupBox.Size = new Size(370, 520);
            this.riderDetailsGroupBox.Text = "Rider Details";

            // Add all form fields to the group box with proper positioning
            int labelLeft = 15;
            int textBoxLeft = 15;
            int fieldTop = 30;
            int fieldSpacing = 45;

            // First Name
            this.firstNameLabel.AutoSize = true;
            this.firstNameLabel.Font = new Font("Segoe UI", 9F);
            this.firstNameLabel.Location = new Point(labelLeft, fieldTop);
            this.firstNameLabel.Text = "First Name:";
            this.firstNameTextBox.Font = new Font("Segoe UI", 9F);
            this.firstNameTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.firstNameTextBox.Size = new Size(340, 23);

            // Middle Name
            fieldTop += fieldSpacing;
            this.middleNameLabel.AutoSize = true;
            this.middleNameLabel.Font = new Font("Segoe UI", 9F);
            this.middleNameLabel.Location = new Point(labelLeft, fieldTop);
            this.middleNameLabel.Text = "Middle Name:";
            this.middleNameTextBox.Font = new Font("Segoe UI", 9F);
            this.middleNameTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.middleNameTextBox.Size = new Size(340, 23);

            // Last Name
            fieldTop += fieldSpacing;
            this.lastNameLabel.AutoSize = true;
            this.lastNameLabel.Font = new Font("Segoe UI", 9F);
            this.lastNameLabel.Location = new Point(labelLeft, fieldTop);
            this.lastNameLabel.Text = "Last Name:";
            this.lastNameTextBox.Font = new Font("Segoe UI", 9F);
            this.lastNameTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.lastNameTextBox.Size = new Size(340, 23);

            // Add remaining fields similarly...
            fieldTop += fieldSpacing;
            this.nicLabel.Text = "NIC:";
            this.nicLabel.Location = new Point(labelLeft, fieldTop);
            this.nicTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.nicTextBox.Size = new Size(340, 23);

            fieldTop += fieldSpacing;
            this.dobLabel.Text = "Date of Birth:";
            this.dobLabel.Location = new Point(labelLeft, fieldTop);
            this.dobDateTimePicker.Format = DateTimePickerFormat.Short;
            this.dobDateTimePicker.Location = new Point(textBoxLeft, fieldTop + 20);
            this.dobDateTimePicker.Size = new Size(340, 23);

            fieldTop += fieldSpacing;
            this.contactLabel.Text = "Contact Number:";
            this.contactLabel.Location = new Point(labelLeft, fieldTop);
            this.contactTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.contactTextBox.Size = new Size(340, 23);

            fieldTop += fieldSpacing;
            this.licenseLabel.Text = "License Number:";
            this.licenseLabel.Location = new Point(labelLeft, fieldTop);
            this.licenseTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.licenseTextBox.Size = new Size(340, 23);

            fieldTop += fieldSpacing;
            this.locationLabel.Text = "Location No:";
            this.locationLabel.Location = new Point(labelLeft, fieldTop);
            this.locationTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.locationTextBox.Size = new Size(340, 23);

            fieldTop += fieldSpacing;
            this.cityLabel.Text = "City:";
            this.cityLabel.Location = new Point(labelLeft, fieldTop);
            this.cityTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.cityTextBox.Size = new Size(340, 23);

            fieldTop += fieldSpacing;
            this.isActiveCheckBox.Text = "Active";
            this.isActiveCheckBox.Checked = true;
            this.isActiveCheckBox.Location = new Point(labelLeft, fieldTop);

            // Add all controls to groupbox
            this.riderDetailsGroupBox.Controls.AddRange(new Control[] {
                this.firstNameLabel, this.firstNameTextBox,
                this.middleNameLabel, this.middleNameTextBox,
                this.lastNameLabel, this.lastNameTextBox,
                this.nicLabel, this.nicTextBox,
                this.dobLabel, this.dobDateTimePicker,
                this.contactLabel, this.contactTextBox,
                this.licenseLabel, this.licenseTextBox,
                this.locationLabel, this.locationTextBox,
                this.cityLabel, this.cityTextBox,
                this.isActiveCheckBox
            });

            // buttonPanel
            this.buttonPanel.BackColor = Color.FromArgb(236, 240, 241);
            this.buttonPanel.Controls.AddRange(new Control[] {
                this.addButton, this.updateButton, this.deleteButton,
                this.clearButton, this.refreshButton, this.closeButton
            });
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

            // Add panels to form
            this.Controls.Add(this.formPanel);
            this.Controls.Add(this.buttonPanel);
            this.Controls.Add(this.topPanel);

            this.topPanel.ResumeLayout(false);
            this.formPanel.ResumeLayout(false);
            this.buttonPanel.ResumeLayout(false);
            this.riderDetailsGroupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ridersDataGridView)).EndInit();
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