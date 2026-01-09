using System;
using System.Drawing;
using System.Windows.Forms;

namespace FoodHubManagement
{
    partial class CustomersForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel topPanel;
        private Panel formPanel;
        private Panel buttonPanel;
        private Label titleLabel;
        private DataGridView customersDataGridView;
        private GroupBox customerDetailsGroupBox;
        private Label customerNameLabel;
        private Label nicLabel;
        private Label dobLabel;
        private Label contactLabel;
        private Label locationLabel;
        private Label laneLabel;
        private Label streetLabel;
        private Label cityLabel;
        private TextBox customerNameTextBox;
        private TextBox nicTextBox;
        private DateTimePicker dobDateTimePicker;
        private TextBox contactTextBox;
        private TextBox locationTextBox;
        private TextBox laneTextBox;
        private TextBox streetTextBox;
        private TextBox cityTextBox;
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
    }
}