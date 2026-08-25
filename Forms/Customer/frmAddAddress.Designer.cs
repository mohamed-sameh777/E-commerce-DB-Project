namespace ECommerceApp.Forms.Customer
{
    partial class frmAddAddress
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.Label lblStreet;
        private System.Windows.Forms.Label lblBuilding;
        private System.Windows.Forms.Label lblApartment;
        private System.Windows.Forms.Label lblFloor;
        private System.Windows.Forms.Label lblPostal;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.TextBox txtStreet;
        private System.Windows.Forms.TextBox txtBuilding;
        private System.Windows.Forms.TextBox txtApartment;
        private System.Windows.Forms.TextBox txtFloor;
        private System.Windows.Forms.TextBox txtPostal;
        private System.Windows.Forms.Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblCity = new System.Windows.Forms.Label();
            this.lblStreet = new System.Windows.Forms.Label();
            this.lblBuilding = new System.Windows.Forms.Label();
            this.lblApartment = new System.Windows.Forms.Label();
            this.lblFloor = new System.Windows.Forms.Label();
            this.lblPostal = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.txtStreet = new System.Windows.Forms.TextBox();
            this.txtBuilding = new System.Windows.Forms.TextBox();
            this.txtApartment = new System.Windows.Forms.TextBox();
            this.txtFloor = new System.Windows.Forms.TextBox();
            this.txtPostal = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();

            this.Text = "Add New Address";
            this.Size = new System.Drawing.Size(400, 460);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            this.lblCity.Text = "City *"; this.lblCity.Location = new System.Drawing.Point(20, 20); this.lblCity.AutoSize = true; this.lblCity.Font = new System.Drawing.Font("Segoe UI", 9F); this.lblCity.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.txtCity.Location = new System.Drawing.Point(20, 40); this.txtCity.Size = new System.Drawing.Size(350, 28); this.txtCity.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.lblStreet.Text = "Street Name *"; this.lblStreet.Location = new System.Drawing.Point(20, 80); this.lblStreet.AutoSize = true; this.lblStreet.Font = new System.Drawing.Font("Segoe UI", 9F); this.lblStreet.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.txtStreet.Location = new System.Drawing.Point(20, 100); this.txtStreet.Size = new System.Drawing.Size(350, 28); this.txtStreet.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.lblBuilding.Text = "Building Number"; this.lblBuilding.Location = new System.Drawing.Point(20, 140); this.lblBuilding.AutoSize = true; this.lblBuilding.Font = new System.Drawing.Font("Segoe UI", 9F); this.lblBuilding.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.txtBuilding.Location = new System.Drawing.Point(20, 160); this.txtBuilding.Size = new System.Drawing.Size(350, 28); this.txtBuilding.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.lblApartment.Text = "Apartment Number"; this.lblApartment.Location = new System.Drawing.Point(20, 200); this.lblApartment.AutoSize = true; this.lblApartment.Font = new System.Drawing.Font("Segoe UI", 9F); this.lblApartment.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.txtApartment.Location = new System.Drawing.Point(20, 220); this.txtApartment.Size = new System.Drawing.Size(350, 28); this.txtApartment.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.lblFloor.Text = "Floor Number"; this.lblFloor.Location = new System.Drawing.Point(20, 260); this.lblFloor.AutoSize = true; this.lblFloor.Font = new System.Drawing.Font("Segoe UI", 9F); this.lblFloor.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.txtFloor.Location = new System.Drawing.Point(20, 280); this.txtFloor.Size = new System.Drawing.Size(350, 28); this.txtFloor.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.lblPostal.Text = "Postal Code"; this.lblPostal.Location = new System.Drawing.Point(20, 320); this.lblPostal.AutoSize = true; this.lblPostal.Font = new System.Drawing.Font("Segoe UI", 9F); this.lblPostal.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.txtPostal.Location = new System.Drawing.Point(20, 340); this.txtPostal.Size = new System.Drawing.Size(350, 28); this.txtPostal.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.btnSave.Text = "💾 Save Address";
            this.btnSave.Location = new System.Drawing.Point(20, 390);
            this.btnSave.Size = new System.Drawing.Size(350, 48);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(34, 139, 34);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblCity, this.txtCity,
                this.lblStreet, this.txtStreet,
                this.lblBuilding, this.txtBuilding,
                this.lblApartment, this.txtApartment,
                this.lblFloor, this.txtFloor,
                this.lblPostal, this.txtPostal,
                this.btnSave
            });
        }
    }
}