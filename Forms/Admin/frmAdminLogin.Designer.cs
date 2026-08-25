namespace ECommerceApp.Forms.Admin
{
    partial class frmAdminLogin
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Button btnLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();

            this.Text = "Admin Login";
            this.Size = new System.Drawing.Size(380, 290);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmAdminLogin_FormClosed);

            this.lblTitle.Text = "🔧 Admin Panel";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 30, 80);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(110, 28);

            this.txtUser.PlaceholderText = "Username";
            this.txtUser.Location = new System.Drawing.Point(50, 90);
            this.txtUser.Size = new System.Drawing.Size(270, 30);
            this.txtUser.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtPass.PlaceholderText = "Password";
            this.txtPass.PasswordChar = '*';
            this.txtPass.Location = new System.Drawing.Point(50, 140);
            this.txtPass.Size = new System.Drawing.Size(270, 30);
            this.txtPass.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.btnLogin.Text = "Login as Admin";
            this.btnLogin.Location = new System.Drawing.Point(50, 195);
            this.btnLogin.Size = new System.Drawing.Size(270, 48);
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblTitle, this.txtUser, this.txtPass, this.btnLogin
            });
        }
    }
}
