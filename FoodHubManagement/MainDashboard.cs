using System;
using System.Windows.Forms;

namespace FoodHubManagement
{
    public partial class MainDashboard : Form
    {
        public MainDashboard()
        {
            InitializeComponent();
        }

        private void customersButton_Click(object sender, EventArgs e)
        {
            CustomersForm customersForm = new CustomersForm();
            customersForm.ShowDialog();
        }

        private void foodItemsButton_Click(object sender, EventArgs e)
        {
            FoodItemsForm foodItemsForm = new FoodItemsForm();
            foodItemsForm.ShowDialog();
        }

        private void ordersButton_Click(object sender, EventArgs e)
        {
            OrdersForm ordersForm = new OrdersForm();
            ordersForm.ShowDialog();
        }

        private void ridersButton_Click(object sender, EventArgs e)
        {
            RidersForm ridersForm = new RidersForm();
            ridersForm.ShowDialog();
        }

        private void motorBikesButton_Click(object sender, EventArgs e)
        {
            MotorBikesForm motorBikesForm = new MotorBikesForm();
            motorBikesForm.ShowDialog();
        }

        private void ingredientsButton_Click(object sender, EventArgs e)
        {
            IngredientsForm ingredientsForm = new IngredientsForm();
            ingredientsForm.ShowDialog();
        }

        private void bikeAssignmentsButton_Click(object sender, EventArgs e)
        {
            BikeAssignmentsForm bikeAssignmentsForm = new BikeAssignmentsForm();
            bikeAssignmentsForm.ShowDialog();
        }

        private void reportsButton_Click(object sender, EventArgs e)
        {
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.ShowDialog();
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void aboutButton_Click(object sender, EventArgs e)
        {
            AboutForm aboutForm = new AboutForm();
            aboutForm.ShowDialog();
        }
    }
}