using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PropertyManagement.Views.UserControls;
using PropertyManagement.Views.Helpers;
using PropertyManagement.Data;
using PropertyManagement.Models;

namespace PropertyManagement.Views.Forms
{
	public partial class MainForm : Form
	{
		private readonly User _currentUser;
		private readonly DatabaseContext _dbContext;

		public MainForm(User currentUser, DatabaseContext dbContext)
		{
			_currentUser = currentUser;
			_dbContext = dbContext;
			InitializeComponent();
			SetupForm();
			ApplyAdvancedStyles();
			LoadDashboard(); // Load dashboard by default
			UpdateUserInfo();
		}

		private void SetupForm()
		{
			this.WindowState = FormWindowState.Maximized;
			this.BackColor = AdvancedUIHelper.Colors.Background;
			this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
		}

		private void UpdateUserInfo()
		{
			lblUserInfo.Text = $"Welcome, {_currentUser.FullName}";
		}

		private void ApplyAdvancedStyles()
		{
			// Apply gradient to sidebar
			panelSidebar.Paint += (s, e) =>
			{
				var rect = panelSidebar.ClientRectangle;
				using (var brush = new LinearGradientBrush(rect, 
					AdvancedUIHelper.Colors.SidebarDark, 
					AdvancedUIHelper.Colors.Sidebar, 
					90f))
				{
					e.Graphics.FillRectangle(brush, rect);
				}
			};

			// Apply shadow to top bar
			panelTop.Paint += (s, e) =>
			{
				var rect = panelTop.ClientRectangle;
				AdvancedUIHelper.DrawShadow(e.Graphics, rect, 5, 0.1f);
				using (var brush = new SolidBrush(AdvancedUIHelper.Colors.CardBackground))
				{
					e.Graphics.FillRectangle(brush, rect);
				}
			};

			// Apply advanced button styles
			ApplyAdvancedSidebarButton(btnDashboard);
			ApplyAdvancedSidebarButton(btnProperties);
			ApplyAdvancedSidebarButton(btnGoodsIssuance);
			ApplyAdvancedSidebarButton(btnMaintenance);
			ApplyAdvancedSidebarButton(btnReports);
			ApplyAdvancedSidebarButton(btnNotifications);
			ApplyAdvancedSidebarButton(btnSettings);
			
			// Logout button with advanced style
			btnLogout.FlatStyle = FlatStyle.Flat;
			btnLogout.FlatAppearance.BorderSize = 0;
			btnLogout.BackColor = AdvancedUIHelper.Colors.Danger;
			btnLogout.ForeColor = Color.White;
			btnLogout.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Regular, GraphicsUnit.Point);
			btnLogout.Cursor = Cursors.Hand;
			btnLogout.Padding = new Padding(20, 0, 0, 0);
			btnLogout.TextAlign = ContentAlignment.MiddleLeft;
			btnLogout.MouseEnter += (s, e) => btnLogout.BackColor = AdvancedUIHelper.LightenColor(AdvancedUIHelper.Colors.Danger, 10);
			btnLogout.MouseLeave += (s, e) => btnLogout.BackColor = AdvancedUIHelper.Colors.Danger;

			// Style labels
			lblAppTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
			lblAppTitle.ForeColor = AdvancedUIHelper.Colors.TextPrimary;
			
			lblUserInfo.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
			lblUserInfo.ForeColor = AdvancedUIHelper.Colors.TextSecondary;
		}

		private void ApplyAdvancedSidebarButton(Button button)
		{
			button.FlatStyle = FlatStyle.Flat;
			button.FlatAppearance.BorderSize = 0;
			button.BackColor = Color.Transparent;
			button.ForeColor = AdvancedUIHelper.Colors.TextLight;
			button.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
			button.TextAlign = ContentAlignment.MiddleLeft;
			button.Padding = new Padding(25, 0, 0, 0);
			button.Cursor = Cursors.Hand;
			button.FlatAppearance.MouseOverBackColor = Color.Transparent;
			
			button.Paint += (s, e) =>
			{
				var btn = s as Button;
				if (btn != null)
				{
					var rect = btn.ClientRectangle;
					
					// Draw active indicator
					if (btn.BackColor == AdvancedUIHelper.Colors.SidebarActive)
					{
						using (var brush = new SolidBrush(AdvancedUIHelper.Colors.SidebarActive))
						{
							var indicatorRect = new Rectangle(0, 0, 4, rect.Height);
							e.Graphics.FillRectangle(brush, indicatorRect);
						}
						
						// Draw background
						using (var brush = new SolidBrush(Color.FromArgb(30, AdvancedUIHelper.Colors.SidebarActive.R, 
							AdvancedUIHelper.Colors.SidebarActive.G, AdvancedUIHelper.Colors.SidebarActive.B)))
						{
							e.Graphics.FillRectangle(brush, rect);
						}
					}
					
					// Don't draw text here - let Windows Forms handle it to avoid duplication
				}
			};
			
			button.MouseEnter += (s, e) => 
			{ 
				var btn = s as Button;
				if (btn != null && btn.BackColor != AdvancedUIHelper.Colors.SidebarActive)
				{
					btn.ForeColor = Color.White;
					btn.Invalidate();
				}
			};
			
			button.MouseLeave += (s, e) => 
			{ 
				var btn = s as Button;
				if (btn != null && btn.BackColor != AdvancedUIHelper.Colors.SidebarActive)
				{
					btn.ForeColor = AdvancedUIHelper.Colors.TextLight;
					btn.Invalidate();
				}
			};
		}

		private void LoadDashboard()
		{
			LoadUserControl(new DashboardUserControl(_dbContext));
			HighlightButton(btnDashboard);
		}

		private void btnDashboard_Click(object sender, EventArgs e)
		{
			LoadUserControl(new DashboardUserControl(_dbContext));
			HighlightButton(btnDashboard);
		}

		private void btnProperties_Click(object sender, EventArgs e)
		{
			LoadUserControl(new PropertiesUserControl(_dbContext));
			HighlightButton(btnProperties);
		}

		private void btnGoodsIssuance_Click(object sender, EventArgs e)
		{
			LoadUserControl(new GoodsIssuanceUserControl(_dbContext));
			HighlightButton(btnGoodsIssuance);
		}

		private void btnMaintenance_Click(object sender, EventArgs e)
		{
			LoadUserControl(new MaintenanceUserControl(_dbContext));
			HighlightButton(btnMaintenance);
		}

		private void btnReports_Click(object sender, EventArgs e)
		{
			LoadUserControl(new ReportsUserControl(_dbContext));
			HighlightButton(btnReports);
		}

		private void btnNotifications_Click(object sender, EventArgs e)
		{
			LoadUserControl(new NotificationsUserControl());
			HighlightButton(btnNotifications);
		}

		private void btnLogout_Click(object sender, EventArgs e)
		{
			var result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result == DialogResult.Yes)
			{
				this.Hide();
				LoginForm loginForm = new LoginForm();
				loginForm.Show();
			}
		}

		private void LoadUserControl(UserControl userControl)
		{
			panelContent.Controls.Clear();
			userControl.Dock = DockStyle.Fill;
			panelContent.Controls.Add(userControl);
		}

		private void HighlightButton(Button activeButton)
		{
			btnDashboard.BackColor = Color.Transparent;
			btnDashboard.ForeColor = AdvancedUIHelper.Colors.TextLight;
			btnProperties.BackColor = Color.Transparent;
			btnProperties.ForeColor = AdvancedUIHelper.Colors.TextLight;
			btnGoodsIssuance.BackColor = Color.Transparent;
			btnGoodsIssuance.ForeColor = AdvancedUIHelper.Colors.TextLight;
			btnMaintenance.BackColor = Color.Transparent;
			btnMaintenance.ForeColor = AdvancedUIHelper.Colors.TextLight;
			btnReports.BackColor = Color.Transparent;
			btnReports.ForeColor = AdvancedUIHelper.Colors.TextLight;
			btnNotifications.BackColor = Color.Transparent;
			btnNotifications.ForeColor = AdvancedUIHelper.Colors.TextLight;
			btnSettings.BackColor = Color.Transparent;
			btnSettings.ForeColor = AdvancedUIHelper.Colors.TextLight;
			
			activeButton.BackColor = AdvancedUIHelper.Colors.SidebarActive;
			activeButton.ForeColor = Color.White;
			
			// Refresh all buttons
			btnDashboard.Invalidate();
			btnProperties.Invalidate();
			btnGoodsIssuance.Invalidate();
			btnMaintenance.Invalidate();
			btnReports.Invalidate();
			btnNotifications.Invalidate();
			btnSettings.Invalidate();
		}

		private void btnSettings_Click(object sender, EventArgs e)
		{
			LoadUserControl(new SettingsUserControl(_currentUser, _dbContext));
			HighlightButton(btnSettings);
		}

		protected override void OnFormClosed(FormClosedEventArgs e)
		{
			_dbContext?.Dispose();
			base.OnFormClosed(e);
		}
	}
}

