namespace ECommerceApp.Forms.Customer
{
    partial class frmCheckout
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvSummary;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel pnlSep;
        private System.Windows.Forms.Label lblAddressHeader;
        private System.Windows.Forms.ComboBox cmbAddress;
        private System.Windows.Forms.Button btnAddAddress;
        private System.Windows.Forms.Label lblPaymentHeader;
        private System.Windows.Forms.ComboBox cmbPayment;
        private System.Windows.Forms.Button btnPlaceOrder;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            lblTitle = new Label();
            dgvSummary = new DataGridView();
            lblTotal = new Label();
            pnlSep = new Panel();
            lblAddressHeader = new Label();
            cmbAddress = new ComboBox();
            btnAddAddress = new Button();
            lblPaymentHeader = new Label();
            cmbPayment = new ComboBox();
            btnPlaceOrder = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSummary).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 30, 80);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(237, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "\U0001f9fe Order Summary";
            // 
            // dgvSummary
            // 
            dgvSummary.AllowUserToAddRows = false;
            dgvSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSummary.BackgroundColor = Color.White;
            dgvSummary.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSummary.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSummary.ColumnHeadersHeight = 29;
            dgvSummary.Font = new Font("Segoe UI", 9F);
            dgvSummary.Location = new Point(10, 50);
            dgvSummary.Name = "dgvSummary";
            dgvSummary.ReadOnly = true;
            dgvSummary.RowHeadersVisible = false;
            dgvSummary.RowHeadersWidth = 51;
            dgvSummary.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSummary.Size = new Size(665, 220);
            dgvSummary.TabIndex = 1;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(30, 30, 80);
            lblTotal.Location = new Point(20, 278);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(220, 28);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Order Total:  EGP 0.00";
            // 
            // pnlSep
            // 
            pnlSep.BackColor = Color.FromArgb(220, 220, 230);
            pnlSep.Location = new Point(10, 310);
            pnlSep.Name = "pnlSep";
            pnlSep.Size = new Size(665, 1);
            pnlSep.TabIndex = 3;
            // 
            // lblAddressHeader
            // 
            lblAddressHeader.AutoSize = true;
            lblAddressHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAddressHeader.ForeColor = Color.FromArgb(60, 60, 60);
            lblAddressHeader.Location = new Point(20, 320);
            lblAddressHeader.Name = "lblAddressHeader";
            lblAddressHeader.Size = new Size(181, 23);
            lblAddressHeader.TabIndex = 4;
            lblAddressHeader.Text = "📍 Shipping Address";
            // 
            // cmbAddress
            // 
            cmbAddress.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAddress.Font = new Font("Segoe UI", 9F);
            cmbAddress.Location = new Point(20, 345);
            cmbAddress.Name = "cmbAddress";
            cmbAddress.Size = new Size(430, 28);
            cmbAddress.TabIndex = 5;
            // 
            // btnAddAddress
            // 
            btnAddAddress.BackColor = Color.FromArgb(70, 130, 180);
            btnAddAddress.Cursor = Cursors.Hand;
            btnAddAddress.FlatAppearance.BorderSize = 0;
            btnAddAddress.FlatStyle = FlatStyle.Flat;
            btnAddAddress.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddAddress.ForeColor = Color.White;
            btnAddAddress.Location = new Point(465, 343);
            btnAddAddress.Name = "btnAddAddress";
            btnAddAddress.Size = new Size(130, 30);
            btnAddAddress.TabIndex = 6;
            btnAddAddress.Text = "+ New Address";
            btnAddAddress.UseVisualStyleBackColor = false;
            btnAddAddress.Click += btnAddAddress_Click;
            // 
            // lblPaymentHeader
            // 
            lblPaymentHeader.AutoSize = true;
            lblPaymentHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPaymentHeader.ForeColor = Color.FromArgb(60, 60, 60);
            lblPaymentHeader.Location = new Point(20, 385);
            lblPaymentHeader.Name = "lblPaymentHeader";
            lblPaymentHeader.Size = new Size(164, 23);
            lblPaymentHeader.TabIndex = 7;
            lblPaymentHeader.Text = "💳 Payment Status";
            // 
            // cmbPayment
            // 
            cmbPayment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPayment.Font = new Font("Segoe UI", 9F);
            cmbPayment.Items.AddRange(new object[] { "Visa", "COD" });
            cmbPayment.Location = new Point(20, 408);
            cmbPayment.Name = "cmbPayment";
            cmbPayment.Size = new Size(200, 28);
            cmbPayment.TabIndex = 8;
            // 
            // btnPlaceOrder
            // 
            btnPlaceOrder.BackColor = Color.FromArgb(34, 139, 34);
            btnPlaceOrder.Cursor = Cursors.Hand;
            btnPlaceOrder.FlatAppearance.BorderSize = 0;
            btnPlaceOrder.FlatStyle = FlatStyle.Flat;
            btnPlaceOrder.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnPlaceOrder.ForeColor = Color.White;
            btnPlaceOrder.Location = new Point(468, 490);
            btnPlaceOrder.Name = "btnPlaceOrder";
            btnPlaceOrder.Size = new Size(205, 50);
            btnPlaceOrder.TabIndex = 9;
            btnPlaceOrder.Text = "✅ Place Order";
            btnPlaceOrder.UseVisualStyleBackColor = false;
            btnPlaceOrder.Click += btnPlaceOrder_Click;
            // 
            // frmCheckout
            // 
            BackColor = Color.White;
            ClientSize = new Size(684, 551);
            Controls.Add(lblTitle);
            Controls.Add(dgvSummary);
            Controls.Add(lblTotal);
            Controls.Add(pnlSep);
            Controls.Add(lblAddressHeader);
            Controls.Add(cmbAddress);
            Controls.Add(btnAddAddress);
            Controls.Add(lblPaymentHeader);
            Controls.Add(cmbPayment);
            Controls.Add(btnPlaceOrder);
            Name = "frmCheckout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Checkout";
            ((System.ComponentModel.ISupportInitialize)dgvSummary).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}