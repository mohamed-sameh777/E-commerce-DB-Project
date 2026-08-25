namespace ECommerceApp
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnCustomer;
        private System.Windows.Forms.Button btnAdmin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnCustomer = new System.Windows.Forms.Button();
            this.btnAdmin = new System.Windows.Forms.Button();

            this.Text = "E-Commerce System";
            this.Size = new System.Drawing.Size(420, 320);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.lblTitle.Text = "🛒 E-Commerce System";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 30, 80);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(55, 40);

            this.btnCustomer.Text = "🛍  Customer Login / Register";
            this.btnCustomer.Size = new System.Drawing.Size(240, 50);
            this.btnCustomer.Location = new System.Drawing.Point(90, 120);
            this.btnCustomer.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.btnCustomer.ForeColor = System.Drawing.Color.White;
            this.btnCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomer.FlatAppearance.BorderSize = 0;
            this.btnCustomer.Click += new System.EventHandler(this.btnCustomer_Click);

            this.btnAdmin.Text = "🔧  Admin Panel";
            this.btnAdmin.Size = new System.Drawing.Size(240, 50);
            this.btnAdmin.Location = new System.Drawing.Point(90, 185);
            this.btnAdmin.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.btnAdmin.ForeColor = System.Drawing.Color.White;
            this.btnAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdmin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdmin.FlatAppearance.BorderSize = 0;
            this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblTitle, this.btnCustomer, this.btnAdmin
            });
        }
    }
}