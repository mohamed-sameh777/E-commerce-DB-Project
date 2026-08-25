using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ECommerceApp.Helpers;

namespace ECommerceApp.Forms.Customer
{
    public partial class frmCustomerLogin : Form
    {
        public frmCustomerLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtLoginEmail.Text.Trim();
            string pass = txtLoginPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            { MessageBox.Show("Please enter email and password.", "Login"); return; }

            DataTable dt = DBHelper.ExecuteQuery("GetCustomerByEmail",
                new SqlParameter("@Email", email));

            if (dt.Rows.Count == 0)
            { MessageBox.Show("Email not found.", "Login"); return; }

            DataRow row = dt.Rows[0];
            if (row["Password"].ToString() != pass)
            { MessageBox.Show("Incorrect password.", "Login"); return; }

            Session.CustomerID = Convert.ToInt32(row["CustomerID"]);
            Session.CustomerFullName = row["Fname"] + " " + row["Lname"];
            EnsureCart();

            new frmCustomerDashboard().Show();
            this.Hide();
        }

        private void EnsureCart()
        {
            int? existing = DBHelper.GetCartIDForCustomer(Session.CustomerID);
            if (existing.HasValue)
                Session.CartID = existing.Value;
            else
            {
                int newID = DBHelper.GetNextID("ShoppingCart", "CartID");
                DBHelper.ExecuteNonQuery("AddShoppingCart",
                    new SqlParameter("@CartID", newID),
                    new SqlParameter("@CustomerID", Session.CustomerID));
                Session.CartID = newID;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fname = txtRegFname.Text.Trim();
            string mname = txtRegMname.Text.Trim();
            string lname = txtRegLname.Text.Trim();
            string email = txtRegEmail.Text.Trim();
            string phone = txtRegPhone.Text.Trim();
            string pass = txtRegPassword.Text;

            if (string.IsNullOrEmpty(fname) || string.IsNullOrEmpty(lname) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            { MessageBox.Show("First name, last name, email and password are required."); return; }

            try
            {
                int newID = DBHelper.GetNextID("Customer", "CustomerID");
                DBHelper.ExecuteNonQuery("AddCustomer",
                    new SqlParameter("@CustomerID", newID),
                    new SqlParameter("@Fname", fname),
                    new SqlParameter("@Mname", string.IsNullOrEmpty(mname) ? DBNull.Value : (object)mname),
                    new SqlParameter("@Lname", lname),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@PhoneNumber", string.IsNullOrEmpty(phone) ? DBNull.Value : (object)phone),
                    new SqlParameter("@Password", pass));

                MessageBox.Show("Account created! Please log in.", "Success");
                tabControl.SelectedIndex = 0;
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            { MessageBox.Show("This email is already registered."); }
            catch (Exception ex)
            { MessageBox.Show("Error: " + ex.Message); }
        }

        private void frmCustomerLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!Session.IsLoggedIn)
                Application.OpenForms["frmMain"]?.Show();
        }
    }
}