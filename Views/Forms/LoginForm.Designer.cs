namespace PropertyManagement.Views.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelMain = new Panel();
            panelContent = new Panel();
            chkShowPassword = new CheckBox();
            chkRemember = new CheckBox();
            btnLogin = new Button();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblTitle = new Label();
            panelBrand = new Panel();
            lblBrandTitle = new Label();
            picLogo = new PictureBox();
            panelTitle = new Panel();
            btnMin = new Button();
            btnClose = new Button();
            lblAppBarTitle = new Label();
            panelMain.SuspendLayout();
            panelContent.SuspendLayout();
            panelBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            panelTitle.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(250, 250, 252);
            panelMain.Controls.Add(panelContent);
            panelMain.Controls.Add(panelBrand);
            panelMain.Controls.Add(panelTitle);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Margin = new Padding(3, 4, 3, 4);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(869, 613);
            panelMain.TabIndex = 0;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.White;
            panelContent.Controls.Add(chkShowPassword);
            panelContent.Controls.Add(chkRemember);
            panelContent.Controls.Add(btnLogin);
            panelContent.Controls.Add(txtPassword);
            panelContent.Controls.Add(lblPassword);
            panelContent.Controls.Add(txtUsername);
            panelContent.Controls.Add(lblUsername);
            panelContent.Controls.Add(lblTitle);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(320, 53);
            panelContent.Margin = new Padding(3, 4, 3, 4);
            panelContent.Name = "panelContent";
            panelContent.Padding = new Padding(46, 53, 46, 53);
            panelContent.Size = new Size(549, 560);
            panelContent.TabIndex = 3;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Checked = false;
            chkShowPassword.CheckState = CheckState.Unchecked;
            chkShowPassword.Location = new Point(46, 323);
            chkShowPassword.Margin = new Padding(3, 4, 3, 4);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(134, 24);
            chkShowPassword.TabIndex = 0;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // chkRemember
            // 
            chkRemember.AutoSize = true;
            chkRemember.Location = new Point(46, 363);
            chkRemember.Margin = new Padding(3, 4, 3, 4);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(129, 24);
            chkRemember.TabIndex = 1;
            chkRemember.Text = "Remember me";
            // 
            // btnLogin
            // 
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnLogin.Location = new Point(46, 424);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(457, 64);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.Click += btnLogin_Click;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(250, 250, 252);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.ForeColor = Color.FromArgb(33, 33, 33);
            txtPassword.Location = new Point(46, 267);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Size = new Size(457, 32);
            txtPassword.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 11F);
            lblPassword.ForeColor = Color.FromArgb(117, 117, 117);
            lblPassword.Location = new Point(46, 237);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(91, 25);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(250, 250, 252);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 11F);
            txtUsername.ForeColor = Color.FromArgb(33, 33, 33);
            txtUsername.Location = new Point(46, 176);
            txtUsername.Margin = new Padding(3, 4, 3, 4);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(457, 32);
            txtUsername.TabIndex = 5;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 11F);
            lblUsername.ForeColor = Color.FromArgb(117, 117, 117);
            lblUsername.Location = new Point(46, 147);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(97, 25);
            lblUsername.TabIndex = 6;
            lblUsername.Text = "Username";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(33, 33, 33);
            lblTitle.Location = new Point(46, 53);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(329, 41);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "Login to Your Account";
            // 
            // panelBrand
            // 
            panelBrand.BackColor = Color.FromArgb(38, 50, 56);
            panelBrand.Controls.Add(lblBrandTitle);
            panelBrand.Controls.Add(picLogo);
            panelBrand.Dock = DockStyle.Left;
            panelBrand.Location = new Point(0, 53);
            panelBrand.Margin = new Padding(3, 4, 3, 4);
            panelBrand.Name = "panelBrand";
            panelBrand.Size = new Size(320, 560);
            panelBrand.TabIndex = 1;
            // 
            // lblBrandTitle
            // 
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.White;
            lblBrandTitle.Location = new Point(14, 333);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(273, 32);
            lblBrandTitle.TabIndex = 0;
            lblBrandTitle.Text = "Property Management";
            // 
            // picLogo
            // 
            picLogo.Location = new Point(46, 93);
            picLogo.Margin = new Padding(3, 4, 3, 4);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(229, 213);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 1;
            picLogo.TabStop = false;
            // 
            // panelTitle
            // 
            panelTitle.BackColor = Color.White;
            panelTitle.Controls.Add(btnMin);
            panelTitle.Controls.Add(btnClose);
            panelTitle.Controls.Add(lblAppBarTitle);
            panelTitle.Dock = DockStyle.Top;
            panelTitle.Location = new Point(0, 0);
            panelTitle.Margin = new Padding(3, 4, 3, 4);
            panelTitle.Name = "panelTitle";
            panelTitle.Size = new Size(869, 53);
            panelTitle.TabIndex = 2;
            panelTitle.MouseDown += panelTitle_MouseDown;
            // 
            // btnMin
            // 
            btnMin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMin.FlatAppearance.BorderSize = 0;
            btnMin.FlatStyle = FlatStyle.Flat;
            btnMin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMin.Location = new Point(775, 7);
            btnMin.Margin = new Padding(3, 4, 3, 4);
            btnMin.Name = "btnMin";
            btnMin.Size = new Size(37, 40);
            btnMin.TabIndex = 0;
            btnMin.Text = "_";
            btnMin.UseVisualStyleBackColor = true;
            btnMin.Click += btnMin_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.Location = new Point(818, 7);
            btnClose.Margin = new Padding(3, 4, 3, 4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(37, 40);
            btnClose.TabIndex = 1;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // lblAppBarTitle
            // 
            lblAppBarTitle.AutoSize = true;
            lblAppBarTitle.Font = new Font("Segoe UI", 10F);
            lblAppBarTitle.ForeColor = Color.FromArgb(117, 117, 117);
            lblAppBarTitle.Location = new Point(14, 16);
            lblAppBarTitle.Name = "lblAppBarTitle";
            lblAppBarTitle.Size = new Size(241, 23);
            lblAppBarTitle.TabIndex = 2;
            lblAppBarTitle.Text = "Property Management - Login";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(250, 250, 252);
            ClientSize = new Size(869, 613);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(3, 4, 3, 4);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Property Management System - Login";
            panelMain.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            panelBrand.ResumeLayout(false);
            panelBrand.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            panelTitle.ResumeLayout(false);
            panelTitle.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelBrand;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Panel panelTitle;
        private System.Windows.Forms.Button btnMin;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblAppBarTitle;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.CheckBox chkRemember;
        private System.Windows.Forms.CheckBox chkShowPassword;
    }
}

