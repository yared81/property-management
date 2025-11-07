namespace PropertyManagement.Views.UserControls
{
	partial class GoodsIssuanceUserControl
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
			this.lblQty = new System.Windows.Forms.Label();
			this.nudQty = new System.Windows.Forms.NumericUpDown();
			this.lblIssuedTo = new System.Windows.Forms.Label();
			this.txtIssuedTo = new System.Windows.Forms.TextBox();
			this.lblDate = new System.Windows.Forms.Label();
			this.dtpDate = new System.Windows.Forms.DateTimePicker();
			this.lblDepartment = new System.Windows.Forms.Label();
			this.txtDepartment = new System.Windows.Forms.TextBox();
			this.lblReference = new System.Windows.Forms.Label();
			this.txtReference = new System.Windows.Forms.TextBox();
			this.panelActions = new System.Windows.Forms.Panel();
			this.btnIssue = new System.Windows.Forms.Button();
			this.panelMain.SuspendLayout();
			this.panelForm.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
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
			this.lblTitle.Text = "Distribute Goods";
			// panelForm
			this.panelForm.BackColor = System.Drawing.Color.White;
			this.panelForm.Location = new System.Drawing.Point(20, 115);
			this.panelForm.Padding = new System.Windows.Forms.Padding(20);
			this.panelForm.Size = new System.Drawing.Size(900, 360);
			this.panelForm.Controls.Add(this.lblPropertyId);
			this.panelForm.Controls.Add(this.txtPropertyId);
			this.panelForm.Controls.Add(this.lblQty);
			this.panelForm.Controls.Add(this.nudQty);
			this.panelForm.Controls.Add(this.lblIssuedTo);
			this.panelForm.Controls.Add(this.txtIssuedTo);
			this.panelForm.Controls.Add(this.lblDepartment);
			this.panelForm.Controls.Add(this.txtDepartment);
			this.panelForm.Controls.Add(this.lblReference);
			this.panelForm.Controls.Add(this.txtReference);
			this.panelForm.Controls.Add(this.lblDate);
			this.panelForm.Controls.Add(this.dtpDate);
			// labels and inputs - Row 1 (centered with better spacing)
			this.lblPropertyId.Location = new System.Drawing.Point(50, 30);
			this.lblPropertyId.Text = "Property ID";
			this.lblPropertyId.AutoSize = true;
			this.txtPropertyId.Location = new System.Drawing.Point(50, 55);
			this.txtPropertyId.Size = new System.Drawing.Size(250, 45);
			this.lblQty.Location = new System.Drawing.Point(330, 30);
			this.lblQty.Text = "Quantity";
			this.lblQty.AutoSize = true;
			this.nudQty.Location = new System.Drawing.Point(330, 55);
			this.nudQty.Size = new System.Drawing.Size(250, 45);
			this.nudQty.Maximum = new decimal(new int[]{100000,0,0,0});
			this.lblIssuedTo.Location = new System.Drawing.Point(610, 30);
			this.lblIssuedTo.Text = "Distributed To";
			this.lblIssuedTo.AutoSize = true;
			this.txtIssuedTo.Location = new System.Drawing.Point(610, 55);
			this.txtIssuedTo.Size = new System.Drawing.Size(250, 45);
			// Row 2
			this.lblDate.Location = new System.Drawing.Point(50, 120);
			this.lblDate.Text = "Distribution Date";
			this.lblDate.AutoSize = true;
			this.dtpDate.Location = new System.Drawing.Point(50, 145);
			this.dtpDate.Size = new System.Drawing.Size(250, 45);
			this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
			// Department
			this.lblDepartment.Location = new System.Drawing.Point(330, 120);
			this.lblDepartment.Text = "Department/Office";
			this.lblDepartment.AutoSize = true;
			this.txtDepartment.Location = new System.Drawing.Point(330, 145);
			this.txtDepartment.Size = new System.Drawing.Size(250, 45);
			this.txtDepartment.PlaceholderText = "";
			// Reference
			this.lblReference.Location = new System.Drawing.Point(610, 120);
			this.lblReference.Text = "Reference Number";
			this.lblReference.AutoSize = true;
			this.txtReference.Location = new System.Drawing.Point(610, 145);
			this.txtReference.Size = new System.Drawing.Size(250, 45);
			this.txtReference.PlaceholderText = "";
			// panelActions
			this.panelActions.BackColor = System.Drawing.Color.White;
			this.panelActions.Location = new System.Drawing.Point(20, 495);
			this.panelActions.Size = new System.Drawing.Size(900, 80);
			this.panelActions.Padding = new System.Windows.Forms.Padding(20);
			this.panelActions.Controls.Add(this.btnIssue);
			// btnIssue
			this.btnIssue.Text = "Distribute Goods";
			this.btnIssue.Location = new System.Drawing.Point(20, 20);
			this.btnIssue.Size = new System.Drawing.Size(180, 40);
			// GoodsIssuanceUserControl
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
			this.Controls.Add(this.panelMain);
			this.Size = new System.Drawing.Size(940, 640);
			this.panelMain.ResumeLayout(false);
			this.panelMain.PerformLayout();
			this.panelForm.ResumeLayout(false);
			this.panelForm.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
			this.panelActions.ResumeLayout(false);
			this.ResumeLayout(false);
		}

		private System.Windows.Forms.Panel panelMain;
		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.Panel panelForm;
		private System.Windows.Forms.Label lblPropertyId;
		private System.Windows.Forms.TextBox txtPropertyId;
		private System.Windows.Forms.Label lblQty;
		private System.Windows.Forms.NumericUpDown nudQty;
		private System.Windows.Forms.Label lblIssuedTo;
		private System.Windows.Forms.TextBox txtIssuedTo;
		private System.Windows.Forms.Label lblDate;
		private System.Windows.Forms.DateTimePicker dtpDate;
		private System.Windows.Forms.Label lblDepartment;
		private System.Windows.Forms.TextBox txtDepartment;
		private System.Windows.Forms.Label lblReference;
		private System.Windows.Forms.TextBox txtReference;
		private System.Windows.Forms.Panel panelActions;
		private System.Windows.Forms.Button btnIssue;
	}
}
