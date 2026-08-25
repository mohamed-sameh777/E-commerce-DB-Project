namespace ECommerceApp.Forms.Customer
{
    partial class frmCustomerLogin
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabLogin;
        private System.Windows.Forms.TabPage tabRegister;

        private System.Windows.Forms.Label lblLoginEmail;
        private System.Windows.Forms.Label lblLoginPassword;
        private System.Windows.Forms.TextBox txtLoginEmail;
        private System.Windows.Forms.TextBox txtLoginPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblLoginNote;

        private System.Windows.Forms.Label lblRegFname;
        private System.Windows.Forms.Label lblRegMname;
        private System.Windows.Forms.Label lblRegLname;
        private System.Windows.Forms.Label lblRegEmail;
        private System.Windows.Forms.Label lblRegPhone;
        private System.Windows.Forms.Label lblRegPassword;
        private System.Windows.Forms.TextBox txtRegFname;
        private System.Windows.Forms.TextBox txtRegMname;
        private System.Windows.Forms.TextBox txtRegLname;
        private System.Windows.Forms.TextBox txtRegEmail;
        private System.Windows.Forms.TextBox txtRegPhone;
        private System.Windows.Forms.TextBox txtRegPassword;
        private System.Windows.Forms.Button btnRegister;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabLogin = new System.Windows.Forms.TabPage();
            this.tabRegister = new System.Windows.Forms.TabPage();
            this.lblLoginEmail = new System.Windows.Forms.Label();
            this.lblLoginPassword = new System.Windows.Forms.Label();
            this.txtLoginEmail = new System.Windows.Forms.TextBox();
            this.txtLoginPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblLoginNote = new System.Windows.Forms.Label();
            this.lblRegFname = new System.Windows.Forms.Label();
            this.lblRegMname = new System.Windows.Forms.Label();
            this.lblRegLname = new System.Windows.Forms.Label();
            this.lblRegEmail = new System.Windows.Forms.Label();
            this.lblRegPhone = new System.Windows.Forms.Label();
            this.lblRegPassword = new System.Windows.Forms.Label();
            this.txtRegFname = new System.Windows.Forms.TextBox();
            this.txtRegMname = new System.Windows.Forms.TextBox();
            this.txtRegLname = new System.Windows.Forms.TextBox();
            this.txtRegEmail = new System.Windows.Forms.TextBox();
            this.txtRegPhone = new System.Windows.Forms.TextBox();
            this.txtRegPassword = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();

            this.Text = "Customer — Login / Register";
            this.Size = new System.Drawing.Size(460, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmCustomerLogin_FormClosed);

            // ── tabControl
            this.tabControl.Location = new System.Drawing.Point(10, 10);
            this.tabControl.Size = new System.Drawing.Size(425, 500);
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControl.TabPages.Add(this.tabLogin);
            this.tabControl.TabPages.Add(this.tabRegister);

            // ── LOGIN TAB
            this.tabLogin.Text = "   Login   ";
            this.tabLogin.BackColor = System.Drawing.Color.White;

            this.lblLoginEmail.Text = "Email Address";
            this.lblLoginEmail.Location = new System.Drawing.Point(50, 40);
            this.lblLoginEmail.AutoSize = true;
            this.lblLoginEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLoginEmail.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);

            this.txtLoginEmail.PlaceholderText = "e.g. name@email.com";
            this.txtLoginEmail.Location = new System.Drawing.Point(50, 62);
            this.txtLoginEmail.Size = new System.Drawing.Size(310, 28);
            this.txtLoginEmail.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.lblLoginPassword.Text = "Password";
            this.lblLoginPassword.Location = new System.Drawing.Point(50, 105);
            this.lblLoginPassword.AutoSize = true;
            this.lblLoginPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLoginPassword.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);

            this.txtLoginPassword.PlaceholderText = "••••••••";
            this.txtLoginPassword.PasswordChar = '*';
            this.txtLoginPassword.Location = new System.Drawing.Point(50, 127);
            this.txtLoginPassword.Size = new System.Drawing.Size(310, 28);
            this.txtLoginPassword.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.btnLogin.Text = "Login";
            this.btnLogin.Location = new System.Drawing.Point(50, 190);
            this.btnLogin.Size = new System.Drawing.Size(310, 48);
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(70, 130, 180);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.lblLoginNote.Text = "Don't have an account? Switch to the Register tab.";
            this.lblLoginNote.Location = new System.Drawing.Point(50, 255);
            this.lblLoginNote.AutoSize = true;
            this.lblLoginNote.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblLoginNote.ForeColor = System.Drawing.Color.Gray;

            this.tabLogin.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblLoginEmail, this.txtLoginEmail,
                this.lblLoginPassword, this.txtLoginPassword,
                this.btnLogin, this.lblLoginNote
            });

            // ── REGISTER TAB
            this.tabRegister.Text = "   Register   ";
            this.tabRegister.BackColor = System.Drawing.Color.White;

            this.lblRegFname.Text = "First Name *"; this.lblRegFname.Location = new System.Drawing.Point(50, 20); this.lblRegFname.AutoSize = true; this.lblRegFname.Font = new System.Drawing.Font("Segoe UI", 9F); this.lblRegFname.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);
            this.txtRegFname.PlaceholderText = "Required"; this.txtRegFname.Location = new System.Drawing.Point(50, 42); this.txtRegFname.Size = new System.Drawing.Size(310, 28); this.txtRegFname.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.lblRegMname.Text = "Middle Name"; this.lblRegMname.Location = new System.Drawing.Point(50, 82); this.lblRegMname.AutoSize = true; this.lblRegMname.Font = new System.Drawing.Font("Segoe UI", 9F); this.lblRegMname.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);
            this.txtRegMname.PlaceholderText = "Optional"; this.txtRegMname.Location = new System.Drawing.Point(50, 104); this.txtRegMname.Size = new System.Drawing.Size(310, 28); this.txtRegMname.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.lblRegLname.Text = "Last Name *"; this.lblRegLname.Location = new System.Drawing.Point(50, 144); this.lblRegLname.AutoSize = true; this.lblRegLname.Font = new System.Drawing.Font("Segoe UI", 9F); this.lblRegLname.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);
            this.txtRegLname.PlaceholderText = "Required"; this.txtRegLname.Location = new System.Drawing.Point(50, 166); this.txtRegLname.Size = new System.Drawing.Size(310, 28); this.txtRegLname.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.lblRegEmail.Text = "Email *"; this.lblRegEmail.Location = new System.Drawing.Point(50, 206); this.lblRegEmail.AutoSize = true; this.lblRegEmail.Font = new System.Drawing.Font("Segoe UI", 9F); this.lblRegEmail.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);
            this.txtRegEmail.PlaceholderText = "Required"; this.txtRegEmail.Location = new System.Drawing.Point(50, 228); this.txtRegEmail.Size = new System.Drawing.Size(310, 28); this.txtRegEmail.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.lblRegPhone.Text = "Phone Number"; this.lblRegPhone.Location = new System.Drawing.Point(50, 268); this.lblRegPhone.AutoSize = true; this.lblRegPhone.Font = new System.Drawing.Font("Segoe UI", 9F); this.lblRegPhone.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);
            this.txtRegPhone.PlaceholderText = "Optional"; this.txtRegPhone.Location = new System.Drawing.Point(50, 290); this.txtRegPhone.Size = new System.Drawing.Size(310, 28); this.txtRegPhone.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.lblRegPassword.Text = "Password *"; this.lblRegPassword.Location = new System.Drawing.Point(50, 330); this.lblRegPassword.AutoSize = true; this.lblRegPassword.Font = new System.Drawing.Font("Segoe UI", 9F); this.lblRegPassword.ForeColor = System.Drawing.Color.FromArgb(70, 70, 70);
            this.txtRegPassword.PlaceholderText = "Required"; this.txtRegPassword.PasswordChar = '*'; this.txtRegPassword.Location = new System.Drawing.Point(50, 352); this.txtRegPassword.Size = new System.Drawing.Size(310, 28); this.txtRegPassword.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.btnRegister.Text = "Create Account";
            this.btnRegister.Location = new System.Drawing.Point(50, 398);
            this.btnRegister.Size = new System.Drawing.Size(310, 48);
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            this.tabRegister.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblRegFname, this.txtRegFname,
                this.lblRegMname, this.txtRegMname,
                this.lblRegLname, this.txtRegLname,
                this.lblRegEmail, this.txtRegEmail,
                this.lblRegPhone, this.txtRegPhone,
                this.lblRegPassword, this.txtRegPassword,
                this.btnRegister
            });

            this.Controls.Add(this.tabControl);
        }
    }
}