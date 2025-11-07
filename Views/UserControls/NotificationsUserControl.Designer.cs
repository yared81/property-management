namespace PropertyManagement.Views.UserControls
{
	partial class NotificationsUserControl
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
			this.dataGridViewNotifications = new System.Windows.Forms.DataGridView();
			this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colMessage = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.panelMain.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridViewNotifications)).BeginInit();
			this.SuspendLayout();
			// panelMain
			this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
			this.panelMain.Controls.Add(this.dataGridViewNotifications);
			this.panelMain.Controls.Add(this.lblTitle);
			// lblTitle
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
			this.lblTitle.Location = new System.Drawing.Point(20, 20);
			this.lblTitle.Text = "Notifications";
			// dataGridViewNotifications
			this.dataGridViewNotifications.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
			this.dataGridViewNotifications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridViewNotifications.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTime,
            this.colMessage});
			this.dataGridViewNotifications.Location = new System.Drawing.Point(20, 80);
			this.dataGridViewNotifications.Name = "dataGridViewNotifications";
			this.dataGridViewNotifications.Size = new System.Drawing.Size(900, 520);
			this.colTime.HeaderText = "Time";
			this.colTime.Name = "colTime";
			this.colTime.Width = 200;
			this.colMessage.HeaderText = "Message";
			this.colMessage.Name = "colMessage";
			this.colMessage.Width = 680;
			// root
			this.Controls.Add(this.panelMain);
			this.Size = new System.Drawing.Size(940, 640);
			this.panelMain.ResumeLayout(false);
			this.panelMain.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGridViewNotifications)).EndInit();
			this.ResumeLayout(false);
		}

		private System.Windows.Forms.Panel panelMain;
		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.DataGridView dataGridViewNotifications;
		private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
		private System.Windows.Forms.DataGridViewTextBoxColumn colMessage;
	}
}
