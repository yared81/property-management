namespace PropertyManagement.Views.UserControls
{
    partial class DashboardUserControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelCard3 = new System.Windows.Forms.Panel();
            this.lblExpiredValue = new System.Windows.Forms.Label();
            this.lblExpired = new System.Windows.Forms.Label();
            this.panelCard2 = new System.Windows.Forms.Panel();
            this.lblActiveValue = new System.Windows.Forms.Label();
            this.lblActive = new System.Windows.Forms.Label();
            this.panelCard1 = new System.Windows.Forms.Panel();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblProgress = new System.Windows.Forms.Label();
            this.panelMain.SuspendLayout();
            this.panelCard3.SuspendLayout();
            this.panelCard2.SuspendLayout();
            this.panelCard1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.lblProgress);
            this.panelMain.Controls.Add(this.progressBar1);
            this.panelMain.Controls.Add(this.panelCard3);
            this.panelMain.Controls.Add(this.panelCard2);
            this.panelMain.Controls.Add(this.panelCard1);
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(940, 640);
            this.panelMain.TabIndex = 0;
            // 
            // panelCard3
            // 
            this.panelCard3.BackColor = System.Drawing.Color.White;
            this.panelCard3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.panelCard3.Controls.Add(this.lblExpiredValue);
            this.panelCard3.Controls.Add(this.lblExpired);
            this.panelCard3.Location = new System.Drawing.Point(650, 80);
            this.panelCard3.Name = "panelCard3";
            this.panelCard3.Padding = new System.Windows.Forms.Padding(20);
            this.panelCard3.Size = new System.Drawing.Size(240, 180);
            this.panelCard3.TabIndex = 4;
            // 
            // lblExpiredValue
            // 
            this.lblExpiredValue.AutoSize = true;
            this.lblExpiredValue.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblExpiredValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.lblExpiredValue.Location = new System.Drawing.Point(20, 80);
            this.lblExpiredValue.Name = "lblExpiredValue";
            this.lblExpiredValue.Size = new System.Drawing.Size(49, 59);
            this.lblExpiredValue.TabIndex = 1;
            this.lblExpiredValue.Text = "8";
            // 
            // lblExpired
            // 
            this.lblExpired.AutoSize = true;
            this.lblExpired.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblExpired.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(117)))), ((int)(((byte)(117)))));
            this.lblExpired.Location = new System.Drawing.Point(20, 20);
            this.lblExpired.Name = "lblExpired";
            this.lblExpired.Size = new System.Drawing.Size(106, 21);
            this.lblExpired.TabIndex = 0;
            this.lblExpired.Text = "Expired Items";
            // 
            // panelCard2
            // 
            this.panelCard2.BackColor = System.Drawing.Color.White;
            this.panelCard2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.panelCard2.Controls.Add(this.lblActiveValue);
            this.panelCard2.Controls.Add(this.lblActive);
            this.panelCard2.Location = new System.Drawing.Point(350, 80);
            this.panelCard2.Name = "panelCard2";
            this.panelCard2.Padding = new System.Windows.Forms.Padding(20);
            this.panelCard2.Size = new System.Drawing.Size(240, 180);
            this.panelCard2.TabIndex = 3;
            // 
            // lblActiveValue
            // 
            this.lblActiveValue.AutoSize = true;
            this.lblActiveValue.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblActiveValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.lblActiveValue.Location = new System.Drawing.Point(20, 80);
            this.lblActiveValue.Name = "lblActiveValue";
            this.lblActiveValue.Size = new System.Drawing.Size(68, 59);
            this.lblActiveValue.TabIndex = 1;
            this.lblActiveValue.Text = "45";
            // 
            // lblActive
            // 
            this.lblActive.AutoSize = true;
            this.lblActive.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblActive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(117)))), ((int)(((byte)(117)))));
            this.lblActive.Location = new System.Drawing.Point(20, 20);
            this.lblActive.Name = "lblActive";
            this.lblActive.Size = new System.Drawing.Size(95, 21);
            this.lblActive.TabIndex = 0;
            this.lblActive.Text = "Active Goods";
            // 
            // panelCard1
            // 
            this.panelCard1.BackColor = System.Drawing.Color.White;
            this.panelCard1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.panelCard1.Controls.Add(this.lblTotalValue);
            this.panelCard1.Controls.Add(this.lblTotal);
            this.panelCard1.Location = new System.Drawing.Point(50, 80);
            this.panelCard1.Name = "panelCard1";
            this.panelCard1.Padding = new System.Windows.Forms.Padding(20);
            this.panelCard1.Size = new System.Drawing.Size(240, 180);
            this.panelCard1.TabIndex = 2;
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.AutoSize = true;
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(126)))), ((int)(((byte)(217)))));
            this.lblTotalValue.Location = new System.Drawing.Point(20, 80);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(91, 59);
            this.lblTotalValue.TabIndex = 1;
            this.lblTotalValue.Text = "150";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(117)))), ((int)(((byte)(117)))));
            this.lblTotal.Location = new System.Drawing.Point(20, 20);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(118, 21);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "Total Properties";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblTitle.Location = new System.Drawing.Point(50, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(141, 32);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Dashboard";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(50, 320);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(840, 30);
            this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar1.TabIndex = 5;
            this.progressBar1.Value = 75;
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblProgress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            this.lblProgress.Location = new System.Drawing.Point(50, 290);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(189, 21);
            this.lblProgress.TabIndex = 6;
            this.lblProgress.Text = "Overall System Health: 75%";
            // 
            // DashboardUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.Controls.Add(this.panelMain);
            this.Name = "DashboardUserControl";
            this.Size = new System.Drawing.Size(940, 640);
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.panelCard3.ResumeLayout(false);
            this.panelCard3.PerformLayout();
            this.panelCard2.ResumeLayout(false);
            this.panelCard2.PerformLayout();
            this.panelCard1.ResumeLayout(false);
            this.panelCard1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelCard1;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Panel panelCard2;
        private System.Windows.Forms.Label lblActive;
        private System.Windows.Forms.Label lblActiveValue;
        private System.Windows.Forms.Panel panelCard3;
        private System.Windows.Forms.Label lblExpired;
        private System.Windows.Forms.Label lblExpiredValue;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblProgress;
    }
}

