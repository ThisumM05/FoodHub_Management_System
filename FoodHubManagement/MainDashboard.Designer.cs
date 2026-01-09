using System;
using System.Drawing;
using System.Windows.Forms;

namespace FoodHubManagement
{
    partial class MainDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private Panel topPanel;
        private Panel sidePanel;
        private Panel contentPanel;
        private Label titleLabel;
        private Button customersButton;
        private Button foodItemsButton;
        private Button ordersButton;
        private Button ridersButton;
        private Button motorBikesButton;
        private Button ingredientsButton;
        private Button reportsButton;
        private Button bikeAssignmentsButton;
        private Button logoutButton;
        private Label welcomeLabel;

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
            this.topPanel = new Panel();
            this.sidePanel = new Panel();
            this.contentPanel = new Panel();
            this.titleLabel = new Label();
            this.welcomeLabel = new Label();
            this.customersButton = new Button();
            this.foodItemsButton = new Button();
            this.ordersButton = new Button();
            this.ridersButton = new Button();
            this.motorBikesButton = new Button();
            this.ingredientsButton = new Button();
            this.reportsButton = new Button();
            this.bikeAssignmentsButton = new Button();
            this.logoutButton = new Button();
            this.topPanel.SuspendLayout();
            this.sidePanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.SuspendLayout();

            // topPanel
            this.topPanel.BackColor = Color.FromArgb(41, 128, 185);
            this.topPanel.Controls.Add(this.titleLabel);
            this.topPanel.Dock = DockStyle.Top;
            this.topPanel.Location = new Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Size = new Size(1200, 60);
            this.topPanel.TabIndex = 0;

            // titleLabel
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.White;
            this.titleLabel.Location = new Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new Size(350, 32);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "FoodHub Management System";

            // sidePanel
            this.sidePanel.BackColor = Color.FromArgb(52, 73, 94);
            this.sidePanel.Controls.Add(this.logoutButton);
            this.sidePanel.Controls.Add(this.bikeAssignmentsButton);
            this.sidePanel.Controls.Add(this.reportsButton);
            this.sidePanel.Controls.Add(this.ingredientsButton);
            this.sidePanel.Controls.Add(this.motorBikesButton);
            this.sidePanel.Controls.Add(this.ridersButton);
            this.sidePanel.Controls.Add(this.ordersButton);
            this.sidePanel.Controls.Add(this.foodItemsButton);
            this.sidePanel.Controls.Add(this.customersButton);
            this.sidePanel.Dock = DockStyle.Left;
            this.sidePanel.Location = new Point(0, 60);
            this.sidePanel.Name = "sidePanel";
            this.sidePanel.Size = new Size(250, 740);
            this.sidePanel.TabIndex = 1;

            // contentPanel
            this.contentPanel.BackColor = Color.FromArgb(236, 240, 241);
            this.contentPanel.Controls.Add(this.welcomeLabel);
            this.contentPanel.Dock = DockStyle.Fill;
            this.contentPanel.Location = new Point(250, 60);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new Size(950, 740);
            this.contentPanel.TabIndex = 2;

            // welcomeLabel
            this.welcomeLabel.AutoSize = true;
            this.welcomeLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            this.welcomeLabel.ForeColor = Color.FromArgb(52, 73, 94);
            this.welcomeLabel.Location = new Point(200, 300);
            this.welcomeLabel.Name = "welcomeLabel";
            this.welcomeLabel.Size = new Size(550, 45);
            this.welcomeLabel.TabIndex = 0;
            this.welcomeLabel.Text = "Welcome to FoodHub Management";

            // Menu Buttons
            int buttonTop = 20;
            int buttonHeight = 50;
            int buttonSpacing = 60;

            // customersButton
            this.customersButton.BackColor = Color.FromArgb(22, 160, 133);
            this.customersButton.FlatAppearance.BorderSize = 0;
            this.customersButton.FlatStyle = FlatStyle.Flat;
            this.customersButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.customersButton.ForeColor = Color.White;
            this.customersButton.Location = new Point(20, buttonTop);
            this.customersButton.Name = "customersButton";
            this.customersButton.Size = new Size(210, buttonHeight);
            this.customersButton.TabIndex = 0;
            this.customersButton.Text = "Customers";
            this.customersButton.UseVisualStyleBackColor = false;
            this.customersButton.Click += new EventHandler(this.customersButton_Click);

            // foodItemsButton
            buttonTop += buttonSpacing;
            this.foodItemsButton.BackColor = Color.FromArgb(22, 160, 133);
            this.foodItemsButton.FlatAppearance.BorderSize = 0;
            this.foodItemsButton.FlatStyle = FlatStyle.Flat;
            this.foodItemsButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.foodItemsButton.ForeColor = Color.White;
            this.foodItemsButton.Location = new Point(20, buttonTop);
            this.foodItemsButton.Name = "foodItemsButton";
            this.foodItemsButton.Size = new Size(210, buttonHeight);
            this.foodItemsButton.TabIndex = 1;
            this.foodItemsButton.Text = "Food Items";
            this.foodItemsButton.UseVisualStyleBackColor = false;
            this.foodItemsButton.Click += new EventHandler(this.foodItemsButton_Click);

            // ordersButton
            buttonTop += buttonSpacing;
            this.ordersButton.BackColor = Color.FromArgb(22, 160, 133);
            this.ordersButton.FlatAppearance.BorderSize = 0;
            this.ordersButton.FlatStyle = FlatStyle.Flat;
            this.ordersButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.ordersButton.ForeColor = Color.White;
            this.ordersButton.Location = new Point(20, buttonTop);
            this.ordersButton.Name = "ordersButton";
            this.ordersButton.Size = new Size(210, buttonHeight);
            this.ordersButton.TabIndex = 2;
            this.ordersButton.Text = "Orders";
            this.ordersButton.UseVisualStyleBackColor = false;
            this.ordersButton.Click += new EventHandler(this.ordersButton_Click);

            // ridersButton
            buttonTop += buttonSpacing;
            this.ridersButton.BackColor = Color.FromArgb(22, 160, 133);
            this.ridersButton.FlatAppearance.BorderSize = 0;
            this.ridersButton.FlatStyle = FlatStyle.Flat;
            this.ridersButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.ridersButton.ForeColor = Color.White;
            this.ridersButton.Location = new Point(20, buttonTop);
            this.ridersButton.Name = "ridersButton";
            this.ridersButton.Size = new Size(210, buttonHeight);
            this.ridersButton.TabIndex = 3;
            this.ridersButton.Text = "Riders";
            this.ridersButton.UseVisualStyleBackColor = false;
            this.ridersButton.Click += new EventHandler(this.ridersButton_Click);

            // motorBikesButton
            buttonTop += buttonSpacing;
            this.motorBikesButton.BackColor = Color.FromArgb(22, 160, 133);
            this.motorBikesButton.FlatAppearance.BorderSize = 0;
            this.motorBikesButton.FlatStyle = FlatStyle.Flat;
            this.motorBikesButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.motorBikesButton.ForeColor = Color.White;
            this.motorBikesButton.Location = new Point(20, buttonTop);
            this.motorBikesButton.Name = "motorBikesButton";
            this.motorBikesButton.Size = new Size(210, buttonHeight);
            this.motorBikesButton.TabIndex = 4;
            this.motorBikesButton.Text = "Motor Bikes";
            this.motorBikesButton.UseVisualStyleBackColor = false;
            this.motorBikesButton.Click += new EventHandler(this.motorBikesButton_Click);

            // ingredientsButton
            buttonTop += buttonSpacing;
            this.ingredientsButton.BackColor = Color.FromArgb(22, 160, 133);
            this.ingredientsButton.FlatAppearance.BorderSize = 0;
            this.ingredientsButton.FlatStyle = FlatStyle.Flat;
            this.ingredientsButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.ingredientsButton.ForeColor = Color.White;
            this.ingredientsButton.Location = new Point(20, buttonTop);
            this.ingredientsButton.Name = "ingredientsButton";
            this.ingredientsButton.Size = new Size(210, buttonHeight);
            this.ingredientsButton.TabIndex = 5;
            this.ingredientsButton.Text = "Ingredients";
            this.ingredientsButton.UseVisualStyleBackColor = false;
            this.ingredientsButton.Click += new EventHandler(this.ingredientsButton_Click);

            // bikeAssignmentsButton
            buttonTop += buttonSpacing;
            this.bikeAssignmentsButton.BackColor = Color.FromArgb(22, 160, 133);
            this.bikeAssignmentsButton.FlatAppearance.BorderSize = 0;
            this.bikeAssignmentsButton.FlatStyle = FlatStyle.Flat;
            this.bikeAssignmentsButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.bikeAssignmentsButton.ForeColor = Color.White;
            this.bikeAssignmentsButton.Location = new Point(20, buttonTop);
            this.bikeAssignmentsButton.Name = "bikeAssignmentsButton";
            this.bikeAssignmentsButton.Size = new Size(210, buttonHeight);
            this.bikeAssignmentsButton.TabIndex = 6;
            this.bikeAssignmentsButton.Text = "Bike Assignments";
            this.bikeAssignmentsButton.UseVisualStyleBackColor = false;
            this.bikeAssignmentsButton.Click += new EventHandler(this.bikeAssignmentsButton_Click);

            // reportsButton
            buttonTop += buttonSpacing;
            this.reportsButton.BackColor = Color.FromArgb(22, 160, 133);
            this.reportsButton.FlatAppearance.BorderSize = 0;
            this.reportsButton.FlatStyle = FlatStyle.Flat;
            this.reportsButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.reportsButton.ForeColor = Color.White;
            this.reportsButton.Location = new Point(20, buttonTop);
            this.reportsButton.Name = "reportsButton";
            this.reportsButton.Size = new Size(210, buttonHeight);
            this.reportsButton.TabIndex = 7;
            this.reportsButton.Text = "Reports";
            this.reportsButton.UseVisualStyleBackColor = false;
            this.reportsButton.Click += new EventHandler(this.reportsButton_Click);

            // logoutButton
            this.logoutButton.BackColor = Color.FromArgb(231, 76, 60);
            this.logoutButton.FlatAppearance.BorderSize = 0;
            this.logoutButton.FlatStyle = FlatStyle.Flat;
            this.logoutButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.logoutButton.ForeColor = Color.White;
            this.logoutButton.Location = new Point(20, 620);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Size = new Size(210, buttonHeight);
            this.logoutButton.TabIndex = 8;
            this.logoutButton.Text = "Logout";
            this.logoutButton.UseVisualStyleBackColor = false;
            this.logoutButton.Click += new EventHandler(this.logoutButton_Click);

            // MainDashboard
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1200, 800);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.sidePanel);
            this.Controls.Add(this.topPanel);
            this.Name = "MainDashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "FoodHub Management - Dashboard";
            this.WindowState = FormWindowState.Maximized;
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.sidePanel.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.contentPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}