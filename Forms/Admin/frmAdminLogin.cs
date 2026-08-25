using System;
using System.Windows.Forms;

namespace ECommerceApp.Forms.Admin
{
    public partial class frmAdminLogin : Form
    {
        private const string ADMIN_USER = "admin";
        private const string ADMIN_PASS = "admin123";

        public frmAdminLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text == ADMIN_USER && txtPass.Text == ADMIN_PASS)
            {
                new frmAdminDashboard().Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid credentials.", "Admin Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPass.Clear();
            }
        }

        private void frmAdminLogin_FormClosed(object sender, FormClosedEventArgs e)
        {

            Application.OpenForms["frmMain"]?.Show();
        }
    }
}