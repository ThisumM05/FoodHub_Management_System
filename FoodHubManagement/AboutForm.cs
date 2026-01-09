using System;
using System.Drawing;
using System.Windows.Forms;

namespace FoodHubManagement
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form properties
            this.Text = "About FoodHub Management";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "FoodHub Management System";
            titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(41, 128, 185);
            titleLabel.Location = new Point(50, 30);
            titleLabel.Size = new Size(400, 35);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;

            // Version Label
            Label versionLabel = new Label();
            versionLabel.Text = "Version 1.0.0";
            versionLabel.Font = new Font("Segoe UI", 12F);
            versionLabel.Location = new Point(50, 80);
            versionLabel.Size = new Size(400, 25);
            versionLabel.TextAlign = ContentAlignment.MiddleCenter;

            // Description Label
            Label descLabel = new Label();
            descLabel.Text = "A comprehensive food delivery management system\nfor FoodHub Company operations in Sri Lanka.";
            descLabel.Font = new Font("Segoe UI", 10F);
            descLabel.Location = new Point(50, 120);
            descLabel.Size = new Size(400, 50);
            descLabel.TextAlign = ContentAlignment.MiddleCenter;

            // Features Label
            Label featuresLabel = new Label();
            featuresLabel.Text = "Features:\n• Customer Management\n• Food Items Management\n• Orders Processing\n• Delivery Management\n• Reporting System";
            featuresLabel.Font = new Font("Segoe UI", 9F);
            featuresLabel.Location = new Point(50, 180);
            featuresLabel.Size = new Size(400, 120);
            featuresLabel.TextAlign = ContentAlignment.MiddleLeft;

            // OK Button
            Button okButton = new Button();
            okButton.Text = "OK";
            okButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            okButton.BackColor = Color.FromArgb(52, 152, 219);
            okButton.ForeColor = Color.White;
            okButton.FlatStyle = FlatStyle.Flat;
            okButton.FlatAppearance.BorderSize = 0;
            okButton.Location = new Point(200, 320);
            okButton.Size = new Size(100, 30);
            okButton.Click += (s, e) => this.Close();

            // Add controls
            this.Controls.Add(titleLabel);
            this.Controls.Add(versionLabel);
            this.Controls.Add(descLabel);
            this.Controls.Add(featuresLabel);
            this.Controls.Add(okButton);

            this.ResumeLayout(false);
        }
    }
}