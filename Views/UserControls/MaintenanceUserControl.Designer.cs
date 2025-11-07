namespace PropertyManagement.Views.UserControls
{
	partial class MaintenanceUserControl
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
			this.panelMain = new System.Windows.Forms.Panel();
			this.panelForm = new System.Windows.Forms.Panel();
			this.lblTitle = new System.Windows.Forms.Label();
			this.lblPropertyId = new System.Windows.Forms.Label();
			this.txtPropertyId = new System.Windows.Forms.TextBox();
			this.lblMaintenanceType = new System.Windows.Forms.Label();
			this.cbMaintenanceType = new System.Windows.Forms.ComboBox();
			this.lblDate = new System.Windows.Forms.Label();
			this.dtpDate = new System.Windows.Forms.DateTimePicker();
			this.lblTechnician = new System.Windows.Forms.Label();
			this.txtTechnician = new System.Windows.Forms.TextBox();
			this.lblDescription = new System.Windows.Forms.Label();
			this.txtDescription = new System.Windows.Forms.TextBox();
			this.lblCost = new System.Windows.Forms.Label();
			this.txtCost = new System.Windows.Forms.TextBox();
			this.lblStatus = new System.Windows.Forms.Label();
			this.cbStatus = new System.Windows.Forms.ComboBox();
			this.panelActions = new System.Windows.Forms.Panel();
			this.btnRecord = new System.Windows.Forms.Button();
			this.panelMain.SuspendLayout();
			this.panelForm.SuspendLayout();
			this.panelActions.SuspendLayout();
			this.SuspendLayout();
			// panelMain
			this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
			this.panelMain.Controls.Add(this.panelActions);
			this.panelMain.Controls.Add(this.panelForm);
			this.panelMain.Controls.Add(this.lblTitle);
			// lblTitle
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
			this.lblTitle.Location = new System.Drawing.Point(20, 20);
			this.lblTitle.Text = "Maintenance & Repairs";
			// panelForm
			this.panelForm.BackColor = System.Drawing.Color.White;
			this.panelForm.Location = new System.Drawing.Point(20, 115);
			this.panelForm.Padding = new System.Windows.Forms.Padding(20);
			this.panelForm.Size = new System.Drawing.Size(900, 420);
			this.panelForm.Controls.Add(this.lblPropertyId);
			this.panelForm.Controls.Add(this.txtPropertyId);
			this.panelForm.Controls.Add(this.lblMaintenanceType);
			this.panelForm.Controls.Add(this.cbMaintenanceType);
			this.panelForm.Controls.Add(this.lblDate);
			this.panelForm.Controls.Add(this.dtpDate);
			this.panelForm.Controls.Add(this.lblTechnician);
			this.panelForm.Controls.Add(this.txtTechnician);
			this.panelForm.Controls.Add(this.lblDescription);
			this.panelForm.Controls.Add(this.txtDescription);
			this.panelForm.Controls.Add(this.lblCost);
			this.panelForm.Controls.Add(this.txtCost);
			this.panelForm.Controls.Add(this.lblStatus);
			this.panelForm.Controls.Add(this.cbStatus);
			// labels and inputs - Row 1
			this.lblPropertyId.Location = new System.Drawing.Point(50, 30);
			this.lblPropertyId.Text = "Property ID";
			this.lblPropertyId.AutoSize = true;
			this.txtPropertyId.Location = new System.Drawing.Point(50, 55);
			this.txtPropertyId.Size = new System.Drawing.Size(250, 45);
			this.lblMaintenanceType.Location = new System.Drawing.Point(330, 30);
			this.lblMaintenanceType.Text = "Maintenance Type";
			this.lblMaintenanceType.AutoSize = true;
			this.cbMaintenanceType.Location = new System.Drawing.Point(330, 55);
			this.cbMaintenanceType.Size = new System.Drawing.Size(250, 45);
			this.cbMaintenanceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbMaintenanceType.Items.AddRange(new object[] { "Repair", "Service", "Inspection", "Maintenance", "Upgrade", "Other" });
			this.lblDate.Location = new System.Drawing.Point(610, 30);
			this.lblDate.Text = "Date";
			this.lblDate.AutoSize = true;
			this.dtpDate.Location = new System.Drawing.Point(610, 55);
			this.dtpDate.Size = new System.Drawing.Size(250, 45);
			this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			// Row 2
			this.lblTechnician.Location = new System.Drawing.Point(50, 120);
			this.lblTechnician.Text = "Technician/Service Provider";
			this.lblTechnician.AutoSize = true;
			this.txtTechnician.Location = new System.Drawing.Point(50, 145);
			this.txtTechnician.Size = new System.Drawing.Size(250, 45);
			this.txtTechnician.PlaceholderText = "";
			this.lblCost.Location = new System.Drawing.Point(330, 120);
			this.lblCost.Text = "Cost (Optional)";
			this.lblCost.AutoSize = true;
			this.txtCost.Location = new System.Drawing.Point(330, 145);
			this.txtCost.Size = new System.Drawing.Size(250, 45);
			this.txtCost.PlaceholderText = "";
			this.lblStatus.Location = new System.Drawing.Point(610, 120);
			this.lblStatus.Text = "Status";
			this.lblStatus.AutoSize = true;
			this.cbStatus.Location = new System.Drawing.Point(610, 145);
			this.cbStatus.Size = new System.Drawing.Size(250, 45);
			this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbStatus.Items.AddRange(new object[] { "Pending", "In Progress", "Completed", "Cancelled" });
			// Row 3
			this.lblDescription.Location = new System.Drawing.Point(50, 210);
			this.lblDescription.Text = "Description/Notes";
			this.lblDescription.AutoSize = true;
			this.txtDescription.Location = new System.Drawing.Point(50, 235);
			this.txtDescription.Size = new System.Drawing.Size(810, 140);
			this.txtDescription.Multiline = true;
			this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
			this.txtDescription.PlaceholderText = "";
			// panelActions
			this.panelActions.BackColor = System.Drawing.Color.White;
			this.panelActions.Location = new System.Drawing.Point(20, 555);
			this.panelActions.Size = new System.Drawing.Size(900, 80);
			this.panelActions.Padding = new System.Windows.Forms.Padding(20);
			this.panelActions.Controls.Add(this.btnRecord);
			// btnRecord
			this.btnRecord.Text = "Record Maintenance";
			this.btnRecord.Location = new System.Drawing.Point(20, 20);
			this.btnRecord.Size = new System.Drawing.Size(220, 50);
			// MaintenanceUserControl
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
			this.Controls.Add(this.panelMain);
			this.Size = new System.Drawing.Size(940, 640);
			this.panelMain.ResumeLayout(false);
			this.panelMain.PerformLayout();
			this.panelForm.ResumeLayout(false);
			this.panelForm.PerformLayout();
			this.panelActions.ResumeLayout(false);
			this.ResumeLayout(false);
		}

		private System.Windows.Forms.Panel panelMain;
		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.Panel panelForm;
		private System.Windows.Forms.Label lblPropertyId;
		private System.Windows.Forms.TextBox txtPropertyId;
		private System.Windows.Forms.Label lblMaintenanceType;
		private System.Windows.Forms.ComboBox cbMaintenanceType;
		private System.Windows.Forms.Label lblDate;
		private System.Windows.Forms.DateTimePicker dtpDate;
		private System.Windows.Forms.Label lblTechnician;
		private System.Windows.Forms.TextBox txtTechnician;
		private System.Windows.Forms.Label lblDescription;
		private System.Windows.Forms.TextBox txtDescription;
		private System.Windows.Forms.Label lblCost;
		private System.Windows.Forms.TextBox txtCost;
		private System.Windows.Forms.Label lblStatus;
		private System.Windows.Forms.ComboBox cbStatus;
		private System.Windows.Forms.Panel panelActions;
		private System.Windows.Forms.Button btnRecord;
	}
}

