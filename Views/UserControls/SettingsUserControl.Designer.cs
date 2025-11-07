namespace PropertyManagement.Views.UserControls
{
	partial class SettingsUserControl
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
			this.lblTitle = new System.Windows.Forms.Label();
			this.panelCard = new System.Windows.Forms.Panel();
			this.lblCurrent = new System.Windows.Forms.Label();
			this.txtCurrent = new System.Windows.Forms.TextBox();
			this.lblNew = new System.Windows.Forms.Label();
			this.txtNew = new System.Windows.Forms.TextBox();
			this.lblConfirm = new System.Windows.Forms.Label();
			this.txtConfirm = new System.Windows.Forms.TextBox();
			this.chkShow = new System.Windows.Forms.CheckBox();
			this.btnSave = new System.Windows.Forms.Button();
			this.panelMain.SuspendLayout();
			this.panelCard.SuspendLayout();
			this.SuspendLayout();
			// panelMain
			this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
			this.panelMain.Controls.Add(this.panelCard);
			this.panelMain.Controls.Add(this.lblTitle);
			// lblTitle
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
			this.lblTitle.Location = new System.Drawing.Point(20, 20);
			this.lblTitle.Text = "Settings";
			// panelCard
			this.panelCard.BackColor = System.Drawing.Color.White;
			this.panelCard.Location = new System.Drawing.Point(20, 80);
			this.panelCard.Size = new System.Drawing.Size(600, 280);
			this.panelCard.Padding = new System.Windows.Forms.Padding(20);
			this.panelCard.Controls.Add(this.btnSave);
			this.panelCard.Controls.Add(this.chkShow);
			this.panelCard.Controls.Add(this.txtConfirm);
			this.panelCard.Controls.Add(this.lblConfirm);
			this.panelCard.Controls.Add(this.txtNew);
			this.panelCard.Controls.Add(this.lblNew);
			this.panelCard.Controls.Add(this.txtCurrent);
			this.panelCard.Controls.Add(this.lblCurrent);
			// fields
			this.lblCurrent.Location = new System.Drawing.Point(20, 20);
			this.lblCurrent.Text = "Current Password";
			this.txtCurrent.Location = new System.Drawing.Point(20, 42);
			this.txtCurrent.Size = new System.Drawing.Size(360, 28);
			this.txtCurrent.PasswordChar = '•';
			this.lblNew.Location = new System.Drawing.Point(20, 84);
			this.lblNew.Text = "New Password";
			this.txtNew.Location = new System.Drawing.Point(20, 106);
			this.txtNew.Size = new System.Drawing.Size(360, 28);
			this.txtNew.PasswordChar = '•';
			this.lblConfirm.Location = new System.Drawing.Point(20, 148);
			this.lblConfirm.Text = "Confirm New Password";
			this.txtConfirm.Location = new System.Drawing.Point(20, 170);
			this.txtConfirm.Size = new System.Drawing.Size(360, 28);
			this.txtConfirm.PasswordChar = '•';
			this.chkShow.Location = new System.Drawing.Point(20, 208);
			this.chkShow.Text = "Show passwords";
			this.btnSave.Location = new System.Drawing.Point(20, 236);
			this.btnSave.Size = new System.Drawing.Size(180, 36);
			this.btnSave.Text = "Save Password";
			// root
			this.Controls.Add(this.panelMain);
			this.Size = new System.Drawing.Size(940, 640);
			this.panelMain.ResumeLayout(false);
			this.panelMain.PerformLayout();
			this.panelCard.ResumeLayout(false);
			this.panelCard.PerformLayout();
			this.ResumeLayout(false);
		}

		private System.Windows.Forms.Panel panelMain;
		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.Panel panelCard;
		private System.Windows.Forms.Label lblCurrent;
		private System.Windows.Forms.TextBox txtCurrent;
		private System.Windows.Forms.Label lblNew;
		private System.Windows.Forms.TextBox txtNew;
		private System.Windows.Forms.Label lblConfirm;
		private System.Windows.Forms.TextBox txtConfirm;
		private System.Windows.Forms.CheckBox chkShow;
		private System.Windows.Forms.Button btnSave;
	}
}
