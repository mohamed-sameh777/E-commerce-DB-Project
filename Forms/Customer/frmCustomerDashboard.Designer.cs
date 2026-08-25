namespace ECommerceApp.Forms.Customer
{
    partial class frmCustomerDashboard
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnCart;
        private System.Windows.Forms.Button btnOrders;
        private System.Windows.Forms.Button btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblWelcome = new Label();
            btnBrowse = new Button();
            btnCart = new Button();
            btnOrders = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(30, 30, 80);
            lblWelcome.Location = new Point(30, 30);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(152, 30);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome! 👋";
            // 
            // btnBrowse
            // 
            btnBrowse.BackColor = Color.FromArgb(70, 130, 180);
            btnBrowse.Cursor = Cursors.Hand;
            btnBrowse.FlatAppearance.BorderSize = 0;
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBrowse.ForeColor = Color.White;
            btnBrowse.Location = new Point(90, 100);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Padding = new Padding(12, 0, 0, 0);
            btnBrowse.Size = new Size(240, 52);
            btnBrowse.TabIndex = 1;
            btnBrowse.Text = "🛍   Browse Products";
            btnBrowse.TextAlign = ContentAlignment.MiddleLeft;
            btnBrowse.UseVisualStyleBackColor = false;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // btnCart
            // 
            btnCart.BackColor = Color.FromArgb(220, 130, 20);
            btnCart.Cursor = Cursors.Hand;
            btnCart.FlatAppearance.BorderSize = 0;
            btnCart.FlatStyle = FlatStyle.Flat;
            btnCart.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCart.ForeColor = Color.White;
            btnCart.Location = new Point(90, 165);
            btnCart.Name = "btnCart";
            btnCart.Padding = new Padding(12, 0, 0, 0);
            btnCart.Size = new Size(240, 52);
            btnCart.TabIndex = 2;
            btnCart.Text = "\U0001f6d2   My Cart";
            btnCart.TextAlign = ContentAlignment.MiddleLeft;
            btnCart.UseVisualStyleBackColor = false;
            btnCart.Click += btnCart_Click;
            // 
            // btnOrders
            // 
            btnOrders.BackColor = Color.FromArgb(34, 139, 34);
            btnOrders.Cursor = Cursors.Hand;
            btnOrders.FlatAppearance.BorderSize = 0;
            btnOrders.FlatStyle = FlatStyle.Flat;
            btnOrders.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnOrders.ForeColor = Color.White;
            btnOrders.Location = new Point(90, 230);
            btnOrders.Name = "btnOrders";
            btnOrders.Padding = new Padding(12, 0, 0, 0);
            btnOrders.Size = new Size(240, 52);
            btnOrders.TabIndex = 3;
            btnOrders.Text = "📦   My Orders";
            btnOrders.TextAlign = ContentAlignment.MiddleLeft;
            btnOrders.UseVisualStyleBackColor = false;
            btnOrders.Click += btnOrders_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(180, 50, 50);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(90, 315);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(12, 0, 0, 0);
            btnLogout.Size = new Size(240, 52);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "🚪   Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // frmCustomerDashboard
            // 
            BackColor = Color.White;
            ClientSize = new Size(467, 436);
            Controls.Add(lblWelcome);
            Controls.Add(btnBrowse);
            Controls.Add(btnCart);
            Controls.Add(btnOrders);
            Controls.Add(btnLogout);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmCustomerDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer Dashboard";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}