using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FoodHubManagement
{
    public partial class BikeAssignmentsForm : Form
    {
        public BikeAssignmentsForm()
        {
            InitializeComponent();
            LoadAssignments();
            LoadAvailableBikes();
            LoadActiveRiders();
        }

        private void LoadAssignments()
        {
            try
            {
                string query = @"SELECT ba.AssignmentID, ba.VehicleRegistrationNumber, 
                               mb.Brand + ' ' + mb.Model as BikeDetails,
                               r.FirstName + ' ' + r.LastName as RiderName,
                               ba.AssignedDate, ba.ReturnedDate, ba.StartMeterReading, ba.EndMeterReading,
                               CASE WHEN ba.ReturnedDate IS NULL THEN 'Active' ELSE 'Completed' END as Status
                               FROM BikeAssignments ba
                               INNER JOIN MotorBikes mb ON ba.VehicleRegistrationNumber = mb.VehicleRegistrationNumber
                               INNER JOIN Riders r ON ba.RiderEmployeeNumber = r.EmployeeNumber
                               ORDER BY ba.AssignedDate DESC";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                assignmentsDataGridView.DataSource = dt;

                // Format columns
                if (assignmentsDataGridView.Columns["AssignmentID"] != null)
                    assignmentsDataGridView.Columns["AssignmentID"].HeaderText = "Assignment ID";
                if (assignmentsDataGridView.Columns["VehicleRegistrationNumber"] != null)
                    assignmentsDataGridView.Columns["VehicleRegistrationNumber"].HeaderText = "Reg Number";
                if (assignmentsDataGridView.Columns["BikeDetails"] != null)
                    assignmentsDataGridView.Columns["BikeDetails"].HeaderText = "Bike";
                if (assignmentsDataGridView.Columns["RiderName"] != null)
                    assignmentsDataGridView.Columns["RiderName"].HeaderText = "Rider";
                if (assignmentsDataGridView.Columns["AssignedDate"] != null)
                    assignmentsDataGridView.Columns["AssignedDate"].HeaderText = "Assigned";
                if (assignmentsDataGridView.Columns["ReturnedDate"] != null)
                    assignmentsDataGridView.Columns["ReturnedDate"].HeaderText = "Returned";
                if (assignmentsDataGridView.Columns["StartMeterReading"] != null)
                    assignmentsDataGridView.Columns["StartMeterReading"].HeaderText = "Start KM";
                if (assignmentsDataGridView.Columns["EndMeterReading"] != null)
                    assignmentsDataGridView.Columns["EndMeterReading"].HeaderText = "End KM";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading assignments: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAvailableBikes()
        {
            try
            {
                string query = @"SELECT mb.VehicleRegistrationNumber, mb.Brand + ' ' + mb.Model as BikeDetails
                               FROM MotorBikes mb
                               WHERE mb.IsActive = 1 
                               AND mb.VehicleRegistrationNumber NOT IN (
                                   SELECT VehicleRegistrationNumber FROM BikeAssignments 
                                   WHERE ReturnedDate IS NULL
                               )
                               ORDER BY mb.Brand, mb.Model";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                availableBikesDataGridView.DataSource = dt;

                // Format columns
                if (availableBikesDataGridView.Columns["VehicleRegistrationNumber"] != null)
                    availableBikesDataGridView.Columns["VehicleRegistrationNumber"].HeaderText = "Registration";
                if (availableBikesDataGridView.Columns["BikeDetails"] != null)
                    availableBikesDataGridView.Columns["BikeDetails"].HeaderText = "Bike Details";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading available bikes: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadActiveRiders()
        {
            try
            {
                string query = @"SELECT r.EmployeeNumber, r.FirstName + ' ' + r.LastName as RiderName,
                               r.ContactNumber, r.LicenseNumber,
                               CASE WHEN ba.VehicleRegistrationNumber IS NOT NULL 
                                    THEN 'Assigned: ' + ba.VehicleRegistrationNumber 
                                    ELSE 'Available' END as BikeStatus
                               FROM Riders r
                               LEFT JOIN BikeAssignments ba ON r.EmployeeNumber = ba.RiderEmployeeNumber 
                                   AND ba.ReturnedDate IS NULL
                               WHERE r.IsActive = 1
                               ORDER BY r.FirstName, r.LastName";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                activeRidersDataGridView.DataSource = dt;

                // Format columns
                if (activeRidersDataGridView.Columns["EmployeeNumber"] != null)
                    activeRidersDataGridView.Columns["EmployeeNumber"].HeaderText = "Emp #";
                if (activeRidersDataGridView.Columns["RiderName"] != null)
                    activeRidersDataGridView.Columns["RiderName"].HeaderText = "Rider Name";
                if (activeRidersDataGridView.Columns["ContactNumber"] != null)
                    activeRidersDataGridView.Columns["ContactNumber"].HeaderText = "Contact";
                if (activeRidersDataGridView.Columns["LicenseNumber"] != null)
                    activeRidersDataGridView.Columns["LicenseNumber"].HeaderText = "License";
                if (activeRidersDataGridView.Columns["BikeStatus"] != null)
                    activeRidersDataGridView.Columns["BikeStatus"].HeaderText = "Bike Status";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading active riders: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void showActiveButton_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT ba.AssignmentID, ba.VehicleRegistrationNumber, 
                               mb.Brand + ' ' + mb.Model as BikeDetails,
                               r.FirstName + ' ' + r.LastName as RiderName,
                               ba.AssignedDate, ba.StartMeterReading,
                               'Active' as Status
                               FROM BikeAssignments ba
                               INNER JOIN MotorBikes mb ON ba.VehicleRegistrationNumber = mb.VehicleRegistrationNumber
                               INNER JOIN Riders r ON ba.RiderEmployeeNumber = r.EmployeeNumber
                               WHERE ba.ReturnedDate IS NULL
                               ORDER BY ba.AssignedDate DESC";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                assignmentsDataGridView.DataSource = dt;
                
                MessageBox.Show($"Showing {dt.Rows.Count} active assignments.", "Active Assignments", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading active assignments: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void showCompletedButton_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT ba.AssignmentID, ba.VehicleRegistrationNumber, 
                               mb.Brand + ' ' + mb.Model as BikeDetails,
                               r.FirstName + ' ' + r.LastName as RiderName,
                               ba.AssignedDate, ba.ReturnedDate, ba.StartMeterReading, ba.EndMeterReading,
                               (ba.EndMeterReading - ba.StartMeterReading) as TotalKM,
                               'Completed' as Status
                               FROM BikeAssignments ba
                               INNER JOIN MotorBikes mb ON ba.VehicleRegistrationNumber = mb.VehicleRegistrationNumber
                               INNER JOIN Riders r ON ba.RiderEmployeeNumber = r.EmployeeNumber
                               WHERE ba.ReturnedDate IS NOT NULL
                               ORDER BY ba.ReturnedDate DESC";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                assignmentsDataGridView.DataSource = dt;
                
                // Format new column
                if (assignmentsDataGridView.Columns["TotalKM"] != null)
                    assignmentsDataGridView.Columns["TotalKM"].HeaderText = "Total KM";
                
                MessageBox.Show($"Showing {dt.Rows.Count} completed assignments.", "Completed Assignments", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading completed assignments: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void generateReportButton_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT 
                               r.FirstName + ' ' + r.LastName as RiderName,
                               COUNT(*) as TotalAssignments,
                               SUM(CASE WHEN ba.ReturnedDate IS NULL THEN 1 ELSE 0 END) as ActiveAssignments,
                               SUM(CASE WHEN ba.ReturnedDate IS NOT NULL THEN 1 ELSE 0 END) as CompletedAssignments,
                               ISNULL(SUM(ba.EndMeterReading - ba.StartMeterReading), 0) as TotalKilometers
                               FROM Riders r
                               LEFT JOIN BikeAssignments ba ON r.EmployeeNumber = ba.RiderEmployeeNumber
                               WHERE r.IsActive = 1
                               GROUP BY r.EmployeeNumber, r.FirstName, r.LastName
                               ORDER BY TotalAssignments DESC";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                assignmentsDataGridView.DataSource = dt;
                
                // Format columns
                if (assignmentsDataGridView.Columns["RiderName"] != null)
                    assignmentsDataGridView.Columns["RiderName"].HeaderText = "Rider Name";
                if (assignmentsDataGridView.Columns["TotalAssignments"] != null)
                    assignmentsDataGridView.Columns["TotalAssignments"].HeaderText = "Total Assignments";
                if (assignmentsDataGridView.Columns["ActiveAssignments"] != null)
                    assignmentsDataGridView.Columns["ActiveAssignments"].HeaderText = "Active";
                if (assignmentsDataGridView.Columns["CompletedAssignments"] != null)
                    assignmentsDataGridView.Columns["CompletedAssignments"].HeaderText = "Completed";
                if (assignmentsDataGridView.Columns["TotalKilometers"] != null)
                    assignmentsDataGridView.Columns["TotalKilometers"].HeaderText = "Total KM";
                
                MessageBox.Show("Rider assignment summary report generated!", "Report Generated", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message, "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            LoadAssignments();
            LoadAvailableBikes();
            LoadActiveRiders();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Designer components
        private System.ComponentModel.IContainer components = null;
        private DataGridView assignmentsDataGridView;
        private DataGridView availableBikesDataGridView;
        private DataGridView activeRidersDataGridView;
        private Button showActiveButton;
        private Button showCompletedButton;
        private Button generateReportButton;
        private Button refreshButton;
        private Button closeButton;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Basic form setup
            this.Text = "Bike Assignments Management & Reports";
            this.Size = new Size(1400, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(236, 240, 241);

            // Top Panel
            Panel topPanel = new Panel();
            topPanel.BackColor = Color.FromArgb(41, 128, 185);
            topPanel.Dock = DockStyle.Top;
            topPanel.Size = new Size(1400, 60);

            Label titleLabel = new Label();
            titleLabel.Text = "Bike Assignments Management & Reports";
            titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(20, 15);
            titleLabel.AutoSize = true;
            topPanel.Controls.Add(titleLabel);

            // Main assignments grid
            Label assignmentsLabel = new Label();
            assignmentsLabel.Text = "All Bike Assignments:";
            assignmentsLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            assignmentsLabel.Location = new Point(20, 80);
            assignmentsLabel.AutoSize = true;

            this.assignmentsDataGridView = new DataGridView();
            this.assignmentsDataGridView.Location = new Point(20, 105);
            this.assignmentsDataGridView.Size = new Size(1350, 300);
            this.assignmentsDataGridView.BackgroundColor = Color.White;
            this.assignmentsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.assignmentsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.assignmentsDataGridView.AllowUserToAddRows = false;
            this.assignmentsDataGridView.ReadOnly = true;

            // Available bikes grid
            Label availableBikesLabel = new Label();
            availableBikesLabel.Text = "Available Bikes:";
            availableBikesLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            availableBikesLabel.Location = new Point(20, 420);
            availableBikesLabel.AutoSize = true;

            this.availableBikesDataGridView = new DataGridView();
            this.availableBikesDataGridView.Location = new Point(20, 445);
            this.availableBikesDataGridView.Size = new Size(450, 200);
            this.availableBikesDataGridView.BackgroundColor = Color.White;
            this.availableBikesDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.availableBikesDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.availableBikesDataGridView.AllowUserToAddRows = false;
            this.availableBikesDataGridView.ReadOnly = true;

            // Active riders grid
            Label activeRidersLabel = new Label();
            activeRidersLabel.Text = "Active Riders Status:";
            activeRidersLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            activeRidersLabel.Location = new Point(490, 420);
            activeRidersLabel.AutoSize = true;

            this.activeRidersDataGridView = new DataGridView();
            this.activeRidersDataGridView.Location = new Point(490, 445);
            this.activeRidersDataGridView.Size = new Size(600, 200);
            this.activeRidersDataGridView.BackgroundColor = Color.White;
            this.activeRidersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.activeRidersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.activeRidersDataGridView.AllowUserToAddRows = false;
            this.activeRidersDataGridView.ReadOnly = true;

            // Control buttons
            this.showActiveButton = CreateButton("Show Active", 1110, 445, Color.FromArgb(39, 174, 96));
            this.showActiveButton.Click += new EventHandler(this.showActiveButton_Click);

            this.showCompletedButton = CreateButton("Show Completed", 1110, 485, Color.FromArgb(52, 152, 219));
            this.showCompletedButton.Click += new EventHandler(this.showCompletedButton_Click);

            this.generateReportButton = CreateButton("Generate Report", 1110, 525, Color.FromArgb(155, 89, 182));
            this.generateReportButton.Click += new EventHandler(this.generateReportButton_Click);

            this.refreshButton = CreateButton("Refresh All", 1110, 565, Color.FromArgb(149, 165, 166));
            this.refreshButton.Click += new EventHandler(this.refreshButton_Click);

            this.closeButton = CreateButton("Close", 1110, 605, Color.FromArgb(127, 140, 141));
            this.closeButton.Click += new EventHandler(this.closeButton_Click);

            // Add all controls
            this.Controls.AddRange(new Control[] {
                topPanel, assignmentsLabel, this.assignmentsDataGridView,
                availableBikesLabel, this.availableBikesDataGridView,
                activeRidersLabel, this.activeRidersDataGridView,
                this.showActiveButton, this.showCompletedButton, this.generateReportButton,
                this.refreshButton, this.closeButton
            });
            
            this.ResumeLayout(false);
        }

        private Button CreateButton(string text, int x, int y, Color color)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(120, 30);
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
    }
}