using System;
using System.Windows.Forms;
using ECommerceApp.Forms.Admin;
using ECommerceApp.Forms.Customer;

namespace ECommerceApp
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            new frmCustomerLogin().Show();
            this.Hide();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            new frmAdminLogin().Show();
            this.Hide();
        }
    }
}
