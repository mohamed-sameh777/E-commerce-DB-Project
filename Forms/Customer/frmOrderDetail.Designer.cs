namespace ECommerceApp.Forms.Customer
{
    partial class frmOrderDetail
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblItemsHeader;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.Panel pnlShipment;
        private System.Windows.Forms.Label lblShipHeader;
        private System.Windows.Forms.Label lblTracking;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblShipDate;
        private System.Windows.Forms.Label lblAddress;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblItemsHeader = new System.Windows.Forms.Label();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.pnlShipment = new System.Windows.Forms.Panel();
            this.lblShipHeader = new System.Windows.Forms.Label();
            this.lblTracking = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblShipDate = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();

            this.Text = "Order Details";
            this.Size = new System.Drawing.Size(720, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;

            this.lblTitle.Text = "Order Details";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 30, 80);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);

            this.lblItemsHeader.Text = "Order Items:";
            this.lblItemsHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblItemsHeader.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblItemsHeader.AutoSize = true;
            this.lblItemsHeader.Location = new System.Drawing.Point(20, 50);

            this.dgvItems.Location = new System.Drawing.Point(10, 72);
            this.dgvItems.Size = new System.Drawing.Size(685, 210);
            this.dgvItems.ReadOnly = true;
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvItems.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvItems.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 248, 255);

            this.pnlShipment.Location = new System.Drawing.Point(10, 295);
            this.pnlShipment.Size = new System.Drawing.Size(685, 185);
            this.pnlShipment.BackColor = System.Drawing.Color.FromArgb(245, 245, 252);
            this.pnlShipment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.lblShipHeader.Text = "📦 Shipment & Tracking";
            this.lblShipHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblShipHeader.ForeColor = System.Drawing.Color.FromArgb(30, 30, 80);
            this.lblShipHeader.AutoSize = true;
            this.lblShipHeader.Location = new System.Drawing.Point(12, 10);

            this.lblTracking.Text = "";
            this.lblTracking.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTracking.ForeColor = System.Drawing.Color.FromArgb(30, 30, 80);
            this.lblTracking.AutoSize = true;
            this.lblTracking.Location = new System.Drawing.Point(12, 38);

            this.lblStatus.Text = "";
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(30, 30, 80);
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(12, 66);

            this.lblShipDate.Text = "";
            this.lblShipDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblShipDate.ForeColor = System.Drawing.Color.FromArgb(30, 30, 80);
            this.lblShipDate.AutoSize = true;
            this.lblShipDate.Location = new System.Drawing.Point(12, 94);

            this.lblAddress.Text = "";
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(30, 30, 80);
            this.lblAddress.AutoSize = true;
            this.lblAddress.Location = new System.Drawing.Point(12, 122);

            this.pnlShipment.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblShipHeader, this.lblTracking,
                this.lblStatus, this.lblShipDate, this.lblAddress
            });

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblTitle, this.lblItemsHeader, this.dgvItems, this.pnlShipment
            });
        }
    }
}