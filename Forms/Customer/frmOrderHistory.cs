using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ECommerceApp.Helpers;

namespace ECommerceApp.Forms.Customer
{
    public partial class frmOrderHistory : Form
    {
        public frmOrderHistory()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders() =>
            dgvOrders.DataSource = DBHelper.ExecuteQuery("GetOrdersByCustomer",
                new SqlParameter("@CustomerID", Session.CustomerID));

        private void btnView_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null)
            { MessageBox.Show("Select an order first."); return; }

            int orderID = Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderID"].Value);
            new frmOrderDetail(orderID).ShowDialog();
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadOrders();
    }
}