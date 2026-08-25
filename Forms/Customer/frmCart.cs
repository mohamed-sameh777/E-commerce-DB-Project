using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ECommerceApp.Helpers;

namespace ECommerceApp.Forms.Customer
{
    public partial class frmCart : Form
    {
        public frmCart()
        {
            InitializeComponent();
            LoadCart();
        }

        private void LoadCart()
        {
            var dt = DBHelper.ExecuteQuery("GetCartByCustomer",
                new SqlParameter("@CustomerID", Session.CustomerID));
            dgvCart.DataSource = dt;

            decimal total = 0;
            foreach (DataRow row in dt.Rows)
                total += Convert.ToDecimal(row["LineTotal"]);

            lblTotal.Text = $"Total: EGP {total:N2}";
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null) return;
            int itemNo = Convert.ToInt32(dgvCart.CurrentRow.Cells["ItemNo"].Value);

            if (MessageBox.Show("Remove this item from cart?", "Confirm",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            DBHelper.ExecuteNonQuery("DeleteCartItem",
                new SqlParameter("@CartID", Session.CartID),
                new SqlParameter("@ItemNo", itemNo));
            LoadCart();
        }


        private void btnCheckout_Click(object sender, EventArgs e)
        {
            var dt = DBHelper.ExecuteQuery("GetCartByCustomer",
                new SqlParameter("@CustomerID", Session.CustomerID));

            if (dt.Rows.Count == 0)
            { MessageBox.Show("Your cart is empty."); return; }

            new frmCheckout(dt).ShowDialog();
            LoadCart();
        }
    }
}