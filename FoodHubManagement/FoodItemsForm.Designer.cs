using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace FoodHubManagement
{
    partial class FoodItemsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel topPanel;
        private Panel formPanel;
        private Panel buttonPanel;
        private Label titleLabel;
        private DataGridView foodItemsDataGridView;
        private GroupBox foodItemDetailsGroupBox;
        private Label itemNameLabel;
        private Label categoryLabel;
        private Label priceLabel;
        private Label isActiveLabel;
        private TextBox itemNameTextBox;
        private ComboBox categoryComboBox;
        private NumericUpDown priceNumericUpDown;
        private CheckBox isActiveCheckBox;
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;
        private Button clearButton;
        private Button refreshButton;
        private Button closeButton;
        private TextBox searchTextBox;
        private Label searchLabel;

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
            this.formPanel = new Panel();
            this.buttonPanel = new Panel();
            this.titleLabel = new Label();
            this.foodItemsDataGridView = new DataGridView();
            this.foodItemDetailsGroupBox = new GroupBox();
            this.itemNameLabel = new Label();
            this.categoryLabel = new Label();
            this.priceLabel = new Label();
            this.isActiveLabel = new Label();
            this.itemNameTextBox = new TextBox();
            this.categoryComboBox = new ComboBox();
            this.priceNumericUpDown = new NumericUpDown();
            this.isActiveCheckBox = new CheckBox();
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
            this.foodItemDetailsGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.foodItemsDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.priceNumericUpDown)).BeginInit();
            this.SuspendLayout();

            // topPanel
            this.topPanel.BackColor = Color.FromArgb(41, 128, 185);
            this.topPanel.Controls.Add(this.titleLabel);
            this.topPanel.Dock = DockStyle.Top;
            this.topPanel.Location = new Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Size = new Size(1000, 60);
            this.topPanel.TabIndex = 0;

            // titleLabel
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.White;
            this.titleLabel.Location = new Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new Size(260, 32);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Food Items Management";

            // formPanel
            this.formPanel.BackColor = Color.FromArgb(236, 240, 241);
            this.formPanel.Controls.Add(this.foodItemsDataGridView);
            this.formPanel.Controls.Add(this.foodItemDetailsGroupBox);
            this.formPanel.Controls.Add(this.searchLabel);
            this.formPanel.Controls.Add(this.searchTextBox);
            this.formPanel.Dock = DockStyle.Fill;
            this.formPanel.Location = new Point(0, 60);
            this.formPanel.Name = "formPanel";
            this.formPanel.Size = new Size(1000, 540);
            this.formPanel.TabIndex = 1;

            // searchLabel
            this.searchLabel.AutoSize = true;
            this.searchLabel.Font = new Font("Segoe UI", 10F);
            this.searchLabel.Location = new Point(20, 20);
            this.searchLabel.Name = "searchLabel";
            this.searchLabel.Size = new Size(55, 19);
            this.searchLabel.TabIndex = 0;
            this.searchLabel.Text = "Search:";

            // searchTextBox
            this.searchTextBox.Font = new Font("Segoe UI", 10F);
            this.searchTextBox.Location = new Point(80, 17);
            this.searchTextBox.Name = "searchTextBox";
            this.searchTextBox.Size = new Size(200, 25);
            this.searchTextBox.TabIndex = 1;
            this.searchTextBox.TextChanged += new EventHandler(this.searchTextBox_TextChanged);

            // foodItemsDataGridView
            this.foodItemsDataGridView.AllowUserToAddRows = false;
            this.foodItemsDataGridView.AllowUserToDeleteRows = false;
            this.foodItemsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.foodItemsDataGridView.BackgroundColor = Color.White;
            this.foodItemsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.foodItemsDataGridView.Location = new Point(20, 55);
            this.foodItemsDataGridView.Name = "foodItemsDataGridView";
            this.foodItemsDataGridView.ReadOnly = true;
            this.foodItemsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.foodItemsDataGridView.Size = new Size(650, 470);
            this.foodItemsDataGridView.TabIndex = 2;
            this.foodItemsDataGridView.SelectionChanged += new EventHandler(this.foodItemsDataGridView_SelectionChanged);

            // foodItemDetailsGroupBox
            this.foodItemDetailsGroupBox.BackColor = Color.White;
            this.foodItemDetailsGroupBox.Controls.Add(this.isActiveCheckBox);
            this.foodItemDetailsGroupBox.Controls.Add(this.priceNumericUpDown);
            this.foodItemDetailsGroupBox.Controls.Add(this.priceLabel);
            this.foodItemDetailsGroupBox.Controls.Add(this.categoryComboBox);
            this.foodItemDetailsGroupBox.Controls.Add(this.categoryLabel);
            this.foodItemDetailsGroupBox.Controls.Add(this.itemNameTextBox);
            this.foodItemDetailsGroupBox.Controls.Add(this.itemNameLabel);
            this.foodItemDetailsGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.foodItemDetailsGroupBox.Location = new Point(690, 55);
            this.foodItemDetailsGroupBox.Name = "foodItemDetailsGroupBox";
            this.foodItemDetailsGroupBox.Size = new Size(290, 280);
            this.foodItemDetailsGroupBox.TabIndex = 3;
            this.foodItemDetailsGroupBox.TabStop = false;
            this.foodItemDetailsGroupBox.Text = "Food Item Details";

            // Form fields
            int labelLeft = 15;
            int textBoxLeft = 15;
            int fieldTop = 30;
            int fieldSpacing = 55;

            // itemNameLabel
            this.itemNameLabel.AutoSize = true;
            this.itemNameLabel.Font = new Font("Segoe UI", 9F);
            this.itemNameLabel.Location = new Point(labelLeft, fieldTop);
            this.itemNameLabel.Name = "itemNameLabel";
            this.itemNameLabel.Size = new Size(77, 15);
            this.itemNameLabel.TabIndex = 0;
            this.itemNameLabel.Text = "Item Name:";

            // itemNameTextBox
            this.itemNameTextBox.Font = new Font("Segoe UI", 9F);
            this.itemNameTextBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.itemNameTextBox.Name = "itemNameTextBox";
            this.itemNameTextBox.Size = new Size(260, 23);
            this.itemNameTextBox.TabIndex = 1;

            // categoryLabel
            fieldTop += fieldSpacing;
            this.categoryLabel.AutoSize = true;
            this.categoryLabel.Font = new Font("Segoe UI", 9F);
            this.categoryLabel.Location = new Point(labelLeft, fieldTop);
            this.categoryLabel.Name = "categoryLabel";
            this.categoryLabel.Size = new Size(62, 15);
            this.categoryLabel.TabIndex = 2;
            this.categoryLabel.Text = "Category:";

            // categoryComboBox
            this.categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.categoryComboBox.Font = new Font("Segoe UI", 9F);
            this.categoryComboBox.FormattingEnabled = true;
            this.categoryComboBox.Items.AddRange(new object[] {
                "Burgers", "Pizza", "Seafood", "Rice", "Sandwiches", 
                "Beverages", "Sides", "Chicken", "Pasta", "Desserts"
            });
            this.categoryComboBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.categoryComboBox.Name = "categoryComboBox";
            this.categoryComboBox.Size = new Size(260, 23);
            this.categoryComboBox.TabIndex = 3;

            // priceLabel
            fieldTop += fieldSpacing;
            this.priceLabel.AutoSize = true;
            this.priceLabel.Font = new Font("Segoe UI", 9F);
            this.priceLabel.Location = new Point(labelLeft, fieldTop);
            this.priceLabel.Name = "priceLabel";
            this.priceLabel.Size = new Size(36, 15);
            this.priceLabel.TabIndex = 4;
            this.priceLabel.Text = "Price:";

            // priceNumericUpDown
            this.priceNumericUpDown.DecimalPlaces = 2;
            this.priceNumericUpDown.Font = new Font("Segoe UI", 9F);
            this.priceNumericUpDown.Location = new Point(textBoxLeft, fieldTop + 20);
            this.priceNumericUpDown.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.priceNumericUpDown.Name = "priceNumericUpDown";
            this.priceNumericUpDown.Size = new Size(260, 23);
            this.priceNumericUpDown.TabIndex = 5;

            // isActiveCheckBox
            fieldTop += fieldSpacing;
            this.isActiveCheckBox.AutoSize = true;
            this.isActiveCheckBox.Checked = true;
            this.isActiveCheckBox.CheckState = CheckState.Checked;
            this.isActiveCheckBox.Font = new Font("Segoe UI", 9F);
            this.isActiveCheckBox.Location = new Point(labelLeft, fieldTop);
            this.isActiveCheckBox.Name = "isActiveCheckBox";
            this.isActiveCheckBox.Size = new Size(61, 19);
            this.isActiveCheckBox.TabIndex = 6;
            this.isActiveCheckBox.Text = "Active";
            this.isActiveCheckBox.UseVisualStyleBackColor = true;

            // buttonPanel
            this.buttonPanel.BackColor = Color.FromArgb(236, 240, 241);
            this.buttonPanel.Controls.Add(this.closeButton);
            this.buttonPanel.Controls.Add(this.refreshButton);
            this.buttonPanel.Controls.Add(this.clearButton);
            this.buttonPanel.Controls.Add(this.deleteButton);
            this.buttonPanel.Controls.Add(this.updateButton);
            this.buttonPanel.Controls.Add(this.addButton);
            this.buttonPanel.Dock = DockStyle.Bottom;
            this.buttonPanel.Location = new Point(0, 600);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Size = new Size(1000, 60);
            this.buttonPanel.TabIndex = 2;

            // Buttons
            int buttonLeft = 20;
            int buttonTop = 15;
            int buttonWidth = 100;
            int buttonHeight = 30;
            int buttonSpacing = 120;

            // addButton
            this.addButton.BackColor = Color.FromArgb(39, 174, 96);
            this.addButton.FlatAppearance.BorderSize = 0;
            this.addButton.FlatStyle = FlatStyle.Flat;
            this.addButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.addButton.ForeColor = Color.White;
            this.addButton.Location = new Point(buttonLeft, buttonTop);
            this.addButton.Name = "addButton";
            this.addButton.Size = new Size(buttonWidth, buttonHeight);
            this.addButton.TabIndex = 0;
            this.addButton.Text = "Add";
            this.addButton.UseVisualStyleBackColor = false;
            this.addButton.Click += new EventHandler(this.addButton_Click);

            // updateButton
            buttonLeft += buttonSpacing;
            this.updateButton.BackColor = Color.FromArgb(52, 152, 219);
            this.updateButton.FlatAppearance.BorderSize = 0;
            this.updateButton.FlatStyle = FlatStyle.Flat;
            this.updateButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.updateButton.ForeColor = Color.White;
            this.updateButton.Location = new Point(buttonLeft, buttonTop);
            this.updateButton.Name = "updateButton";
            this.updateButton.Size = new Size(buttonWidth, buttonHeight);
            this.updateButton.TabIndex = 1;
            this.updateButton.Text = "Update";
            this.updateButton.UseVisualStyleBackColor = false;
            this.updateButton.Click += new EventHandler(this.updateButton_Click);

            // deleteButton
            buttonLeft += buttonSpacing;
            this.deleteButton.BackColor = Color.FromArgb(231, 76, 60);
            this.deleteButton.FlatAppearance.BorderSize = 0;
            this.deleteButton.FlatStyle = FlatStyle.Flat;
            this.deleteButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.deleteButton.ForeColor = Color.White;
            this.deleteButton.Location = new Point(buttonLeft, buttonTop);
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new Size(buttonWidth, buttonHeight);
            this.deleteButton.TabIndex = 2;
            this.deleteButton.Text = "Delete";
            this.deleteButton.UseVisualStyleBackColor = false;
            this.deleteButton.Click += new EventHandler(this.deleteButton_Click);

            // clearButton
            buttonLeft += buttonSpacing;
            this.clearButton.BackColor = Color.FromArgb(149, 165, 166);
            this.clearButton.FlatAppearance.BorderSize = 0;
            this.clearButton.FlatStyle = FlatStyle.Flat;
            this.clearButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.clearButton.ForeColor = Color.White;
            this.clearButton.Location = new Point(buttonLeft, buttonTop);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new Size(buttonWidth, buttonHeight);
            this.clearButton.TabIndex = 3;
            this.clearButton.Text = "Clear";
            this.clearButton.UseVisualStyleBackColor = false;
            this.clearButton.Click += new EventHandler(this.clearButton_Click);

            // refreshButton
            buttonLeft += buttonSpacing;
            this.refreshButton.BackColor = Color.FromArgb(155, 89, 182);
            this.refreshButton.FlatAppearance.BorderSize = 0;
            this.refreshButton.FlatStyle = FlatStyle.Flat;
            this.refreshButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.refreshButton.ForeColor = Color.White;
            this.refreshButton.Location = new Point(buttonLeft, buttonTop);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new Size(buttonWidth, buttonHeight);
            this.refreshButton.TabIndex = 4;
            this.refreshButton.Text = "Refresh";
            this.refreshButton.UseVisualStyleBackColor = false;
            this.refreshButton.Click += new EventHandler(this.refreshButton_Click);

            // closeButton
            buttonLeft += buttonSpacing;
            this.closeButton.BackColor = Color.FromArgb(127, 140, 141);
            this.closeButton.FlatAppearance.BorderSize = 0;
            this.closeButton.FlatStyle = FlatStyle.Flat;
            this.closeButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.closeButton.ForeColor = Color.White;
            this.closeButton.Location = new Point(buttonLeft, buttonTop);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new Size(buttonWidth, buttonHeight);
            this.closeButton.TabIndex = 5;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = false;
            this.closeButton.Click += new EventHandler(this.closeButton_Click);

            // FoodItemsForm
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 660);
            this.Controls.Add(this.formPanel);
            this.Controls.Add(this.buttonPanel);
            this.Controls.Add(this.topPanel);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FoodItemsForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Food Items Management";
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.formPanel.ResumeLayout(false);
            this.formPanel.PerformLayout();
            this.buttonPanel.ResumeLayout(false);
            this.foodItemDetailsGroupBox.ResumeLayout(false);
            this.foodItemDetailsGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.foodItemsDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.priceNumericUpDown)).EndInit();
            this.ResumeLayout(false);
        }
    }
}