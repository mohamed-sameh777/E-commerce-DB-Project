using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ECommerceApp.Helpers;

namespace ECommerceApp.Forms.Customer
{
    public partial class frmCheckout : Form
    {
        private readonly DataTable _cartItems;

        public frmCheckout(DataTable cartItems)
        {
            _cartItems = cartItems;
            InitializeComponent();
            dgvSummary.DataSource = _cartItems;
            LoadAddresses();
            CalculateTotal();
        }

        private void LoadAddresses()
        {
            cmbAddress.Items.Clear();
            var dt = DBHelper.ExecuteQuery("GetAddressByCustomer",
                new SqlParameter("@CustomerID", Session.CustomerID));
            foreach (DataRow row in dt.Rows)
            {
                string lbl = $"{row["StreetName"]}, Bldg {row["BuildingNumber"]}, " +
                             $"Apt {row["ApartmentNumber"]}, {row["City"]}";
                cmbAddress.Items.Add(new AddrItem(Convert.ToInt32(row["AddressID"]), lbl));
            }
            if (cmbAddress.Items.Count > 0) cmbAddress.SelectedIndex = 0;
        }

        private void CalculateTotal()
        {
            decimal total = 0;
            foreach (DataRow r in _cartItems.Rows)
                total += Convert.ToDecimal(r["LineTotal"]);
            lblTotal.Text = $"Order Total:  EGP {total:N2}";
        }

        private void btnAddAddress_Click(object sender, EventArgs e)
        {
            new frmAddAddress().ShowDialog();
            LoadAddresses();
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedItem == null)
            { MessageBox.Show("Please select or add a shipping address."); return; }

            if (MessageBox.Show("Confirm and place this order?", "Confirm Order",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            int addrID = ((AddrItem)cmbAddress.SelectedItem).ID;
            string payment = cmbPayment.SelectedItem.ToString().Trim();
            // default to Pending so the variable is always assigned
            string payStatus = "Pending";

            if (payment.Equals("COD", StringComparison.OrdinalIgnoreCase))
                payStatus = "Pending";
            else if (payment.Equals("Visa", StringComparison.OrdinalIgnoreCase))
                payStatus = "Completed";

            try
            {
                //create Order
                int orderID = DBHelper.GetNextID("Order", "OrderID");
                DBHelper.ExecuteNonQuery("AddOrder",
                    new SqlParameter("@OrderID", orderID),
                    new SqlParameter("@CustomerID", Session.CustomerID),
                    new SqlParameter("@Status", "Pending"));

                //Aadd Order Items (also ye2alel stock)
                int itemNo = 1;
                foreach (DataRow row in _cartItems.Rows)
                {
                    DBHelper.ExecuteNonQuery("AddOrderItem",
                        new SqlParameter("@OrderID", orderID),
                        new SqlParameter("@ItemNo", itemNo++),
                        new SqlParameter("@Quantity", Convert.ToInt32(row["Quantity"])),
                        new SqlParameter("@UnitPrice", Convert.ToDecimal(row["UnitPrice"])),
                        new SqlParameter("@ProductID", Convert.ToInt32(row["ProductID"])));
                }

                // Payment
                decimal total = 0;
                foreach (DataRow row in _cartItems.Rows)
                    total += Convert.ToDecimal(row["LineTotal"]);

                int payID = DBHelper.GetNextID("Payment", "PaymentID");
                DBHelper.ExecuteNonQuery("AddPayment",
                    new SqlParameter("@PaymentID", payID),
                    new SqlParameter("@OrderID", orderID),
                    new SqlParameter("@Amount", total),
                    new SqlParameter("@Status", payStatus));

                //create Shipment
                int shipID = DBHelper.GetNextID("Shipment", "ShipmentID");
                string tracking = "TRK" + System.DateTime.Now.Ticks.ToString()[..10];
                DBHelper.ExecuteNonQuery("AddShipment",
                    new SqlParameter("@ShipmentID", shipID),
                    new SqlParameter("@OrderID", orderID),
                    new SqlParameter("@DeliveryStatus", "Not Shipped"),
                    new SqlParameter("@TrackingNumber", tracking),
                    new SqlParameter("@Date", System.DateTime.Now),
                    new SqlParameter("@AddressID", addrID));

                //clear old cart, create fresh empty one
                DBHelper.ExecuteNonQuery("DeleteShoppingCart",
                    new SqlParameter("@CartID", Session.CartID));
                int newCart = DBHelper.GetNextID("ShoppingCart", "CartID");
                DBHelper.ExecuteNonQuery("AddShoppingCart",
                    new SqlParameter("@CartID", newCart),
                    new SqlParameter("@CustomerID", Session.CustomerID));
                Session.CartID = newCart;

                MessageBox.Show(
                    $"✅ Order #{orderID} placed!\n\nTracking Number: {tracking}",
                    "Order Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (System.Exception ex)
            { MessageBox.Show("Error placing order: " + ex.Message); }
        }
    }

    public class AddrItem
    {
        public int ID { get; }
        public string Label { get; }
        public AddrItem(int id, string label) { ID = id; Label = label; }
        public override string ToString() => Label;
    }
}