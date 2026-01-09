using System;
using System.Windows.Forms;

namespace FoodHubManagement
{
    public partial class DependentsForm : Form
    {
        public DependentsForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Basic form setup
            this.Text = "Dependents Management";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            
            // Add a simple label for now
            Label label = new Label();
            label.Text = "Dependents Management - Coming Soon!\n\nThis form will manage:\n- Rider dependents information\n- Relationship details\n- Dependent names\n- Date of birth records";
            label.AutoSize = false;
            label.Size = new System.Drawing.Size(400, 200);
            label.Location = new System.Drawing.Point(200, 200);
            label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            label.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.Controls.Add(label);
            
            this.ResumeLayout(false);
        }
    }
}