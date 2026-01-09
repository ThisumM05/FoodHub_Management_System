using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FoodHubManagement
{
    public partial class MotorBikesForm : Form
    {
        private string selectedVehicleRegNo = "";

        public MotorBikesForm()
        {
            InitializeComponent();
            LoadMotorBikes();
            LoadRiders();
        }

        private void LoadMotorBikes()
        {
            try
            {
                string query = @"SELECT mb.VehicleRegistrationNumber, mb.Brand, mb.Model, mb.EngineNumber, 
                               mb.VehicleRegisteredDate, mb.IsActive, mb.CreatedDate,
                               STRING_AGG(bc.ColorName, ', ') as Colors,
                               CASE 
                                   WHEN ba.RiderEmployeeNumber IS NOT NULL THEN r.FirstName + ' ' + r.LastName
                                   ELSE 'Available'
                               END as CurrentRider
                               FROM MotorBikes mb
                               LEFT JOIN BikeColors bc ON mb.VehicleRegistrationNumber = bc.VehicleRegistrationNumber
                               LEFT JOIN BikeAssignments ba ON mb.VehicleRegistrationNumber = ba.VehicleRegistrationNumber 
                                   AND ba.ReturnedDate IS NULL
                               LEFT JOIN Riders r ON ba.RiderEmployeeNumber = r.EmployeeNumber
                               GROUP BY mb.VehicleRegistrationNumber, mb.Brand, mb.Model, mb.EngineNumber, 
                               mb.VehicleRegisteredDate, mb.IsActive, mb.CreatedDate, ba.RiderEmployeeNumber, 
                               r.FirstName, r.LastName
                               ORDER BY mb.Brand, mb.Model";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                motorBikesDataGridView.DataSource = dt;

                // Format columns
                if (motorBikesDataGridView.Columns["VehicleRegistrationNumber"] != null)
                    motorBikesDataGridView.Columns["VehicleRegistrationNumber"].HeaderText = "Reg Number";
                if (motorBikesDataGridView.Columns["EngineNumber"] != null)
                    motorBikesDataGridView.Columns["EngineNumber"].HeaderText = "Engine #";
                if (motorBikesDataGridView.Columns["VehicleRegisteredDate"] != null)
                    motorBikesDataGridView.Columns["VehicleRegisteredDate"].HeaderText = "Reg Date";
                if (motorBikesDataGridView.Columns["IsActive"] != null)
                    motorBikesDataGridView.Columns["IsActive"].HeaderText = "Active";
                if (motorBikesDataGridView.Columns["CreatedDate"] != null)
                    motorBikesDataGridView.Columns["CreatedDate"].HeaderText = "Created";
                if (motorBikesDataGridView.Columns["CurrentRider"] != null)
                    motorBikesDataGridView.Columns["CurrentRider"].HeaderText = "Current Rider";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading motor bikes: " + ex.Message, "Error", 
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

        private void LoadAssignmentHistory()
        {
            if (string.IsNullOrEmpty(selectedVehicleRegNo)) return;

            try
            {
                string query = @"SELECT ba.AssignedDate, ba.ReturnedDate, 
                               r.FirstName + ' ' + r.LastName as RiderName,
                               ba.StartMeterReading, ba.EndMeterReading
                               FROM BikeAssignments ba
                               INNER JOIN Riders r ON ba.RiderEmployeeNumber = r.EmployeeNumber
                               WHERE ba.VehicleRegistrationNumber = @VehicleRegNo
                               ORDER BY ba.AssignedDate DESC";

                SqlParameter[] parameters = {
                    new SqlParameter("@VehicleRegNo", selectedVehicleRegNo)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                assignmentHistoryDataGridView.DataSource = dt;

                // Format columns
                if (assignmentHistoryDataGridView.Columns["AssignedDate"] != null)
                    assignmentHistoryDataGridView.Columns["AssignedDate"].HeaderText = "Assigned Date";
                if (assignmentHistoryDataGridView.Columns["ReturnedDate"] != null)
                    assignmentHistoryDataGridView.Columns["ReturnedDate"].HeaderText = "Returned Date";
                if (assignmentHistoryDataGridView.Columns["RiderName"] != null)
                    assignmentHistoryDataGridView.Columns["RiderName"].HeaderText = "Rider";
                if (assignmentHistoryDataGridView.Columns["StartMeterReading"] != null)
                    assignmentHistoryDataGridView.Columns["StartMeterReading"].HeaderText = "Start Reading";
                if (assignmentHistoryDataGridView.Columns["EndMeterReading"] != null)
                    assignmentHistoryDataGridView.Columns["EndMeterReading"].HeaderText = "End Reading";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading assignment history: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void motorBikesDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (motorBikesDataGridView.SelectedRows.Count > 0)
            {
                DataGridViewRow row = motorBikesDataGridView.SelectedRows[0];
                selectedVehicleRegNo = row.Cells["VehicleRegistrationNumber"].Value?.ToString();
                
                regNumberTextBox.Text = selectedVehicleRegNo;
                brandTextBox.Text = row.Cells["Brand"].Value?.ToString();
                modelTextBox.Text = row.Cells["Model"].Value?.ToString();
                engineNumberTextBox.Text = row.Cells["EngineNumber"].Value?.ToString();
                
                if (row.Cells["VehicleRegisteredDate"].Value != DBNull.Value)
                    regDatePicker.Value = Convert.ToDateTime(row.Cells["VehicleRegisteredDate"].Value);
                
                if (row.Cells["IsActive"].Value != DBNull.Value)
                    isActiveCheckBox.Checked = Convert.ToBoolean(row.Cells["IsActive"].Value);

                colorsTextBox.Text = row.Cells["Colors"].Value?.ToString() ?? "";
                
                LoadAssignmentHistory();
                CheckCurrentAssignment();
            }
        }

        private void CheckCurrentAssignment()
        {
            try
            {
                string query = @"SELECT ba.RiderEmployeeNumber, r.FirstName + ' ' + r.LastName as RiderName
                               FROM BikeAssignments ba
                               INNER JOIN Riders r ON ba.RiderEmployeeNumber = r.EmployeeNumber
                               WHERE ba.VehicleRegistrationNumber = @VehicleRegNo AND ba.ReturnedDate IS NULL";

                SqlParameter[] parameters = {
                    new SqlParameter("@VehicleRegNo", selectedVehicleRegNo)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                if (dt.Rows.Count > 0)
                {
                    // Bike is currently assigned
                    int riderId = Convert.ToInt32(dt.Rows[0]["RiderEmployeeNumber"]);
                    for (int i = 0; i < riderComboBox.Items.Count; i++)
                    {
                        DataRowView drv = riderComboBox.Items[i] as DataRowView;
                        if (Convert.ToInt32(drv["EmployeeNumber"]) == riderId)
                        {
                            riderComboBox.SelectedIndex = i;
                            break;
                        }
                    }
                    assignButton.Text = "Return Bike";
                    assignButton.BackColor = Color.FromArgb(231, 76, 60);
                }
                else
                {
                    // Bike is available
                    riderComboBox.SelectedIndex = -1;
                    assignButton.Text = "Assign Bike";
                    assignButton.BackColor = Color.FromArgb(39, 174, 96);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking assignment: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                string query = @"INSERT INTO MotorBikes (VehicleRegistrationNumber, Brand, Model, EngineNumber, 
                               VehicleRegisteredDate, IsActive) 
                               VALUES (@VehicleRegistrationNumber, @Brand, @Model, @EngineNumber, 
                               @VehicleRegisteredDate, @IsActive)";

                SqlParameter[] parameters = {
                    new SqlParameter("@VehicleRegistrationNumber", regNumberTextBox.Text.Trim()),
                    new SqlParameter("@Brand", brandTextBox.Text.Trim()),
                    new SqlParameter("@Model", modelTextBox.Text.Trim()),
                    new SqlParameter("@EngineNumber", engineNumberTextBox.Text.Trim()),
                    new SqlParameter("@VehicleRegisteredDate", regDatePicker.Value.Date),
                    new SqlParameter("@IsActive", isActiveCheckBox.Checked)
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    // Add colors if specified
                    AddColors(regNumberTextBox.Text.Trim());
                    
                    MessageBox.Show("Motor bike added successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadMotorBikes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding motor bike: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddColors(string vehicleRegNo)
        {
            if (string.IsNullOrWhiteSpace(colorsTextBox.Text))
                return;

            try
            {
                string[] colors = colorsTextBox.Text.Split(',');
                foreach (string color in colors)
                {
                    string colorTrimmed = color.Trim();
                    if (!string.IsNullOrWhiteSpace(colorTrimmed))
                    {
                        string query = "INSERT INTO BikeColors (VehicleRegistrationNumber, ColorName) VALUES (@VehicleRegNo, @ColorName)";
                        SqlParameter[] parameters = {
                            new SqlParameter("@VehicleRegNo", vehicleRegNo),
                            new SqlParameter("@ColorName", colorTrimmed)
                        };
                        DatabaseHelper.ExecuteNonQuery(query, parameters);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding colors: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedVehicleRegNo))
            {
                MessageBox.Show("Please select a motor bike to update.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                string query = @"UPDATE MotorBikes SET Brand = @Brand, Model = @Model, 
                               EngineNumber = @EngineNumber, VehicleRegisteredDate = @VehicleRegisteredDate, 
                               IsActive = @IsActive 
                               WHERE VehicleRegistrationNumber = @VehicleRegistrationNumber";

                SqlParameter[] parameters = {
                    new SqlParameter("@VehicleRegistrationNumber", selectedVehicleRegNo),
                    new SqlParameter("@Brand", brandTextBox.Text.Trim()),
                    new SqlParameter("@Model", modelTextBox.Text.Trim()),
                    new SqlParameter("@EngineNumber", engineNumberTextBox.Text.Trim()),
                    new SqlParameter("@VehicleRegisteredDate", regDatePicker.Value.Date),
                    new SqlParameter("@IsActive", isActiveCheckBox.Checked)
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    // Update colors
                    DatabaseHelper.ExecuteNonQuery("DELETE FROM BikeColors WHERE VehicleRegistrationNumber = @VehicleRegNo", 
                        new SqlParameter[] { new SqlParameter("@VehicleRegNo", selectedVehicleRegNo) });
                    AddColors(selectedVehicleRegNo);

                    MessageBox.Show("Motor bike updated successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMotorBikes();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating motor bike: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void assignButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedVehicleRegNo))
            {
                MessageBox.Show("Please select a motor bike.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Check if bike is currently assigned
                string checkQuery = "SELECT COUNT(*) FROM BikeAssignments WHERE VehicleRegistrationNumber = @VehicleRegNo AND ReturnedDate IS NULL";
                SqlParameter[] checkParams = { new SqlParameter("@VehicleRegNo", selectedVehicleRegNo) };
                int currentAssignments = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams));

                if (currentAssignments > 0)
                {
                    // Return bike
                    if (MessageBox.Show("Are you sure you want to return this bike?", "Confirm Return", 
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string readingInput = ShowInputDialog("Enter the end meter reading:", "End Meter Reading");
                        if (!string.IsNullOrEmpty(readingInput) && decimal.TryParse(readingInput, out decimal endReading))
                        {
                            string returnQuery = @"UPDATE BikeAssignments SET ReturnedDate = @ReturnedDate, 
                                                 EndMeterReading = @EndReading
                                                 WHERE VehicleRegistrationNumber = @VehicleRegNo AND ReturnedDate IS NULL";
                            SqlParameter[] returnParams = {
                                new SqlParameter("@VehicleRegNo", selectedVehicleRegNo),
                                new SqlParameter("@ReturnedDate", DateTime.Now.Date),
                                new SqlParameter("@EndReading", endReading)
                            };
                            
                            int result = DatabaseHelper.ExecuteNonQuery(returnQuery, returnParams);
                            if (result > 0)
                            {
                                MessageBox.Show("Bike returned successfully!", "Success", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadMotorBikes();
                                LoadAssignmentHistory();
                                CheckCurrentAssignment();
                            }
                        }
                    }
                }
                else
                {
                    // Assign bike
                    if (riderComboBox.SelectedValue == null)
                    {
                        MessageBox.Show("Please select a rider to assign the bike to.", "Warning", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string readingInput = ShowInputDialog("Enter the start meter reading:", "Start Meter Reading");
                    if (!string.IsNullOrEmpty(readingInput) && decimal.TryParse(readingInput, out decimal startReading))
                    {
                        string assignQuery = @"INSERT INTO BikeAssignments (VehicleRegistrationNumber, RiderEmployeeNumber, 
                                             AssignedDate, StartMeterReading) 
                                             VALUES (@VehicleRegNo, @RiderEmployeeNumber, @AssignedDate, @StartReading)";
                        SqlParameter[] assignParams = {
                            new SqlParameter("@VehicleRegNo", selectedVehicleRegNo),
                            new SqlParameter("@RiderEmployeeNumber", riderComboBox.SelectedValue),
                            new SqlParameter("@AssignedDate", DateTime.Now.Date),
                            new SqlParameter("@StartReading", startReading)
                        };
                        
                        int result = DatabaseHelper.ExecuteNonQuery(assignQuery, assignParams);
                        if (result > 0)
                        {
                            MessageBox.Show("Bike assigned successfully!", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadMotorBikes();
                            LoadAssignmentHistory();
                            CheckCurrentAssignment();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error with bike assignment: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedVehicleRegNo))
            {
                MessageBox.Show("Please select a motor bike to delete.", "Warning", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Check if bike has any orders or assignments
                string checkOrdersQuery = "SELECT COUNT(*) FROM Orders WHERE VehicleRegistrationNumber = @VehicleRegNo";
                string checkAssignmentsQuery = "SELECT COUNT(*) FROM BikeAssignments WHERE VehicleRegistrationNumber = @VehicleRegNo";
                
                SqlParameter[] checkParameters = {
                    new SqlParameter("@VehicleRegNo", selectedVehicleRegNo)
                };

                int orderCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkOrdersQuery, checkParameters));
                int assignmentCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkAssignmentsQuery, checkParameters));

                if (orderCount > 0 || assignmentCount > 0)
                {
                    string message = "This motor bike cannot be deleted because it has:\n";
                    if (orderCount > 0)
                        message += $"- {orderCount} order(s)\n";
                    if (assignmentCount > 0)
                        message += $"- {assignmentCount} assignment record(s)\n";
                    
                    message += "\nWould you like to:\n" +
                              "• Set this bike as Inactive (recommended) - Click Yes\n" +
                              "• Force delete with all relationships - Click No\n" +
                              "• Cancel - Click Cancel";

                    DialogResult result = MessageBox.Show(message, "Motor Bike Has Dependencies", 
                        MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        // Set as inactive instead of deleting
                        string updateQuery = "UPDATE MotorBikes SET IsActive = 0 WHERE VehicleRegistrationNumber = @VehicleRegNo";
                        int updateResult = DatabaseHelper.ExecuteNonQuery(updateQuery, checkParameters);
                        if (updateResult > 0)
                        {
                            MessageBox.Show("Motor bike has been set as inactive.", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadMotorBikes();
                        }
                        return;
                    }
                    else if (result == DialogResult.No)
                    {
                        // Force delete with cascade
                        if (MessageBox.Show("WARNING: This will permanently delete the motor bike and all its relationships including orders and assignments. Are you sure?", 
                            "Force Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes)
                            return;

                        // Use transaction for safe deletion
                        string[] queries = {
                            "UPDATE Orders SET VehicleRegistrationNumber = NULL WHERE VehicleRegistrationNumber = @VehicleRegNo",
                            "DELETE FROM BikeAssignments WHERE VehicleRegistrationNumber = @VehicleRegNo",
                            "DELETE FROM BikeColors WHERE VehicleRegistrationNumber = @VehicleRegNo",
                            "DELETE FROM MotorBikes WHERE VehicleRegistrationNumber = @VehicleRegNo"
                        };

                        SqlParameter[][] parameters = {
                            checkParameters, checkParameters, checkParameters, checkParameters
                        };

                        if (DatabaseHelper.ExecuteTransaction(queries, parameters))
                        {
                            MessageBox.Show("Motor bike and all relationships deleted successfully!", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                            LoadMotorBikes();
                        }
                    }
                    // Cancel - do nothing
                }
                else
                {
                    // No dependencies, safe to delete
                    if (MessageBox.Show("Are you sure you want to delete this motor bike?", "Confirm Delete", 
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // Delete colors first, then bike
                        string[] queries = {
                            "DELETE FROM BikeColors WHERE VehicleRegistrationNumber = @VehicleRegNo",
                            "DELETE FROM MotorBikes WHERE VehicleRegistrationNumber = @VehicleRegNo"
                        };

                        SqlParameter[][] parameters = {
                            checkParameters, checkParameters
                        };

                        if (DatabaseHelper.ExecuteTransaction(queries, parameters))
                        {
                            MessageBox.Show("Motor bike deleted successfully!", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearForm();
                            LoadMotorBikes();
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                if (sqlEx.Number == 547) // Foreign key constraint violation
                {
                    MessageBox.Show("Cannot delete this motor bike because it's being used in orders or assignments. " +
                                  "Consider setting it as inactive instead.", 
                                  "Cannot Delete - Bike In Use", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Database error deleting motor bike: " + sqlEx.Message, "Database Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting motor bike: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            LoadMotorBikes();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(regNumberTextBox.Text))
            {
                MessageBox.Show("Registration number is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                regNumberTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(brandTextBox.Text))
            {
                MessageBox.Show("Brand is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                brandTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(modelTextBox.Text))
            {
                MessageBox.Show("Model is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                modelTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(engineNumberTextBox.Text))
            {
                MessageBox.Show("Engine number is required.", "Validation Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                engineNumberTextBox.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            selectedVehicleRegNo = "";
            regNumberTextBox.Clear();
            brandTextBox.Clear();
            modelTextBox.Clear();
            engineNumberTextBox.Clear();
            regDatePicker.Value = DateTime.Now;
            isActiveCheckBox.Checked = true;
            colorsTextBox.Clear();
            riderComboBox.SelectedIndex = -1;
            motorBikesDataGridView.ClearSelection();
            assignmentHistoryDataGridView.DataSource = null;
            assignButton.Text = "Assign Bike";
            assignButton.BackColor = Color.FromArgb(39, 174, 96);
        }

        // Designer components
        private System.ComponentModel.IContainer components = null;
        private DataGridView motorBikesDataGridView;
        private DataGridView assignmentHistoryDataGridView;
        private TextBox regNumberTextBox;
        private TextBox brandTextBox;
        private TextBox modelTextBox;
        private TextBox engineNumberTextBox;
        private DateTimePicker regDatePicker;
        private CheckBox isActiveCheckBox;
        private TextBox colorsTextBox;
        private ComboBox riderComboBox;
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;
        private Button clearButton;
        private Button refreshButton;
        private Button closeButton;
        private Button assignButton;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Basic form setup
            this.Text = "Motor Bikes & Assignment Management";
            this.Size = new Size(1400, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(236, 240, 241);

            // Top Panel
            Panel topPanel = new Panel();
            topPanel.BackColor = Color.FromArgb(41, 128, 185);
            topPanel.Dock = DockStyle.Top;
            topPanel.Size = new Size(1400, 60);

            Label titleLabel = new Label();
            titleLabel.Text = "Motor Bikes & Assignment Management";
            titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(20, 15);
            titleLabel.AutoSize = true;
            topPanel.Controls.Add(titleLabel);

            // DataGridViews
            this.motorBikesDataGridView = new DataGridView();
            this.motorBikesDataGridView.Location = new Point(20, 80);
            this.motorBikesDataGridView.Size = new Size(650, 300);
            this.motorBikesDataGridView.BackgroundColor = Color.White;
            this.motorBikesDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.motorBikesDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.motorBikesDataGridView.AllowUserToAddRows = false;
            this.motorBikesDataGridView.ReadOnly = true;
            this.motorBikesDataGridView.SelectionChanged += new EventHandler(this.motorBikesDataGridView_SelectionChanged);

            this.assignmentHistoryDataGridView = new DataGridView();
            this.assignmentHistoryDataGridView.Location = new Point(20, 400);
            this.assignmentHistoryDataGridView.Size = new Size(650, 200);
            this.assignmentHistoryDataGridView.BackgroundColor = Color.White;
            this.assignmentHistoryDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.assignmentHistoryDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.assignmentHistoryDataGridView.AllowUserToAddRows = false;
            this.assignmentHistoryDataGridView.ReadOnly = true;

            // Labels
            Label historyLabel = new Label();
            historyLabel.Text = "Assignment History:";
            historyLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            historyLabel.Location = new Point(20, 385);
            historyLabel.AutoSize = true;

            // Form fields
            GroupBox detailsGroupBox = new GroupBox();
            detailsGroupBox.Text = "Motor Bike Details";
            detailsGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            detailsGroupBox.Location = new Point(690, 80);
            detailsGroupBox.Size = new Size(320, 320);
            detailsGroupBox.BackColor = Color.White;

            GroupBox assignmentGroupBox = new GroupBox();
            assignmentGroupBox.Text = "Bike Assignment";
            assignmentGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            assignmentGroupBox.Location = new Point(690, 420);
            assignmentGroupBox.Size = new Size(320, 120);
            assignmentGroupBox.BackColor = Color.White;

            int labelX = 15;
            int textX = 15;
            int y = 30;
            int spacing = 40;

            // Registration Number
            Label regLabel = new Label() { Text = "Registration Number:", Location = new Point(labelX, y), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            this.regNumberTextBox = new TextBox() { Location = new Point(textX, y + 20), Size = new Size(290, 23), Font = new Font("Segoe UI", 9F) };

            y += spacing;
            Label brandLabel = new Label() { Text = "Brand:", Location = new Point(labelX, y), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            this.brandTextBox = new TextBox() { Location = new Point(textX, y + 20), Size = new Size(290, 23), Font = new Font("Segoe UI", 9F) };

            y += spacing;
            Label modelLabel = new Label() { Text = "Model:", Location = new Point(labelX, y), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            this.modelTextBox = new TextBox() { Location = new Point(textX, y + 20), Size = new Size(290, 23), Font = new Font("Segoe UI", 9F) };

            y += spacing;
            Label engineLabel = new Label() { Text = "Engine Number:", Location = new Point(labelX, y), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            this.engineNumberTextBox = new TextBox() { Location = new Point(textX, y + 20), Size = new Size(290, 23), Font = new Font("Segoe UI", 9F) };

            y += spacing;
            Label regDateLabel = new Label() { Text = "Registration Date:", Location = new Point(labelX, y), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            this.regDatePicker = new DateTimePicker() { Location = new Point(textX, y + 20), Size = new Size(290, 23), Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 9F) };

            y += spacing;
            Label colorsLabel = new Label() { Text = "Colors (comma separated):", Location = new Point(labelX, y), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            this.colorsTextBox = new TextBox() { Location = new Point(textX, y + 20), Size = new Size(290, 23), Font = new Font("Segoe UI", 9F) };

            y += spacing;
            this.isActiveCheckBox = new CheckBox() { Text = "Active", Location = new Point(labelX, y), Checked = true, Font = new Font("Segoe UI", 9F) };

            detailsGroupBox.Controls.AddRange(new Control[] {
                regLabel, this.regNumberTextBox, brandLabel, this.brandTextBox,
                modelLabel, this.modelTextBox, engineLabel, this.engineNumberTextBox,
                regDateLabel, this.regDatePicker, colorsLabel, this.colorsTextBox, this.isActiveCheckBox
            });

            // Assignment controls
            Label riderLabel = new Label() { Text = "Select Rider:", Location = new Point(15, 30), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            this.riderComboBox = new ComboBox() { 
                Location = new Point(15, 50), 
                Size = new Size(200, 23), 
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F)
            };
            this.assignButton = CreateButton("Assign Bike", 230, 50, Color.FromArgb(39, 174, 96));
            this.assignButton.Click += new EventHandler(this.assignButton_Click);

            assignmentGroupBox.Controls.AddRange(new Control[] { riderLabel, this.riderComboBox, this.assignButton });

            // Main buttons
            y = 620;
            int buttonX = 20;
            this.addButton = CreateButton("Add", buttonX, y, Color.FromArgb(39, 174, 96));
            this.addButton.Click += new EventHandler(this.addButton_Click);
            
            buttonX += 120;
            this.updateButton = CreateButton("Update", buttonX, y, Color.FromArgb(52, 152, 219));
            this.updateButton.Click += new EventHandler(this.updateButton_Click);
            
            buttonX += 120;
            this.deleteButton = CreateButton("Delete", buttonX, y, Color.FromArgb(231, 76, 60));
            this.deleteButton.Click += new EventHandler(this.deleteButton_Click);
            
            buttonX += 120;
            this.clearButton = CreateButton("Clear", buttonX, y, Color.FromArgb(149, 165, 166));
            this.clearButton.Click += new EventHandler(this.clearButton_Click);
            
            buttonX += 120;
            this.refreshButton = CreateButton("Refresh", buttonX, y, Color.FromArgb(155, 89, 182));
            this.refreshButton.Click += new EventHandler(this.refreshButton_Click);
            
            buttonX += 120;
            this.closeButton = CreateButton("Close", buttonX, y, Color.FromArgb(127, 140, 141));
            this.closeButton.Click += new EventHandler(this.closeButton_Click);

            // Add all controls
            this.Controls.AddRange(new Control[] {
                topPanel, this.motorBikesDataGridView, this.assignmentHistoryDataGridView,
                historyLabel, detailsGroupBox, assignmentGroupBox,
                this.addButton, this.updateButton, this.deleteButton,
                this.clearButton, this.refreshButton, this.closeButton
            });
            
            this.ResumeLayout(false);
        }

        private Button CreateButton(string text, int x, int y, Color color)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(100, 30);
            btn.Location = new Point(x, y);
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn.ForeColor = Color.White;
            btn.BackColor = color;
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // Custom input dialog
        private string ShowInputDialog(string message, string title)
        {
            Form inputForm = new Form();
            inputForm.Width = 350;
            inputForm.Height = 150;
            inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            inputForm.Text = title;
            inputForm.StartPosition = FormStartPosition.CenterParent;
            inputForm.MaximizeBox = false;
            inputForm.MinimizeBox = false;

            Label label = new Label();
            label.Text = message;
            label.Location = new Point(20, 20);
            label.Size = new Size(300, 20);

            TextBox textBox = new TextBox();
            textBox.Location = new Point(20, 50);
            textBox.Size = new Size(200, 20);
            textBox.Text = "0";

            Button okButton = new Button();
            okButton.Text = "OK";
            okButton.Location = new Point(230, 48);
            okButton.Size = new Size(75, 25);
            okButton.DialogResult = DialogResult.OK;

            Button cancelButton = new Button();
            cancelButton.Text = "Cancel";
            cancelButton.Location = new Point(230, 78);
            cancelButton.Size = new Size(75, 25);
            cancelButton.DialogResult = DialogResult.Cancel;

            inputForm.Controls.Add(label);
            inputForm.Controls.Add(textBox);
            inputForm.Controls.Add(okButton);
            inputForm.Controls.Add(cancelButton);
            inputForm.AcceptButton = okButton;
            inputForm.CancelButton = cancelButton;

            if (inputForm.ShowDialog() == DialogResult.OK)
                return textBox.Text;
            else
                return string.Empty;
        }
    }
}