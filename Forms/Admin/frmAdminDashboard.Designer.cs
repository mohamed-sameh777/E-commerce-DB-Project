namespace ECommerceApp.Forms.Admin
{
    partial class frmAdminDashboard
    {
        private System.ComponentModel.IContainer components = null;

        // ── Top bar
        private System.Windows.Forms.Label lblDashTitle;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.TabControl tabAdmin;

        // ── Sellers tab
        private System.Windows.Forms.TabPage tabSellers;
        private System.Windows.Forms.DataGridView dgvSellers;
        private System.Windows.Forms.TextBox txtSellerFname, txtSellerMname, txtSellerLname;
        private System.Windows.Forms.TextBox txtSellerPhone;
        private System.Windows.Forms.Button btnAddSeller, btnSaveEditSeller, btnDeleteSeller;

        // ── Customers tab
        private System.Windows.Forms.TabPage tabCustomers;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.Button btnDeleteCustomer, btnRefreshCustomers;

        // ── Categories tab
        private System.Windows.Forms.TabPage tabCategories;
        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.TextBox txtCategoryName, txtCategoryDesc;
        private System.Windows.Forms.Button btnAddCategory, btnSaveEditCategory, btnDeleteCategory;

        // ── Products tab
        private System.Windows.Forms.TabPage tabProducts;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.TextBox txtProductName, txtProductDesc, txtProductPrice, txtProductStock;
        private System.Windows.Forms.ComboBox cmbProductStatus, cmbProductCategory, cmbProductSeller;
        private System.Windows.Forms.Button btnAddProduct, btnSaveEditProduct, btnDeleteProduct;

        // ── Orders tab
        private System.Windows.Forms.TabPage tabOrders;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.ComboBox cmbOrderStatus;
        private System.Windows.Forms.Button btnUpdateOrderStatus, btnDeleteOrder;

        // ── Payments tab
        private System.Windows.Forms.TabPage tabPayments;
        private System.Windows.Forms.DataGridView dgvPayments;
        private System.Windows.Forms.ComboBox cmbPaymentStatus;
        private System.Windows.Forms.Button btnUpdatePayment, btnDeletePayment;

        // ── Shipments tab
        private System.Windows.Forms.TabPage tabShipments;
        private System.Windows.Forms.DataGridView dgvShipments;
        private System.Windows.Forms.ComboBox cmbShipmentStatus;
        private System.Windows.Forms.Button btnUpdateShipment, btnDeleteShipment;

        // ── Reviews tab
        private System.Windows.Forms.TabPage tabReviews;
        private System.Windows.Forms.DataGridView dgvReviews;
        private System.Windows.Forms.Button btnDeleteReview, btnRefreshReviews;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

       

        private static void SetupGrid(
            System.Windows.Forms.DataGridView g,
            System.Drawing.Point loc,
            System.Drawing.Size sz)
        {
            g.Location = loc;
            g.Size = sz;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            g.BackgroundColor = System.Drawing.Color.White;
            g.BorderStyle = System.Windows.Forms.BorderStyle.None;
            g.RowHeadersVisible = false;
            g.Font = new System.Drawing.Font("Segoe UI", 9F);
            g.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            g.AlternatingRowsDefaultCellStyle.BackColor =
                System.Drawing.Color.FromArgb(248, 248, 255);
        }

        private static System.Windows.Forms.Button MakeAdminBtn(
            string text,
            System.Drawing.Color color,
            System.Drawing.Point loc,
            System.Drawing.Size sz)
        {
            var b = new System.Windows.Forms.Button
            {
                Text = text,
                Location = loc,
                Size = sz,
                BackColor = color,
                ForeColor = System.Drawing.Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                Cursor = System.Windows.Forms.Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private static System.Windows.Forms.TextBox MakeAdminTxt(
            string placeholder,
            System.Drawing.Point loc,
            int width)
        {
            return new System.Windows.Forms.TextBox
            {
                PlaceholderText = placeholder,
                Location = loc,
                Size = new System.Drawing.Size(width, 26),
                Font = new System.Drawing.Font("Segoe UI", 9F)
            };
        }

        private static System.Windows.Forms.ComboBox MakeAdminCmb(
            System.Drawing.Point loc,
            int width)
        {
            return new System.Windows.Forms.ComboBox
            {
                Location = loc,
                Size = new System.Drawing.Size(width, 26),
                DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList,
                Font = new System.Drawing.Font("Segoe UI", 9F)
            };
        }

       
        private void InitializeComponent()
        {
            this.lblDashTitle = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.tabAdmin = new System.Windows.Forms.TabControl();

            this.tabSellers = new System.Windows.Forms.TabPage();
            this.dgvSellers = new System.Windows.Forms.DataGridView();
            this.txtSellerFname = new System.Windows.Forms.TextBox();
            this.txtSellerMname = new System.Windows.Forms.TextBox();
            this.txtSellerLname = new System.Windows.Forms.TextBox();
            this.txtSellerPhone = new System.Windows.Forms.TextBox();
            
            this.btnSaveEditSeller = new System.Windows.Forms.Button();
            this.btnDeleteSeller = new System.Windows.Forms.Button();

            this.tabCustomers = new System.Windows.Forms.TabPage();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.btnDeleteCustomer = new System.Windows.Forms.Button();
            this.btnRefreshCustomers = new System.Windows.Forms.Button();

            this.tabCategories = new System.Windows.Forms.TabPage();
            this.dgvCategories = new System.Windows.Forms.DataGridView();
            this.txtCategoryName = new System.Windows.Forms.TextBox();
            this.txtCategoryDesc = new System.Windows.Forms.TextBox();
            this.btnAddCategory = new System.Windows.Forms.Button();
            this.btnSaveEditCategory = new System.Windows.Forms.Button();
            this.btnDeleteCategory = new System.Windows.Forms.Button();

            this.tabProducts = new System.Windows.Forms.TabPage();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.txtProductDesc = new System.Windows.Forms.TextBox();
            this.txtProductPrice = new System.Windows.Forms.TextBox();
            this.txtProductStock = new System.Windows.Forms.TextBox();
            this.cmbProductStatus = new System.Windows.Forms.ComboBox();
            this.cmbProductCategory = new System.Windows.Forms.ComboBox();
            this.cmbProductSeller = new System.Windows.Forms.ComboBox();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.btnSaveEditProduct = new System.Windows.Forms.Button();
            this.btnDeleteProduct = new System.Windows.Forms.Button();

            this.tabOrders = new System.Windows.Forms.TabPage();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.cmbOrderStatus = new System.Windows.Forms.ComboBox();
            this.btnUpdateOrderStatus = new System.Windows.Forms.Button();
            this.btnDeleteOrder = new System.Windows.Forms.Button();

            this.tabPayments = new System.Windows.Forms.TabPage();
            this.dgvPayments = new System.Windows.Forms.DataGridView();
            this.cmbPaymentStatus = new System.Windows.Forms.ComboBox();
            this.btnUpdatePayment = new System.Windows.Forms.Button();
            this.btnDeletePayment = new System.Windows.Forms.Button();

            this.tabShipments = new System.Windows.Forms.TabPage();
            this.dgvShipments = new System.Windows.Forms.DataGridView();
            this.cmbShipmentStatus = new System.Windows.Forms.ComboBox();
            this.btnUpdateShipment = new System.Windows.Forms.Button();
            this.btnDeleteShipment = new System.Windows.Forms.Button();

            this.tabReviews = new System.Windows.Forms.TabPage();
            this.dgvReviews = new System.Windows.Forms.DataGridView();
            this.btnDeleteReview = new System.Windows.Forms.Button();
            this.btnRefreshReviews = new System.Windows.Forms.Button();

            this.Text = "Admin Dashboard";
            this.Size = new System.Drawing.Size(1050, 670);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(
                                     this.frmAdminDashboard_FormClosed);

            this.lblDashTitle.Text = "🔧 Admin Dashboard";
            this.lblDashTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDashTitle.ForeColor = System.Drawing.Color.FromArgb(30, 30, 80);
            this.lblDashTitle.AutoSize = true;
            this.lblDashTitle.Location = new System.Drawing.Point(15, 13);

            this.btnLogout.Text = "🚪 Logout";
            this.btnLogout.Location = new System.Drawing.Point(920, 10);
            this.btnLogout.Size = new System.Drawing.Size(110, 32);
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(180, 50, 50);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.tabAdmin.Location = new System.Drawing.Point(0, 48);
            this.tabAdmin.Size = new System.Drawing.Size(1040, 590);
            this.tabAdmin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabAdmin.TabPages.AddRange(new System.Windows.Forms.TabPage[]
            {
                this.tabSellers,   this.tabCustomers, this.tabCategories, this.tabProducts,
                this.tabOrders,    this.tabPayments,  this.tabShipments,  this.tabReviews
            });

            // SELLERS TAB
            this.tabSellers.Text = "  Sellers  ";
            SetupGrid(this.dgvSellers,
                new System.Drawing.Point(10, 50),
                new System.Drawing.Size(1010, 500));
            this.dgvSellers.CellDoubleClick +=
                new System.Windows.Forms.DataGridViewCellEventHandler(
                    this.dgvSellers_CellDoubleClick);

            this.txtSellerFname = MakeAdminTxt("First Name", new System.Drawing.Point(10, 12), 110);
            this.txtSellerMname = MakeAdminTxt("Middle Name", new System.Drawing.Point(125, 12), 110);
            this.txtSellerLname = MakeAdminTxt("Last Name", new System.Drawing.Point(240, 12), 110);
            this.txtSellerPhone = MakeAdminTxt("Phone", new System.Drawing.Point(355, 12), 110);
            

            this.btnAddSeller = MakeAdminBtn("➕ Add",
                System.Drawing.Color.FromArgb(34, 139, 34),
                new System.Drawing.Point(760, 10), new System.Drawing.Size(105, 30));
            this.btnSaveEditSeller = MakeAdminBtn("✏ Save Edit",
                System.Drawing.Color.FromArgb(70, 130, 180),
                new System.Drawing.Point(760, 10), new System.Drawing.Size(105, 30));
            this.btnDeleteSeller = MakeAdminBtn("🗑 Delete",
                System.Drawing.Color.FromArgb(180, 50, 50),
                new System.Drawing.Point(875, 10), new System.Drawing.Size(105, 30));

            this.btnSaveEditSeller.Visible = false;
            this.btnAddSeller.Click += new System.EventHandler(this.btnAddSeller_Click);
            this.btnSaveEditSeller.Click += new System.EventHandler(this.btnSaveEditSeller_Click);
            this.btnDeleteSeller.Click += new System.EventHandler(this.btnDeleteSeller_Click);

            this.tabSellers.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.txtSellerFname,    this.txtSellerMname,  this.txtSellerLname,
                this.txtSellerPhone,    
                     this.btnAddSeller,    this.btnSaveEditSeller,
                this.btnDeleteSeller,   this.dgvSellers
            });

            // CUSTOMERS TAB
            this.tabCustomers.Text = "  Customers  ";
            SetupGrid(this.dgvCustomers,
                new System.Drawing.Point(10, 50),
                new System.Drawing.Size(1010, 500));

            this.btnDeleteCustomer = MakeAdminBtn("🗑 Delete Customer",
                System.Drawing.Color.FromArgb(180, 50, 50),
                new System.Drawing.Point(10, 12), new System.Drawing.Size(170, 30));
            this.btnRefreshCustomers = MakeAdminBtn("🔄 Refresh",
                System.Drawing.Color.FromArgb(100, 100, 100),
                new System.Drawing.Point(190, 12), new System.Drawing.Size(100, 30));

            this.btnDeleteCustomer.Click += new System.EventHandler(this.btnDeleteCustomer_Click);
            this.btnRefreshCustomers.Click += new System.EventHandler(this.btnRefreshCustomers_Click);

            this.tabCustomers.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.btnDeleteCustomer, this.btnRefreshCustomers, this.dgvCustomers
            });

            // CATEGORIES TAB
            this.tabCategories.Text = "  Categories  ";
            SetupGrid(this.dgvCategories,
                new System.Drawing.Point(10, 50),
                new System.Drawing.Size(1010, 500));
            this.dgvCategories.CellDoubleClick +=
                new System.Windows.Forms.DataGridViewCellEventHandler(
                    this.dgvCategories_CellDoubleClick);

            this.txtCategoryName = MakeAdminTxt("Category Name", new System.Drawing.Point(10, 12), 220);
            this.txtCategoryDesc = MakeAdminTxt("Description", new System.Drawing.Point(235, 12), 340);

            this.btnAddCategory = MakeAdminBtn("➕ Add",
                System.Drawing.Color.FromArgb(34, 139, 34),
                new System.Drawing.Point(580, 10), new System.Drawing.Size(105, 30));
            this.btnSaveEditCategory = MakeAdminBtn("✏ Save Edit",
                System.Drawing.Color.FromArgb(70, 130, 180),
                new System.Drawing.Point(580, 10), new System.Drawing.Size(105, 30));
            this.btnDeleteCategory = MakeAdminBtn("🗑 Delete",
                System.Drawing.Color.FromArgb(180, 50, 50),
                new System.Drawing.Point(695, 10), new System.Drawing.Size(105, 30));

            this.btnSaveEditCategory.Visible = false;
            this.btnAddCategory.Click += new System.EventHandler(this.btnAddCategory_Click);
            this.btnSaveEditCategory.Click += new System.EventHandler(this.btnSaveEditCategory_Click);
            this.btnDeleteCategory.Click += new System.EventHandler(this.btnDeleteCategory_Click);

            this.tabCategories.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.txtCategoryName,    this.txtCategoryDesc,
                this.btnAddCategory,     this.btnSaveEditCategory,
                this.btnDeleteCategory,  this.dgvCategories
            });

            // PRODUCTS TAB
            this.tabProducts.Text = "  Products  ";
            SetupGrid(this.dgvProducts,
                new System.Drawing.Point(10, 90),
                new System.Drawing.Size(1010, 460));
            this.dgvProducts.CellDoubleClick +=
                new System.Windows.Forms.DataGridViewCellEventHandler(
                    this.dgvProducts_CellDoubleClick);

            this.txtProductName = MakeAdminTxt("Product Name", new System.Drawing.Point(10, 10), 200);
            this.txtProductDesc = MakeAdminTxt("Description", new System.Drawing.Point(215, 10), 200);
            this.txtProductPrice = MakeAdminTxt("Price", new System.Drawing.Point(420, 10), 80);
            this.txtProductStock = MakeAdminTxt("Stock", new System.Drawing.Point(505, 10), 60);

            this.cmbProductStatus = MakeAdminCmb(new System.Drawing.Point(570, 10), 140);
            this.cmbProductStatus.Items.AddRange(new object[] { "Available", "Out of Stock" });
            this.cmbProductStatus.SelectedIndex = 0;

            this.cmbProductCategory = MakeAdminCmb(new System.Drawing.Point(10, 50), 200);
            this.cmbProductSeller = MakeAdminCmb(new System.Drawing.Point(215, 50), 200);

            this.btnAddProduct = MakeAdminBtn("➕ Add",
                System.Drawing.Color.FromArgb(34, 139, 34),
                new System.Drawing.Point(425, 48), new System.Drawing.Size(105, 30));
            this.btnSaveEditProduct = MakeAdminBtn("✏ Save Edit",
                System.Drawing.Color.FromArgb(70, 130, 180),
                new System.Drawing.Point(425, 48), new System.Drawing.Size(105, 30));
            this.btnDeleteProduct = MakeAdminBtn("🗑 Delete",
                System.Drawing.Color.FromArgb(180, 50, 50),
                new System.Drawing.Point(535, 48), new System.Drawing.Size(105, 30));

            this.btnSaveEditProduct.Visible = false;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            this.btnSaveEditProduct.Click += new System.EventHandler(this.btnSaveEditProduct_Click);
            this.btnDeleteProduct.Click += new System.EventHandler(this.btnDeleteProduct_Click);

            this.tabProducts.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.txtProductName,  this.txtProductDesc,  this.txtProductPrice,
                this.txtProductStock, this.cmbProductStatus, this.cmbProductCategory,
                this.cmbProductSeller, this.btnAddProduct,  this.btnSaveEditProduct,
                this.btnDeleteProduct, this.dgvProducts
            });

            // ORDERS TAB
            this.tabOrders.Text = "  Orders  ";
            SetupGrid(this.dgvOrders,
                new System.Drawing.Point(10, 50),
                new System.Drawing.Size(1010, 500));

            this.cmbOrderStatus = MakeAdminCmb(new System.Drawing.Point(10, 12), 180);
            this.cmbOrderStatus.Items.AddRange(new object[]
                { "Pending", "Processing", "Shipped", "Delivered", "Cancelled" });
            this.cmbOrderStatus.SelectedIndex = 0;

            this.btnUpdateOrderStatus = MakeAdminBtn("✏ Update Status",
                System.Drawing.Color.FromArgb(70, 130, 180),
                new System.Drawing.Point(200, 10), new System.Drawing.Size(150, 30));
            this.btnDeleteOrder = MakeAdminBtn("🗑 Delete Order",
                System.Drawing.Color.FromArgb(180, 50, 50),
                new System.Drawing.Point(360, 10), new System.Drawing.Size(130, 30));

            this.btnUpdateOrderStatus.Click += new System.EventHandler(this.btnUpdateOrderStatus_Click);
            this.btnDeleteOrder.Click += new System.EventHandler(this.btnDeleteOrder_Click);

            this.tabOrders.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.cmbOrderStatus, this.btnUpdateOrderStatus,
                this.btnDeleteOrder, this.dgvOrders
            });

            // PAYMENTS TAB
            this.tabPayments.Text = "  Payments  ";
            SetupGrid(this.dgvPayments,
                new System.Drawing.Point(10, 50),
                new System.Drawing.Size(1010, 500));

            this.cmbPaymentStatus = MakeAdminCmb(new System.Drawing.Point(10, 12), 160);
            this.cmbPaymentStatus.Items.AddRange(new object[]
                { "Pending", "Completed", "Refunded" });
            this.cmbPaymentStatus.SelectedIndex = 0;

            this.btnUpdatePayment = MakeAdminBtn("✏ Update Status",
                System.Drawing.Color.FromArgb(70, 130, 180),
                new System.Drawing.Point(180, 10), new System.Drawing.Size(150, 30));
            this.btnDeletePayment = MakeAdminBtn("🗑 Delete",
                System.Drawing.Color.FromArgb(180, 50, 50),
                new System.Drawing.Point(340, 10), new System.Drawing.Size(110, 30));

            this.btnUpdatePayment.Click += new System.EventHandler(this.btnUpdatePayment_Click);
            this.btnDeletePayment.Click += new System.EventHandler(this.btnDeletePayment_Click);

            this.tabPayments.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.cmbPaymentStatus, this.btnUpdatePayment,
                this.btnDeletePayment, this.dgvPayments
            });

            // SHIPMENTS TAB
            this.tabShipments.Text = "  Shipments  ";
            SetupGrid(this.dgvShipments,
                new System.Drawing.Point(10, 50),
                new System.Drawing.Size(1010, 500));

            this.cmbShipmentStatus = MakeAdminCmb(new System.Drawing.Point(10, 12), 190);
            this.cmbShipmentStatus.Items.AddRange(new object[]
                { "Preparing", "Not Shipped", "In Transit", "Delivered", "Returned" });
            this.cmbShipmentStatus.SelectedIndex = 0;

            this.btnUpdateShipment = MakeAdminBtn("✏ Update Status",
                System.Drawing.Color.FromArgb(70, 130, 180),
                new System.Drawing.Point(210, 10), new System.Drawing.Size(150, 30));
            this.btnDeleteShipment = MakeAdminBtn("🗑 Delete",
                System.Drawing.Color.FromArgb(180, 50, 50),
                new System.Drawing.Point(370, 10), new System.Drawing.Size(110, 30));

            this.btnUpdateShipment.Click += new System.EventHandler(this.btnUpdateShipment_Click);
            this.btnDeleteShipment.Click += new System.EventHandler(this.btnDeleteShipment_Click);

            this.tabShipments.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.cmbShipmentStatus, this.btnUpdateShipment,
                this.btnDeleteShipment, this.dgvShipments
            });

            // REVIEWS TAB
            this.tabReviews.Text = "  Reviews  ";
            SetupGrid(this.dgvReviews,
                new System.Drawing.Point(10, 50),
                new System.Drawing.Size(1010, 500));

            this.btnDeleteReview = MakeAdminBtn("🗑 Delete Review",
                System.Drawing.Color.FromArgb(180, 50, 50),
                new System.Drawing.Point(10, 12), new System.Drawing.Size(150, 30));
            this.btnRefreshReviews = MakeAdminBtn("🔄 Refresh",
                System.Drawing.Color.FromArgb(100, 100, 100),
                new System.Drawing.Point(170, 12), new System.Drawing.Size(100, 30));

            this.btnDeleteReview.Click += new System.EventHandler(this.btnDeleteReview_Click);
            this.btnRefreshReviews.Click += new System.EventHandler(this.btnRefreshReviews_Click);

            this.tabReviews.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.btnDeleteReview, this.btnRefreshReviews, this.dgvReviews
            });

            
            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblDashTitle, this.btnLogout, this.tabAdmin
            });
        }
    }
}
