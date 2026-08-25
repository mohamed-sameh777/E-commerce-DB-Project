using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ECommerceApp.Helpers;
using ECommerceApp.Forms.Customer;

namespace ECommerceApp.Forms.Admin
{
    public partial class frmAdminDashboard : Form
    {
        public frmAdminDashboard()
        {
            InitializeComponent();
            LoadAll();
        }

        private void LoadAll()
        {
            dgvSellers.DataSource = DBHelper.ExecuteQuery("GetAllSeller");
            dgvCustomers.DataSource = DBHelper.ExecuteQuery("GetAllCustomer");
            dgvCategories.DataSource = DBHelper.ExecuteQuery("GetAllCategory");
            dgvProducts.DataSource = DBHelper.ExecuteQuery("GetAllProduct");
            dgvOrders.DataSource = DBHelper.ExecuteQuery("GetAllOrder");
            dgvPayments.DataSource = DBHelper.ExecuteQuery("GetAllPayment");
            dgvShipments.DataSource = DBHelper.ExecuteQuery("GetAllShipment");
            dgvReviews.DataSource = DBHelper.ExecuteQuery("GetAllReview");
            LoadProductDropdowns();
        }

        private void LoadProductDropdowns()
        {
            cmbProductCategory.Items.Clear();
            foreach (DataRow r in DBHelper.ExecuteQuery("GetAllCategory").Rows)
                cmbProductCategory.Items.Add(new IdItem(
                    Convert.ToInt32(r["CategoryID"]), r["CategoryName"].ToString()));
            if (cmbProductCategory.Items.Count > 0) cmbProductCategory.SelectedIndex = 0;

            cmbProductSeller.Items.Clear();
            foreach (DataRow r in DBHelper.ExecuteQuery("GetAllSeller").Rows)
                cmbProductSeller.Items.Add(new IdItem(
                    Convert.ToInt32(r["SellerID"]), r["Fname"] + " " + r["Lname"]));
            if (cmbProductSeller.Items.Count > 0) cmbProductSeller.SelectedIndex = 0;
        }

        private void frmAdminDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.OpenForms["frmMain"]?.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            new frmMain().Show();
            this.Close();
        }

        private void btnAddSeller_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSellerFname.Text) ||
                string.IsNullOrWhiteSpace(txtSellerLname.Text))
            { MessageBox.Show("First & Last name required."); return; }
            try
            {
                DBHelper.ExecuteNonQuery("AddSeller",
                    new SqlParameter("@SellerID", DBHelper.GetNextID("Seller", "SellerID")),
                    new SqlParameter("@Fname", txtSellerFname.Text.Trim()),
                    new SqlParameter("@Mname", N(txtSellerMname.Text)),
                    new SqlParameter("@Lname", txtSellerLname.Text.Trim()),
                    new SqlParameter("@PhoneNumber", N(txtSellerPhone.Text)));
                    
                dgvSellers.DataSource = DBHelper.ExecuteQuery("GetAllSeller");
                ClearSeller();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnSaveEditSeller_Click(object sender, EventArgs e)
        {
            if (dgvSellers.CurrentRow == null) return;
            try
            {
                DBHelper.ExecuteNonQuery("UpdateSeller",
                    new SqlParameter("@SellerID", Convert.ToInt32(dgvSellers.CurrentRow.Cells["SellerID"].Value)),
                    new SqlParameter("@Fname", txtSellerFname.Text.Trim()),
                    new SqlParameter("@Mname", N(txtSellerMname.Text)),
                    new SqlParameter("@Lname", txtSellerLname.Text.Trim()),
                    new SqlParameter("@PhoneNumber", N(txtSellerPhone.Text)));
                    
                dgvSellers.DataSource = DBHelper.ExecuteQuery("GetAllSeller");
                ClearSeller();
                btnAddSeller.Visible = true; btnSaveEditSeller.Visible = false;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDeleteSeller_Click(object sender, EventArgs e)
        {
            if (dgvSellers.CurrentRow == null) return;
            if (MessageBox.Show("Delete seller and all their products?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            DBHelper.ExecuteNonQuery("DeleteSeller",
                new SqlParameter("@SellerID",
                    Convert.ToInt32(dgvSellers.CurrentRow.Cells["SellerID"].Value)));
            dgvSellers.DataSource = DBHelper.ExecuteQuery("GetAllSeller");
            dgvProducts.DataSource = DBHelper.ExecuteQuery("GetAllProduct");
        }

        private void dgvSellers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSellers.CurrentRow == null) return;
            var r = dgvSellers.CurrentRow;
            txtSellerFname.Text = r.Cells["Fname"].Value?.ToString() ?? "";
            txtSellerMname.Text = r.Cells["Mname"].Value?.ToString() ?? "";
            txtSellerLname.Text = r.Cells["Lname"].Value?.ToString() ?? "";
            txtSellerPhone.Text = r.Cells["PhoneNumber"].Value?.ToString() ?? "";
           
            btnAddSeller.Visible = false; btnSaveEditSeller.Visible = true;
        }

        private void ClearSeller()
        {
            txtSellerFname.Clear(); txtSellerMname.Clear(); txtSellerLname.Clear();
            txtSellerPhone.Clear(); 
        }

     
        private void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null) return;
            if (MessageBox.Show("Delete customer and ALL their data?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            DBHelper.ExecuteNonQuery("DeleteCustomer",
                new SqlParameter("@CustomerID",
                    Convert.ToInt32(dgvCustomers.CurrentRow.Cells["CustomerID"].Value)));
            dgvCustomers.DataSource = DBHelper.ExecuteQuery("GetAllCustomer");
        }

        private void btnRefreshCustomers_Click(object sender, EventArgs e)
            => dgvCustomers.DataSource = DBHelper.ExecuteQuery("GetAllCustomer");

        
        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            { MessageBox.Show("Name required."); return; }
            DBHelper.ExecuteNonQuery("AddCategory",
                new SqlParameter("@CategoryID", DBHelper.GetNextID("Category", "CategoryID")),
                new SqlParameter("@CategoryName", txtCategoryName.Text.Trim()),
                new SqlParameter("@Description", txtCategoryDesc.Text.Trim()));
            dgvCategories.DataSource = DBHelper.ExecuteQuery("GetAllCategory");
            txtCategoryName.Clear(); txtCategoryDesc.Clear();
        }

        private void btnSaveEditCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null) return;
            DBHelper.ExecuteNonQuery("UpdateCategory",
                new SqlParameter("@CategoryID",
                    Convert.ToInt32(dgvCategories.CurrentRow.Cells["CategoryID"].Value)),
                new SqlParameter("@CategoryName", txtCategoryName.Text.Trim()),
                new SqlParameter("@Description", txtCategoryDesc.Text.Trim()));
            dgvCategories.DataSource = DBHelper.ExecuteQuery("GetAllCategory");
            txtCategoryName.Clear(); txtCategoryDesc.Clear();
            btnAddCategory.Visible = true; btnSaveEditCategory.Visible = false;
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null) return;
            if (MessageBox.Show("Delete category and all its products?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            DBHelper.ExecuteNonQuery("DeleteCategory",
                new SqlParameter("@CategoryID",
                    Convert.ToInt32(dgvCategories.CurrentRow.Cells["CategoryID"].Value)));
            dgvCategories.DataSource = DBHelper.ExecuteQuery("GetAllCategory");
            dgvProducts.DataSource = DBHelper.ExecuteQuery("GetAllProduct");
        }

        private void dgvCategories_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCategories.CurrentRow == null) return;
            txtCategoryName.Text = dgvCategories.CurrentRow.Cells["CategoryName"].Value?.ToString() ?? "";
            txtCategoryDesc.Text = dgvCategories.CurrentRow.Cells["Description"].Value?.ToString() ?? "";
            btnAddCategory.Visible = false; btnSaveEditCategory.Visible = true;
        }

        
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            { MessageBox.Show("Name required."); return; }
            if (!decimal.TryParse(txtProductPrice.Text, out decimal price))
            { MessageBox.Show("Valid price required."); return; }
            if (!int.TryParse(txtProductStock.Text, out int stock))
            { MessageBox.Show("Valid stock required."); return; }
            if (cmbProductCategory.SelectedItem == null || cmbProductSeller.SelectedItem == null)
            { MessageBox.Show("Select category and seller."); return; }
            try
            {
                DBHelper.ExecuteNonQuery("AddProduct",
                    new SqlParameter("@ProductID", DBHelper.GetNextID("Product", "ProductID")),
                    new SqlParameter("@ProductName", txtProductName.Text.Trim()),
                    new SqlParameter("@Description", txtProductDesc.Text.Trim()),
                    new SqlParameter("@UnitPrice", price),
                    new SqlParameter("@StockQuantity", stock),
                    new SqlParameter("@ProductStatus", cmbProductStatus.SelectedItem.ToString()),
                    new SqlParameter("@CategoryID", ((IdItem)cmbProductCategory.SelectedItem).ID),
                    new SqlParameter("@SellerID", ((IdItem)cmbProductSeller.SelectedItem).ID));
                dgvProducts.DataSource = DBHelper.ExecuteQuery("GetAllProduct");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnSaveEditProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            if (!decimal.TryParse(txtProductPrice.Text, out decimal price))
            { MessageBox.Show("Valid price required."); return; }
            if (!int.TryParse(txtProductStock.Text, out int stock))
            { MessageBox.Show("Valid stock required."); return; }
            try
            {
                DBHelper.ExecuteNonQuery("UpdateProduct",
                    new SqlParameter("@ProductID",
                        Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductID"].Value)),
                    new SqlParameter("@ProductName", txtProductName.Text.Trim()),
                    new SqlParameter("@Description", txtProductDesc.Text.Trim()),
                    new SqlParameter("@UnitPrice", price),
                    new SqlParameter("@StockQuantity", stock),
                    new SqlParameter("@ProductStatus", cmbProductStatus.SelectedItem.ToString()),
                    new SqlParameter("@CategoryID", ((IdItem)cmbProductCategory.SelectedItem).ID),
                    new SqlParameter("@SellerID", ((IdItem)cmbProductSeller.SelectedItem).ID));
                dgvProducts.DataSource = DBHelper.ExecuteQuery("GetAllProduct");
                btnAddProduct.Visible = true; btnSaveEditProduct.Visible = false;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            if (MessageBox.Show("Delete product?", "Confirm",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            DBHelper.ExecuteNonQuery("DeleteProduct",
                new SqlParameter("@ProductID",
                    Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductID"].Value)));
            dgvProducts.DataSource = DBHelper.ExecuteQuery("GetAllProduct");
        }

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            var r = dgvProducts.CurrentRow;
            txtProductName.Text = r.Cells["ProductName"].Value?.ToString() ?? "";
            txtProductDesc.Text = r.Cells["Description"].Value?.ToString() ?? "";
            txtProductPrice.Text = r.Cells["UnitPrice"].Value?.ToString() ?? "";
            txtProductStock.Text = r.Cells["StockQuantity"].Value?.ToString() ?? "";
            cmbProductStatus.SelectedItem = r.Cells["ProductStatus"].Value?.ToString();
            btnAddProduct.Visible = false; btnSaveEditProduct.Visible = true;
        }

        
        private void btnUpdateOrderStatus_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;
            DBHelper.ExecuteNonQuery("UpdateOrder",
                new SqlParameter("@OrderID",
                    Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderID"].Value)),
                new SqlParameter("@CustomerID",
                    Convert.ToInt32(dgvOrders.CurrentRow.Cells["CustomerID"].Value)),
                new SqlParameter("@Status", cmbOrderStatus.SelectedItem.ToString()));
            dgvOrders.DataSource = DBHelper.ExecuteQuery("GetAllOrder");
            MessageBox.Show("Order status updated ✅");
        }

        private void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;
            if (MessageBox.Show("Delete order? Stock will be restored.", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            DBHelper.ExecuteNonQuery("DeleteOrder",
                new SqlParameter("@OrderID",
                    Convert.ToInt32(dgvOrders.CurrentRow.Cells["OrderID"].Value)));
            dgvOrders.DataSource = DBHelper.ExecuteQuery("GetAllOrder");
            dgvProducts.DataSource = DBHelper.ExecuteQuery("GetAllProduct");
        }

        
        private void btnUpdatePayment_Click(object sender, EventArgs e)
        {
            if (dgvPayments.CurrentRow == null) return;
            DBHelper.ExecuteNonQuery("UpdatePayment",
                new SqlParameter("@PaymentID",
                    Convert.ToInt32(dgvPayments.CurrentRow.Cells["PaymentID"].Value)),
                new SqlParameter("@Amount",
                    Convert.ToDecimal(dgvPayments.CurrentRow.Cells["Amount"].Value)),
                new SqlParameter("@Status", cmbPaymentStatus.SelectedItem.ToString()));
            dgvPayments.DataSource = DBHelper.ExecuteQuery("GetAllPayment");
            dgvOrders.DataSource = DBHelper.ExecuteQuery("GetAllOrder");
        }

        private void btnDeletePayment_Click(object sender, EventArgs e)
        {
            if (dgvPayments.CurrentRow == null) return;
            if (MessageBox.Show("Delete payment?", "Confirm",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            DBHelper.ExecuteNonQuery("DeletePayment",
                new SqlParameter("@PaymentID",
                    Convert.ToInt32(dgvPayments.CurrentRow.Cells["PaymentID"].Value)));
            dgvPayments.DataSource = DBHelper.ExecuteQuery("GetAllPayment");
        }

        
        private void btnUpdateShipment_Click(object sender, EventArgs e)
        {
            if (dgvShipments.CurrentRow == null) return;
            DBHelper.ExecuteNonQuery("UpdateShipment",
                new SqlParameter("@ShipmentID",
                    Convert.ToInt32(dgvShipments.CurrentRow.Cells["ShipmentID"].Value)),
                new SqlParameter("@DeliveryStatus", cmbShipmentStatus.SelectedItem.ToString()),
                new SqlParameter("@AddressID",
                    Convert.ToInt32(dgvShipments.CurrentRow.Cells["AddressID"].Value)));
            dgvShipments.DataSource = DBHelper.ExecuteQuery("GetAllShipment");
            dgvOrders.DataSource = DBHelper.ExecuteQuery("GetAllOrder");
        }

        private void btnDeleteShipment_Click(object sender, EventArgs e)
        {
            if (dgvShipments.CurrentRow == null) return;
            if (MessageBox.Show("Delete shipment?", "Confirm",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            DBHelper.ExecuteNonQuery("DeleteShipment",
                new SqlParameter("@ShipmentID",
                    Convert.ToInt32(dgvShipments.CurrentRow.Cells["ShipmentID"].Value)));
            dgvShipments.DataSource = DBHelper.ExecuteQuery("GetAllShipment");
        }

       
        private void btnDeleteReview_Click(object sender, EventArgs e)
        {
            if (dgvReviews.CurrentRow == null) return;
            if (MessageBox.Show("Delete review?", "Confirm",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            DBHelper.ExecuteNonQuery("DeleteReview",
                new SqlParameter("@ReviewID",
                    Convert.ToInt32(dgvReviews.CurrentRow.Cells["ReviewID"].Value)));
            dgvReviews.DataSource = DBHelper.ExecuteQuery("GetAllReview");
        }

        private void btnRefreshReviews_Click(object sender, EventArgs e)
            => dgvReviews.DataSource = DBHelper.ExecuteQuery("GetAllReview");

       
        private static object N(string v)
            => string.IsNullOrWhiteSpace(v) ? DBNull.Value : (object)v.Trim();

        private static object NI(string v)
            => int.TryParse(v, out int i) ? (object)i : DBNull.Value;
    }
}