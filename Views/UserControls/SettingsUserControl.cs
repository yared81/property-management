using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PropertyManagement.Data;
using PropertyManagement.Models;
using PropertyManagement.Services;
using PropertyManagement.Views.Helpers;

namespace PropertyManagement.Views.UserControls
{
	public partial class SettingsUserControl : UserControl
	{
		private readonly User _currentUser;
		private readonly DatabaseContext _dbContext;
		private AuthService? _authService;

		public SettingsUserControl(User currentUser, DatabaseContext dbContext)
		{
			_currentUser = currentUser;
			_dbContext = dbContext;
			InitializeComponent();
			SetupAdvancedStyles();
			_authService = new AuthService(_dbContext);
		}

		private void SetupAdvancedStyles()
		{
			this.BackColor = AdvancedUIHelper.Colors.Background;
			this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
			
			// Title
			lblTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point);
			lblTitle.ForeColor = AdvancedUIHelper.Colors.TextPrimary;
			
			// Style password inputs with advanced design
			StyleAdvancedPasswordInput(txtCurrent);
			StyleAdvancedPasswordInput(txtNew);
			StyleAdvancedPasswordInput(txtConfirm);
			
			// Style labels
			StyleFormLabel(lblCurrent);
			StyleFormLabel(lblNew);
			StyleFormLabel(lblConfirm);
			
			// Style button with gradient
			AdvancedUIHelper.ApplyAdvancedButtonStyle(btnSave, AdvancedUIHelper.Colors.Primary, 
				AdvancedUIHelper.Colors.PrimaryLight, 12);
			btnSave.Size = new Size(240, 52);
			btnSave.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
			btnSave.Click += BtnSave_Click;
			AdvancedUIHelper.AnimateButtonClick(btnSave);
			
			// Style checkbox
			chkShow.Font = new Font("Segoe UI", 10.5F);
			chkShow.ForeColor = AdvancedUIHelper.Colors.TextSecondary;
			chkShow.CheckedChanged += ChkShow_CheckedChanged;
		}

		private void StyleAdvancedPasswordInput(TextBox txt)
		{
			txt.BorderStyle = BorderStyle.None;
			txt.BackColor = AdvancedUIHelper.Colors.BorderLight;
			txt.Font = new Font("Segoe UI", 11F);
			txt.ForeColor = AdvancedUIHelper.Colors.TextPrimary;
			txt.Height = 42;
			txt.Padding = new Padding(15, 12, 15, 12);
			txt.UseSystemPasswordChar = true;
			
			txt.Paint += (s, e) =>
			{
				var textBox = s as TextBox;
				if (textBox != null)
				{
					var rect = new Rectangle(0, 0, textBox.Width - 1, textBox.Height - 1);
					using (var path = AdvancedUIHelper.GetRoundedRectanglePath(rect, 10))
					using (var pen = new Pen(AdvancedUIHelper.Colors.Border, 2))
					{
						e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
						e.Graphics.DrawPath(pen, path);
					}
				}
			};
			
			txt.Enter += (s, e) => {
				txt.BackColor = Color.White;
				txt.Invalidate();
			};
			
			txt.Leave += (s, e) => {
				txt.BackColor = AdvancedUIHelper.Colors.BorderLight;
				txt.Invalidate();
			};
		}

		private void ChkShow_CheckedChanged(object? sender, EventArgs e)
		{
			bool show = chkShow.Checked;
			txtCurrent.UseSystemPasswordChar = !show;
			txtNew.UseSystemPasswordChar = !show;
			txtConfirm.UseSystemPasswordChar = !show;
		}

		private void BtnSave_Click(object? sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtCurrent.Text))
			{
				MessageBox.Show("Please enter your current password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			
			if (string.IsNullOrWhiteSpace(txtNew.Text) || txtNew.Text.Length < 6)
			{
				MessageBox.Show("New password must be at least 6 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			
			if (txtNew.Text != txtConfirm.Text)
			{
				MessageBox.Show("New password and confirmation do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				// Verify current password
				var user = _authService?.Authenticate(_currentUser.Username, txtCurrent.Text);
				if (user == null)
				{
					MessageBox.Show("Current password is incorrect.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				// Update password in database
				if (_authService?.UpdatePassword(_currentUser.Username, txtNew.Text) == true)
				{
					MessageBox.Show("Password updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
					
					// Clear form
					txtCurrent.Clear();
					txtNew.Clear();
					txtConfirm.Clear();
					chkShow.Checked = false;
				}
				else
				{
					MessageBox.Show("Failed to update password. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Error updating password: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void StyleFormLabel(Label lbl)
		{
			lbl.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular);
			lbl.ForeColor = AdvancedUIHelper.Colors.TextSecondary;
			lbl.AutoSize = true;
		}
	}
}
