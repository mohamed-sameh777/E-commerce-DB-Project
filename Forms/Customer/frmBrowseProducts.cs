using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ECommerceApp.Helpers;

namespace ECommerceApp.Forms.Customer
{
    public partial class frmBrowseProducts : Form
    {
        public frmBrowseProducts()
        {
            InitializeComponent();
            LoadCategories();
            LoadProducts("GetAllProduct");
        }

        private void LoadCategories()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add(new IdItem(0, "All Categories"));
            foreach (DataRow r in DBHelper.ExecuteQuery("GetAllCategory").Rows)
                cmbCategory.Items.Add(new IdItem(
                    Convert.ToInt32(r["CategoryID"]), r["CategoryName"].ToString()));
            cmbCategory.SelectedIndex = 0;
        }

        private void LoadProducts(string proc, params SqlParameter[] prms)
        {
            dgvProducts.DataSource = DBHelper.ExecuteQuery(proc, prms);
            foreach (string col in new[] { "Description", "CategoryID", "SellerID" })
                if (dgvProducts.Columns.Contains(col))
                    dgvProducts.Columns[col].Visible = false;
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedItem is not IdItem item) return;
            if (item.ID == 0)
                LoadProducts("GetAllProduct");
            else
                LoadProducts("GetProductsByCategory",
                    new SqlParameter("@CategoryID", item.ID));
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string kw = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(kw)) { LoadProducts("GetAllProduct"); return; }
            LoadProducts("SearchProducts", new SqlParameter("@Keyword", kw));
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            { MessageBox.Show("Select a product first."); return; }

            string status = dgvProducts.CurrentRow.Cells["ProductStatus"].Value.ToString();
            if (status != "Available")
            { MessageBox.Show("This product is out of stock."); return; }

            int pid = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductID"].Value);
            string name = dgvProducts.CurrentRow.Cells["ProductName"].Value.ToString();

            var existing = DBHelper.ExecuteQuery("GetCartItemByProduct",
            new SqlParameter("@CartID", Session.CartID),
            new SqlParameter("@ProductID", pid));

            try
            {
                if (existing.Rows.Count > 0)
                {
                    int itemNo = Convert.ToInt32(existing.Rows[0]["ItemNo"]);
                    int currentQty = Convert.ToInt32(existing.Rows[0]["Quantity"]);

                    DBHelper.ExecuteNonQuery("UpdateCartItem",
                        new SqlParameter("@CartID", Session.CartID),
                        new SqlParameter("@ItemNo", itemNo),
                        new SqlParameter("@Quantity", currentQty + 1),
                        new SqlParameter("@ProductID", pid));

                    MessageBox.Show($"'{name}' quantity updated! 🔄");
                }
                else
                {
                    int nextItemNo = DBHelper.GetNextCartItemNo(Session.CartID);

                    DBHelper.ExecuteNonQuery("AddCartItem",
                        new SqlParameter("@CartID", Session.CartID),
                        new SqlParameter("@ItemNo", nextItemNo),
                        new SqlParameter("@Quantity", 1),
                        new SqlParameter("@ProductID", pid));

                    MessageBox.Show($"'{name}' added to cart! ✅");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }


        }
    }

    public class IdItem
    {
        public int ID { get; }
        public string Name { get; }
        public IdItem(int id, string name) { ID = id; Name = name; }
        public override string ToString() => Name;
    }
}