using System;
using System.Drawing;
using System.Windows.Forms;

namespace FoodHubManagement
{
    partial class OrdersForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel topPanel;
        private Panel formPanel;
        private Panel buttonPanel;
        private Label titleLabel;
        private DataGridView ordersDataGridView;
        private DataGridView orderItemsDataGridView;
        private GroupBox orderDetailsGroupBox;
        private GroupBox orderItemsGroupBox;
        private Label customerLabel;
        private Label orderDateLabel;
        private Label orderTimeLabel;
        private Label statusLabel;
        private Label paymentLabel;
        private Label amountLabel;
        private Label riderLabel;
        private Label foodItemLabel;
        private Label quantityLabel;
        private ComboBox customerComboBox;
        private DateTimePicker orderDatePicker;
        private DateTimePicker orderTimePicker;
        private ComboBox statusComboBox;
        private ComboBox paymentComboBox;
        private NumericUpDown amountNumericUpDown;
        private ComboBox riderComboBox;
        private ListBox foodItemsListBox;
        private NumericUpDown quantityNumericUpDown;
        private Button addItemButton;
        private Button removeItemButton;
        private Button addButton;
        private Button updateButton;
        private Button deleteButton;
        private Button clearButton;
        private Button refreshButton;
        private Button closeButton;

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
            this.ordersDataGridView = new DataGridView();
            this.orderItemsDataGridView = new DataGridView();
            this.orderDetailsGroupBox = new GroupBox();
            this.orderItemsGroupBox = new GroupBox();
            this.customerLabel = new Label();
            this.orderDateLabel = new Label();
            this.orderTimeLabel = new Label();
            this.statusLabel = new Label();
            this.paymentLabel = new Label();
            this.amountLabel = new Label();
            this.riderLabel = new Label();
            this.foodItemLabel = new Label();
            this.quantityLabel = new Label();
            this.customerComboBox = new ComboBox();
            this.orderDatePicker = new DateTimePicker();
            this.orderTimePicker = new DateTimePicker();
            this.statusComboBox = new ComboBox();
            this.paymentComboBox = new ComboBox();
            this.amountNumericUpDown = new NumericUpDown();
            this.riderComboBox = new ComboBox();
            this.foodItemsListBox = new ListBox();
            this.quantityNumericUpDown = new NumericUpDown();
            this.addItemButton = new Button();
            this.removeItemButton = new Button();
            this.addButton = new Button();
            this.updateButton = new Button();
            this.deleteButton = new Button();
            this.clearButton = new Button();
            this.refreshButton = new Button();
            this.closeButton = new Button();
            
            this.topPanel.SuspendLayout();
            this.formPanel.SuspendLayout();
            this.buttonPanel.SuspendLayout();
            this.orderDetailsGroupBox.SuspendLayout();
            this.orderItemsGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ordersDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderItemsDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.amountNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.quantityNumericUpDown)).BeginInit();
            this.SuspendLayout();

            // topPanel
            this.topPanel.BackColor = Color.FromArgb(41, 128, 185);
            this.topPanel.Controls.Add(this.titleLabel);
            this.topPanel.Dock = DockStyle.Top;
            this.topPanel.Location = new Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Size = new Size(1400, 60);
            this.topPanel.TabIndex = 0;

            // titleLabel
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.White;
            this.titleLabel.Location = new Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new Size(300, 32);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Orders Management";

            // formPanel
            this.formPanel.BackColor = Color.FromArgb(236, 240, 241);
            this.formPanel.Controls.Add(this.ordersDataGridView);
            this.formPanel.Controls.Add(this.orderItemsDataGridView);
            this.formPanel.Controls.Add(this.orderDetailsGroupBox);
            this.formPanel.Controls.Add(this.orderItemsGroupBox);
            this.formPanel.Dock = DockStyle.Fill;
            this.formPanel.Location = new Point(0, 60);
            this.formPanel.Name = "formPanel";
            this.formPanel.Size = new Size(1400, 600);
            this.formPanel.TabIndex = 1;

            // ordersDataGridView
            this.ordersDataGridView.AllowUserToAddRows = false;
            this.ordersDataGridView.AllowUserToDeleteRows = false;
            this.ordersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.ordersDataGridView.BackgroundColor = Color.White;
            this.ordersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ordersDataGridView.Location = new Point(20, 20);
            this.ordersDataGridView.Name = "ordersDataGridView";
            this.ordersDataGridView.ReadOnly = true;
            this.ordersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.ordersDataGridView.Size = new Size(650, 280);
            this.ordersDataGridView.TabIndex = 0;
            this.ordersDataGridView.SelectionChanged += new EventHandler(this.ordersDataGridView_SelectionChanged);

            // orderItemsDataGridView
            this.orderItemsDataGridView.AllowUserToAddRows = false;
            this.orderItemsDataGridView.AllowUserToDeleteRows = false;
            this.orderItemsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.orderItemsDataGridView.BackgroundColor = Color.White;
            this.orderItemsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.orderItemsDataGridView.Location = new Point(20, 320);
            this.orderItemsDataGridView.Name = "orderItemsDataGridView";
            this.orderItemsDataGridView.ReadOnly = true;
            this.orderItemsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.orderItemsDataGridView.Size = new Size(650, 240);
            this.orderItemsDataGridView.TabIndex = 1;

            // orderDetailsGroupBox
            this.orderDetailsGroupBox.BackColor = Color.White;
            this.orderDetailsGroupBox.Controls.Add(this.riderComboBox);
            this.orderDetailsGroupBox.Controls.Add(this.riderLabel);
            this.orderDetailsGroupBox.Controls.Add(this.amountNumericUpDown);
            this.orderDetailsGroupBox.Controls.Add(this.amountLabel);
            this.orderDetailsGroupBox.Controls.Add(this.paymentComboBox);
            this.orderDetailsGroupBox.Controls.Add(this.paymentLabel);
            this.orderDetailsGroupBox.Controls.Add(this.statusComboBox);
            this.orderDetailsGroupBox.Controls.Add(this.statusLabel);
            this.orderDetailsGroupBox.Controls.Add(this.orderTimePicker);
            this.orderDetailsGroupBox.Controls.Add(this.orderTimeLabel);
            this.orderDetailsGroupBox.Controls.Add(this.orderDatePicker);
            this.orderDetailsGroupBox.Controls.Add(this.orderDateLabel);
            this.orderDetailsGroupBox.Controls.Add(this.customerComboBox);
            this.orderDetailsGroupBox.Controls.Add(this.customerLabel);
            this.orderDetailsGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.orderDetailsGroupBox.Location = new Point(690, 20);
            this.orderDetailsGroupBox.Name = "orderDetailsGroupBox";
            this.orderDetailsGroupBox.Size = new Size(320, 400);
            this.orderDetailsGroupBox.TabIndex = 2;
            this.orderDetailsGroupBox.TabStop = false;
            this.orderDetailsGroupBox.Text = "Order Details";

            // orderItemsGroupBox
            this.orderItemsGroupBox.BackColor = Color.White;
            this.orderItemsGroupBox.Controls.Add(this.foodItemsListBox);
            this.orderItemsGroupBox.Controls.Add(this.foodItemLabel);
            this.orderItemsGroupBox.Controls.Add(this.quantityNumericUpDown);
            this.orderItemsGroupBox.Controls.Add(this.quantityLabel);
            this.orderItemsGroupBox.Controls.Add(this.addItemButton);
            this.orderItemsGroupBox.Controls.Add(this.removeItemButton);
            this.orderItemsGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.orderItemsGroupBox.Location = new Point(1030, 20);
            this.orderItemsGroupBox.Name = "orderItemsGroupBox";
            this.orderItemsGroupBox.Size = new Size(320, 400);
            this.orderItemsGroupBox.TabIndex = 3;
            this.orderItemsGroupBox.TabStop = false;
            this.orderItemsGroupBox.Text = "Order Items";

            // Form fields for Order Details
            int labelLeft = 15;
            int textBoxLeft = 15;
            int fieldTop = 30;
            int fieldSpacing = 55;

            // customerLabel
            this.customerLabel.AutoSize = true;
            this.customerLabel.Font = new Font("Segoe UI", 9F);
            this.customerLabel.Location = new Point(labelLeft, fieldTop);
            this.customerLabel.Name = "customerLabel";
            this.customerLabel.Size = new Size(67, 15);
            this.customerLabel.TabIndex = 0;
            this.customerLabel.Text = "Customer:";

            // customerComboBox
            this.customerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.customerComboBox.Font = new Font("Segoe UI", 9F);
            this.customerComboBox.FormattingEnabled = true;
            this.customerComboBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.customerComboBox.Name = "customerComboBox";
            this.customerComboBox.Size = new Size(290, 23);
            this.customerComboBox.TabIndex = 1;

            // orderDateLabel
            fieldTop += fieldSpacing;
            this.orderDateLabel.AutoSize = true;
            this.orderDateLabel.Font = new Font("Segoe UI", 9F);
            this.orderDateLabel.Location = new Point(labelLeft, fieldTop);
            this.orderDateLabel.Name = "orderDateLabel";
            this.orderDateLabel.Size = new Size(72, 15);
            this.orderDateLabel.TabIndex = 2;
            this.orderDateLabel.Text = "Order Date:";

            // orderDatePicker
            this.orderDatePicker.Font = new Font("Segoe UI", 9F);
            this.orderDatePicker.Format = DateTimePickerFormat.Short;
            this.orderDatePicker.Location = new Point(textBoxLeft, fieldTop + 20);
            this.orderDatePicker.Name = "orderDatePicker";
            this.orderDatePicker.Size = new Size(290, 23);
            this.orderDatePicker.TabIndex = 3;

            // orderTimeLabel
            fieldTop += fieldSpacing;
            this.orderTimeLabel.AutoSize = true;
            this.orderTimeLabel.Font = new Font("Segoe UI", 9F);
            this.orderTimeLabel.Location = new Point(labelLeft, fieldTop);
            this.orderTimeLabel.Name = "orderTimeLabel";
            this.orderTimeLabel.Size = new Size(72, 15);
            this.orderTimeLabel.TabIndex = 4;
            this.orderTimeLabel.Text = "Order Time:";

            // orderTimePicker
            this.orderTimePicker.Font = new Font("Segoe UI", 9F);
            this.orderTimePicker.Format = DateTimePickerFormat.Time;
            this.orderTimePicker.Location = new Point(textBoxLeft, fieldTop + 20);
            this.orderTimePicker.Name = "orderTimePicker";
            this.orderTimePicker.ShowUpDown = true;
            this.orderTimePicker.Size = new Size(290, 23);
            this.orderTimePicker.TabIndex = 5;

            // statusLabel
            fieldTop += fieldSpacing;
            this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new Font("Segoe UI", 9F);
            this.statusLabel.Location = new Point(labelLeft, fieldTop);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new Size(42, 15);
            this.statusLabel.TabIndex = 6;
            this.statusLabel.Text = "Status:";

            // statusComboBox
            this.statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.statusComboBox.Font = new Font("Segoe UI", 9F);
            this.statusComboBox.FormattingEnabled = true;
            this.statusComboBox.Items.AddRange(new object[] {
                "Pending", "In Progress", "Dispatched", "Delivered", "Cancelled"
            });
            this.statusComboBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.statusComboBox.Name = "statusComboBox";
            this.statusComboBox.Size = new Size(290, 23);
            this.statusComboBox.TabIndex = 7;

            // paymentLabel
            fieldTop += fieldSpacing;
            this.paymentLabel.AutoSize = true;
            this.paymentLabel.Font = new Font("Segoe UI", 9F);
            this.paymentLabel.Location = new Point(labelLeft, fieldTop);
            this.paymentLabel.Name = "paymentLabel";
            this.paymentLabel.Size = new Size(103, 15);
            this.paymentLabel.TabIndex = 8;
            this.paymentLabel.Text = "Payment Method:";

            // paymentComboBox
            this.paymentComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.paymentComboBox.Font = new Font("Segoe UI", 9F);
            this.paymentComboBox.FormattingEnabled = true;
            this.paymentComboBox.Items.AddRange(new object[] {
                "Cash", "Card", "Online"
            });
            this.paymentComboBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.paymentComboBox.Name = "paymentComboBox";
            this.paymentComboBox.Size = new Size(290, 23);
            this.paymentComboBox.TabIndex = 9;

            // amountLabel
            fieldTop += fieldSpacing;
            this.amountLabel.AutoSize = true;
            this.amountLabel.Font = new Font("Segoe UI", 9F);
            this.amountLabel.Location = new Point(labelLeft, fieldTop);
            this.amountLabel.Name = "amountLabel";
            this.amountLabel.Size = new Size(78, 15);
            this.amountLabel.TabIndex = 10;
            this.amountLabel.Text = "Total Amount:";

            // amountNumericUpDown
            this.amountNumericUpDown.DecimalPlaces = 2;
            this.amountNumericUpDown.Font = new Font("Segoe UI", 9F);
            this.amountNumericUpDown.Location = new Point(textBoxLeft, fieldTop + 20);
            this.amountNumericUpDown.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.amountNumericUpDown.Name = "amountNumericUpDown";
            this.amountNumericUpDown.ReadOnly = true;
            this.amountNumericUpDown.Size = new Size(290, 23);
            this.amountNumericUpDown.TabIndex = 11;

            // riderLabel
            fieldTop += fieldSpacing;
            this.riderLabel.AutoSize = true;
            this.riderLabel.Font = new Font("Segoe UI", 9F);
            this.riderLabel.Location = new Point(labelLeft, fieldTop);
            this.riderLabel.Name = "riderLabel";
            this.riderLabel.Size = new Size(37, 15);
            this.riderLabel.TabIndex = 12;
            this.riderLabel.Text = "Rider:";

            // riderComboBox
            this.riderComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.riderComboBox.Font = new Font("Segoe UI", 9F);
            this.riderComboBox.FormattingEnabled = true;
            this.riderComboBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.riderComboBox.Name = "riderComboBox";
            this.riderComboBox.Size = new Size(290, 23);
            this.riderComboBox.TabIndex = 13;

            // Order Items GroupBox Controls
            fieldTop = 30;

            // foodItemLabel
            this.foodItemLabel.AutoSize = true;
            this.foodItemLabel.Font = new Font("Segoe UI", 9F);
            this.foodItemLabel.Location = new Point(labelLeft, fieldTop);
            this.foodItemLabel.Name = "foodItemLabel";
            this.foodItemLabel.Size = new Size(70, 15);
            this.foodItemLabel.TabIndex = 0;
            this.foodItemLabel.Text = "Food Items:";

            // foodItemsListBox
            this.foodItemsListBox.Font = new Font("Segoe UI", 9F);
            this.foodItemsListBox.FormattingEnabled = true;
            this.foodItemsListBox.Location = new Point(textBoxLeft, fieldTop + 20);
            this.foodItemsListBox.Name = "foodItemsListBox";
            this.foodItemsListBox.Size = new Size(290, 200);
            this.foodItemsListBox.TabIndex = 1;

            // quantityLabel
            fieldTop = 260;
            this.quantityLabel.AutoSize = true;
            this.quantityLabel.Font = new Font("Segoe UI", 9F);
            this.quantityLabel.Location = new Point(labelLeft, fieldTop);
            this.quantityLabel.Name = "quantityLabel";
            this.quantityLabel.Size = new Size(56, 15);
            this.quantityLabel.TabIndex = 2;
            this.quantityLabel.Text = "Quantity:";

            // quantityNumericUpDown
            this.quantityNumericUpDown.Font = new Font("Segoe UI", 9F);
            this.quantityNumericUpDown.Location = new Point(textBoxLeft, fieldTop + 20);
            this.quantityNumericUpDown.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.quantityNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.quantityNumericUpDown.Name = "quantityNumericUpDown";
            this.quantityNumericUpDown.Size = new Size(290, 23);
            this.quantityNumericUpDown.TabIndex = 3;
            this.quantityNumericUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // addItemButton
            fieldTop = 320;
            this.addItemButton.BackColor = Color.FromArgb(39, 174, 96);
            this.addItemButton.FlatAppearance.BorderSize = 0;
            this.addItemButton.FlatStyle = FlatStyle.Flat;
            this.addItemButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.addItemButton.ForeColor = Color.White;
            this.addItemButton.Location = new Point(textBoxLeft, fieldTop);
            this.addItemButton.Name = "addItemButton";
            this.addItemButton.Size = new Size(140, 30);
            this.addItemButton.TabIndex = 4;
            this.addItemButton.Text = "Add Item";
            this.addItemButton.UseVisualStyleBackColor = false;
            this.addItemButton.Click += new EventHandler(this.addItemButton_Click);

            // removeItemButton
            this.removeItemButton.BackColor = Color.FromArgb(231, 76, 60);
            this.removeItemButton.FlatAppearance.BorderSize = 0;
            this.removeItemButton.FlatStyle = FlatStyle.Flat;
            this.removeItemButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.removeItemButton.ForeColor = Color.White;
            this.removeItemButton.Location = new Point(165, fieldTop);
            this.removeItemButton.Name = "removeItemButton";
            this.removeItemButton.Size = new Size(140, 30);
            this.removeItemButton.TabIndex = 5;
            this.removeItemButton.Text = "Remove Item";
            this.removeItemButton.UseVisualStyleBackColor = false;
            this.removeItemButton.Click += new EventHandler(this.removeItemButton_Click);

            // buttonPanel
            this.buttonPanel.BackColor = Color.FromArgb(236, 240, 241);
            this.buttonPanel.Controls.Add(this.closeButton);
            this.buttonPanel.Controls.Add(this.refreshButton);
            this.buttonPanel.Controls.Add(this.clearButton);
            this.buttonPanel.Controls.Add(this.deleteButton);
            this.buttonPanel.Controls.Add(this.updateButton);
            this.buttonPanel.Controls.Add(this.addButton);
            this.buttonPanel.Dock = DockStyle.Bottom;
            this.buttonPanel.Location = new Point(0, 660);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Size = new Size(1400, 60);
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
            this.addButton.Text = "New Order";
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

            // OrdersForm
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1400, 720);
            this.Controls.Add(this.formPanel);
            this.Controls.Add(this.buttonPanel);
            this.Controls.Add(this.topPanel);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "OrdersForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Orders Management";
            this.WindowState = FormWindowState.Maximized;
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.formPanel.ResumeLayout(false);
            this.buttonPanel.ResumeLayout(false);
            this.orderDetailsGroupBox.ResumeLayout(false);
            this.orderDetailsGroupBox.PerformLayout();
            this.orderItemsGroupBox.ResumeLayout(false);
            this.orderItemsGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ordersDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderItemsDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.amountNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.quantityNumericUpDown)).EndInit();
            this.ResumeLayout(false);
        }
    }
}