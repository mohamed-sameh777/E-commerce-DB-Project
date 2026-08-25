using System;
using System.Windows.Forms;
using ECommerceApp.Helpers;

namespace ECommerceApp.Forms.Customer
{
    public partial class frmCustomerDashboard : Form
    {
        public frmCustomerDashboard()
        {
            InitializeComponent();
            lblWelcome.Text = $"Welcome, {Session.CustomerFullName}! 👋";
        }

        private void btnBrowse_Click(object sender, EventArgs e)
            => new frmBrowseProducts().ShowDialog();

        private void btnCart_Click(object sender, EventArgs e)
            => new frmCart().ShowDialog();

        private void btnOrders_Click(object sender, EventArgs e)
            => new frmOrderHistory().ShowDialog();

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            new frmMain().Show();
            this.Close();
        }
    }
}