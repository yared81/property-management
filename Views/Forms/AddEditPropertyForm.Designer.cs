namespace PropertyManagement.Views.Forms
{
	partial class AddEditPropertyForm
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null)) components.Dispose();
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.lblId = new System.Windows.Forms.Label();
			this.txtId = new System.Windows.Forms.TextBox();
			this.lblName = new System.Windows.Forms.Label();
			this.txtName = new System.Windows.Forms.TextBox();
			this.lblCategory = new System.Windows.Forms.Label();
			this.txtCategory = new System.Windows.Forms.TextBox();
			this.lblQuantity = new System.Windows.Forms.Label();
			this.nudQuantity = new System.Windows.Forms.NumericUpDown();
			this.lblExpiry = new System.Windows.Forms.Label();
			this.dtpExpiry = new System.Windows.Forms.DateTimePicker();
			this.chkNoExpiry = new System.Windows.Forms.CheckBox();
			this.btnOk = new System.Windows.Forms.Button();
			this.btnCancel = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
			this.SuspendLayout();
			// lblId
			this.lblId.AutoSize = true;
			this.lblId.Location = new System.Drawing.Point(20, 20);
			this.lblId.Name = "lblId";
			this.lblId.Size = new System.Drawing.Size(66, 15);
			this.lblId.Text = "Property ID";
			// txtId
			this.txtId.Location = new System.Drawing.Point(20, 40);
			this.txtId.Size = new System.Drawing.Size(320, 23);
			// lblName
			this.lblName.AutoSize = true;
			this.lblName.Location = new System.Drawing.Point(20, 75);
			this.lblName.Text = "Name";
			// txtName
			this.txtName.Location = new System.Drawing.Point(20, 95);
			this.txtName.Size = new System.Drawing.Size(320, 23);
			// lblCategory
			this.lblCategory.AutoSize = true;
			this.lblCategory.Location = new System.Drawing.Point(20, 130);
			this.lblCategory.Text = "Category";
			// txtCategory
			this.txtCategory.Location = new System.Drawing.Point(20, 150);
			this.txtCategory.Size = new System.Drawing.Size(320, 23);
			// lblQuantity
			this.lblQuantity.AutoSize = true;
			this.lblQuantity.Location = new System.Drawing.Point(20, 185);
			this.lblQuantity.Text = "Quantity";
			// nudQuantity
			this.nudQuantity.Location = new System.Drawing.Point(20, 205);
			this.nudQuantity.Maximum = new decimal(new int[] {100000,0,0,0});
			this.nudQuantity.Size = new System.Drawing.Size(120, 23);
			// lblExpiry
			this.lblExpiry.AutoSize = true;
			this.lblExpiry.Location = new System.Drawing.Point(20, 240);
			this.lblExpiry.Text = "Expiry Date";
			// dtpExpiry
			this.dtpExpiry.Location = new System.Drawing.Point(20, 260);
			this.dtpExpiry.Size = new System.Drawing.Size(320, 23);
			this.dtpExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			// chkNoExpiry
			this.chkNoExpiry.AutoSize = true;
			this.chkNoExpiry.Location = new System.Drawing.Point(20, 290);
			this.chkNoExpiry.Text = "No Expiry Date";
			this.chkNoExpiry.CheckedChanged += new System.EventHandler(this.chkNoExpiry_CheckedChanged);
			// btnOk
			this.btnOk.Location = new System.Drawing.Point(170, 320);
			this.btnOk.Size = new System.Drawing.Size(80, 30);
			this.btnOk.Text = "OK";
			this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
			// btnCancel
			this.btnCancel.Location = new System.Drawing.Point(260, 320);
			this.btnCancel.Size = new System.Drawing.Size(80, 30);
			this.btnCancel.Text = "Cancel";
			this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
			// Form
			this.ClientSize = new System.Drawing.Size(370, 370);
			this.Controls.Add(this.lblId);
			this.Controls.Add(this.txtId);
			this.Controls.Add(this.lblName);
			this.Controls.Add(this.txtName);
			this.Controls.Add(this.lblCategory);
			this.Controls.Add(this.txtCategory);
			this.Controls.Add(this.lblQuantity);
			this.Controls.Add(this.nudQuantity);
			this.Controls.Add(this.lblExpiry);
			this.Controls.Add(this.dtpExpiry);
			this.Controls.Add(this.chkNoExpiry);
			this.Controls.Add(this.btnOk);
			this.Controls.Add(this.btnCancel);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		private System.Windows.Forms.Label lblId;
		private System.Windows.Forms.TextBox txtId;
		private System.Windows.Forms.Label lblName;
		private System.Windows.Forms.TextBox txtName;
		private System.Windows.Forms.Label lblCategory;
		private System.Windows.Forms.TextBox txtCategory;
		private System.Windows.Forms.Label lblQuantity;
		private System.Windows.Forms.NumericUpDown nudQuantity;
		private System.Windows.Forms.Label lblExpiry;
		private System.Windows.Forms.DateTimePicker dtpExpiry;
		private System.Windows.Forms.CheckBox chkNoExpiry;
		private System.Windows.Forms.Button btnOk;
		private System.Windows.Forms.Button btnCancel;
	}
}
