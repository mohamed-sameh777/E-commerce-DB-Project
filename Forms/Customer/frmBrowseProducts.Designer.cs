namespace ECommerceApp.Forms.Customer
{
    partial class frmBrowseProducts
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblCat;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnAddToCart;
        private System.Windows.Forms.DataGridView dgvProducts;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblCat = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnAddToCart = new System.Windows.Forms.Button();
            this.dgvProducts = new System.Windows.Forms.DataGridView();

            this.Text = "Browse Products";
            this.Size = new System.Drawing.Size(820, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;

            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(820, 50);
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);

            this.lblCat.Text = "Category:";
            this.lblCat.Location = new System.Drawing.Point(10, 15);
            this.lblCat.AutoSize = true;
            this.lblCat.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.cmbCategory.Location = new System.Drawing.Point(75, 12);
            this.cmbCategory.Size = new System.Drawing.Size(180, 28);
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged);

            this.txtSearch.PlaceholderText = "Search product name...";
            this.txtSearch.Location = new System.Drawing.Point(270, 13);
            this.txtSearch.Size = new System.Drawing.Size(230, 28);
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.btnSearch.Text = "🔍 Search";
            this.btnSearch.Location = new System.Drawing.Point(510, 11);
            this.btnSearch.Size = new System.Drawing.Size(100, 30);
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.btnAddToCart.Text = "🛒 Add to Cart";
            this.btnAddToCart.Location = new System.Drawing.Point(620, 11);
            this.btnAddToCart.Size = new System.Drawing.Size(130, 30);
            this.btnAddToCart.BackColor = System.Drawing.Color.FromArgb(220, 130, 20);
            this.btnAddToCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToCart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddToCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddToCart.FlatAppearance.BorderSize = 0;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);

            this.pnlHeader.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblCat, this.cmbCategory, this.txtSearch,
                this.btnSearch, this.btnAddToCart
            });

            this.dgvProducts.Location = new System.Drawing.Point(10, 60);
            this.dgvProducts.Size = new System.Drawing.Size(785, 445);
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvProducts.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 248, 255);

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.pnlHeader, this.dgvProducts
            });
        }
    }
}