using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ECommerceApp.Helpers;

namespace ECommerceApp.Forms.Customer
{
    public partial class frmAddAddress : Form
    {
        public frmAddAddress()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCity.Text) ||
                string.IsNullOrWhiteSpace(txtStreet.Text))
            { MessageBox.Show("City and Street Name are required."); return; }

            int id = DBHelper.GetNextID("Address", "AddressID");
            int apt = int.TryParse(txtApartment.Text, out int a) ? a : 0;
            int flr = int.TryParse(txtFloor.Text, out int f) ? f : 0;
            int bld = int.TryParse(txtBuilding.Text, out int b) ? b : 0;

            DBHelper.ExecuteNonQuery("AddAddress",
                new SqlParameter("@AddressID", id),
                new SqlParameter("@CustomerID", Session.CustomerID),
                new SqlParameter("@ApartmentNumber", apt),
                new SqlParameter("@FloorNumber", flr),
                new SqlParameter("@PostalCode", txtPostal.Text.Trim()),
                new SqlParameter("@City", txtCity.Text.Trim()),
                new SqlParameter("@StreetName", txtStreet.Text.Trim()),
                new SqlParameter("@BuildingNumber", bld));

            MessageBox.Show("Address saved! ✅");
            this.Close();
        }
    }
}