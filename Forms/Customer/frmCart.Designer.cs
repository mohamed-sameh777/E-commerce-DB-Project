namespace ECommerceApp.Forms.Customer
{
    partial class frmCart
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnCheckout;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTitle = new Label();
            dgvCart = new DataGridView();
            lblTotal = new Label();
            btnRemove = new Button();
            btnCheckout = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
             
            // lblTitle
            
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 30, 80);
            lblTitle.Location = new Point(20, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(262, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "\U0001f6d2 My Shopping Cart";
             
            // dgvCart
             
            dgvCart.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 248, 255);
            dgvCart.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvCart.ColumnHeadersHeight = 29;
            dgvCart.Font = new Font("Segoe UI", 9F);
            dgvCart.Location = new Point(10, 60);
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowHeadersWidth = 51;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(685, 310);
            dgvCart.TabIndex = 1;
             
            // lblTotal
             
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(30, 30, 80);
            lblTotal.Location = new Point(15, 385);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(169, 30);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Total: EGP 0.00";
            
            // btnRemove
             
            btnRemove.BackColor = Color.FromArgb(180, 50, 50);
            btnRemove.Cursor = Cursors.Hand;
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRemove.ForeColor = Color.White;
            btnRemove.Location = new Point(15, 425);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(160, 40);
            btnRemove.TabIndex = 3;
            btnRemove.Text = "🗑 Remove Item";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;


          



            // btnCheckout

            btnCheckout.BackColor = Color.FromArgb(34, 139, 34);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(455, 425);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(245, 40);
            btnCheckout.TabIndex = 4;
            btnCheckout.Text = "✅ Proceed to Checkout";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;
             
            // frmCart
            
            BackColor = Color.White;
            ClientSize = new Size(714, 476);
            Controls.Add(lblTitle);
            Controls.Add(dgvCart);
            Controls.Add(lblTotal);
            Controls.Add(btnRemove);
            Controls.Add(btnCheckout);
            Name = "frmCart";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My Cart";
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}