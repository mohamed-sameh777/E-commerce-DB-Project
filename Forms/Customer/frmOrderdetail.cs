using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ECommerceApp.Helpers;

namespace ECommerceApp.Forms.Customer
{
    public partial class frmOrderDetail : Form
    {
        private readonly int _orderID;

        public frmOrderDetail(int orderID)
        {
            _orderID = orderID;
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            this.Text = $"Order #{_orderID} — Details";
            lblTitle.Text = $"Order #{_orderID} — Details";

            // Columns returned: ItemNo, ProductName, Quantity, UnitPrice, Total
            dgvItems.DataSource = DBHelper.ExecuteQuery("GetOrderItemsByOrder",
                new SqlParameter("@OrderID", _orderID));

            var dt = DBHelper.ExecuteQuery("GetShipmentByOrder",
                new SqlParameter("@OrderID", _orderID));

            if (dt.Rows.Count > 0)
            {
                DataRow s = dt.Rows[0];
                lblTracking.Text = $"Tracking #:        {s["TrackingNumber"]}";
                lblStatus.Text = $"Delivery Status:   {s["DeliveryStatus"]}";
                lblShipDate.Text = $"Ship Date:         {Convert.ToDateTime(s["Date"]):dd MMM yyyy}";
                lblAddress.Text = $"Address:           {s["StreetName"]}, Bldg {s["BuildingNumber"]}, Apt {s["ApartmentNumber"]}, {s["City"]}";
            }
            else
            {
                lblTracking.Text = "No shipment record yet.";
                lblStatus.Text = "";
                lblShipDate.Text = "";
                lblAddress.Text = "";
            }
        }
    }
}