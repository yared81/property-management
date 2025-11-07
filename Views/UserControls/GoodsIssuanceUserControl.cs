using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PropertyManagement.Views.Helpers;
using PropertyManagement.Data;
using PropertyManagement.Services;
using PropertyManagement.Models;

namespace PropertyManagement.Views.UserControls
{
	public partial class GoodsIssuanceUserControl : UserControl
	{
		private readonly DatabaseContext? _dbContext;
		private SqliteRepository? _repository;

		public GoodsIssuanceUserControl(DatabaseContext? dbContext = null)
		{
			_dbContext = dbContext;
			InitializeComponent();
			SetupAdvancedStyles();
			LoadAvailableProperties();
		}

		private void SetupAdvancedStyles()
		{
			this.BackColor = AdvancedUIHelper.Colors.Background;
			this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
			
			// Title
			lblTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point);
			lblTitle.ForeColor = AdvancedUIHelper.Colors.TextPrimary;
			
			// Description label
			if (Controls.Find("lblDescription", true).Length == 0)
			{
				var lblDesc = new Label
				{
					Name = "lblDescription",
					Text = "Record items distributed to departments, offices, or personnel for asset tracking and accountability.",
					Font = new Font("Segoe UI", 11F, FontStyle.Regular),
					ForeColor = AdvancedUIHelper.Colors.TextSecondary,
					Location = new Point(20, 70),
					Size = new Size(900, 30),
					AutoSize = false
				};
				panelMain.Controls.Add(lblDesc);
			}
			
			// Style form inputs with advanced design
			StyleAdvancedFormInput(txtPropertyId);
			StyleAdvancedFormInput(txtIssuedTo);
			StyleAdvancedFormInput(txtDepartment);
			StyleAdvancedFormInput(txtReference);
			StyleAdvancedNumericInput(nudQty);
			StyleAdvancedDateInput(dtpDate);
			
			// Style labels
			StyleFormLabel(lblPropertyId);
			StyleFormLabel(lblQty);
			StyleFormLabel(lblIssuedTo);
			StyleFormLabel(lblDate);
			
			// Style button with gradient
			AdvancedUIHelper.ApplyAdvancedButtonStyle(btnIssue, AdvancedUIHelper.Colors.Secondary, AdvancedUIHelper.Colors.SecondaryLight, 10);
			btnIssue.Size = new Size(220, 50);
			btnIssue.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
			btnIssue.Click += BtnIssue_Click;
			AdvancedUIHelper.AnimateButtonClick(btnIssue);
		}

		private void StyleAdvancedFormInput(TextBox txt)
		{
			txt.BorderStyle = BorderStyle.None;
			txt.BackColor = AdvancedUIHelper.Colors.BorderLight;
			txt.Font = new Font("Segoe UI", 11F);
			txt.ForeColor = AdvancedUIHelper.Colors.TextPrimary;
			txt.Height = 45;
			txt.Padding = new Padding(12, 12, 12, 12);
			
			txt.Paint += (s, e) =>
			{
				var textBox = s as TextBox;
				if (textBox != null)
				{
					var rect = new Rectangle(0, 0, textBox.Width - 1, textBox.Height - 1);
					using (var path = AdvancedUIHelper.GetRoundedRectanglePath(rect, 8))
					using (var pen = new Pen(AdvancedUIHelper.Colors.Border, 1.5f))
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

		private void StyleAdvancedNumericInput(NumericUpDown nud)
		{
			nud.Font = new Font("Segoe UI", 11F);
			nud.Height = 45;
			nud.BorderStyle = BorderStyle.None;
			nud.BackColor = AdvancedUIHelper.Colors.BorderLight;
		}

		private void StyleAdvancedDateInput(DateTimePicker dtp)
		{
			dtp.Font = new Font("Segoe UI", 11F);
			dtp.Height = 45;
			dtp.Format = DateTimePickerFormat.Short;
			dtp.CalendarForeColor = AdvancedUIHelper.Colors.TextPrimary;
		}

		private void StyleFormInput(TextBox txt)
		{
			txt.BorderStyle = BorderStyle.FixedSingle;
			txt.BackColor = Color.FromArgb(250, 250, 252);
			txt.Font = new Font("Segoe UI", 11F);
			txt.ForeColor = Color.FromArgb(33, 33, 33);
			txt.Height = 36;
			txt.Enter += (s, e) => txt.BackColor = Color.White;
			txt.Leave += (s, e) => txt.BackColor = Color.FromArgb(250, 250, 252);
		}

		private void StyleNumericInput(NumericUpDown nud)
		{
			nud.Font = new Font("Segoe UI", 11F);
			nud.Height = 36;
			nud.BorderStyle = BorderStyle.FixedSingle;
		}

		private void StyleDateInput(DateTimePicker dtp)
		{
			dtp.Font = new Font("Segoe UI", 11F);
			dtp.Height = 36;
			dtp.Format = DateTimePickerFormat.Short;
		}

		private void StyleFormLabel(Label lbl)
		{
			lbl.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular);
			lbl.ForeColor = AdvancedUIHelper.Colors.TextSecondary;
			lbl.AutoSize = true;
		}

		private void LoadAvailableProperties()
		{
			try
			{
				if (_dbContext != null)
				{
					_repository = new SqliteRepository(_dbContext);
				}
			}
			catch { }
		}

		private void BtnIssue_Click(object? sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtPropertyId.Text) || nudQty.Value <= 0 || string.IsNullOrWhiteSpace(txtIssuedTo.Text))
			{
				MessageBox.Show("Please fill in all required fields:\n• Property ID\n• Quantity (must be > 0)\n• Distributed To (person/department)", 
					"Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			
			try
			{
				// Verify property exists
				if (_repository != null)
				{
					var property = _repository.GetPropertyById(txtPropertyId.Text);
					if (property == null)
					{
						MessageBox.Show($"Property ID '{txtPropertyId.Text}' not found in the system.", 
							"Property Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					
					if (nudQty.Value > property.Quantity)
					{
						MessageBox.Show($"Insufficient stock. Available: {property.Quantity} units. Requested: {nudQty.Value} units.", 
							"Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
				}
				
				var dept = Controls.Find("txtDepartment", true).Length > 0 ? 
					(Controls.Find("txtDepartment", true)[0] as TextBox)?.Text?.Trim() ?? "" : "";
				var refNum = Controls.Find("txtReference", true).Length > 0 ? 
					(Controls.Find("txtReference", true)[0] as TextBox)?.Text?.Trim() ?? "" : "";
				
				// Update property quantity
				if (_repository != null)
				{
					var property = _repository.GetPropertyById(txtPropertyId.Text.Trim());
					if (property != null)
					{
						property.Quantity -= (int)nudQty.Value;
						_repository.UpdateProperty(property);
					}
					
					// Save distribution record to database
					var record = new DistributionRecord
					{
						PropertyId = txtPropertyId.Text.Trim(),
						Quantity = (int)nudQty.Value,
						DistributedTo = txtIssuedTo.Text.Trim(),
						Date = dtpDate.Value,
						Department = string.IsNullOrEmpty(dept) ? null : dept,
						ReferenceNumber = string.IsNullOrEmpty(refNum) ? null : refNum
					};
					
					_repository.AddDistributionRecord(record);
				}
				
				MessageBox.Show($"✓ Distribution Recorded Successfully\n\n" +
					$"Property: {txtPropertyId.Text}\n" +
					$"Quantity: {nudQty.Value} units\n" +
					$"Distributed To: {txtIssuedTo.Text}\n" +
					$"{(string.IsNullOrEmpty(dept) ? "" : $"Department: {dept}\n")}" +
					$"{(string.IsNullOrEmpty(refNum) ? "" : $"Reference: {refNum}\n")}" +
					$"Date: {dtpDate.Value:dd MMM yyyy}", 
					"Goods Distributed", MessageBoxButtons.OK, MessageBoxIcon.Information);
				
				// Clear form
				txtPropertyId.Clear();
				nudQty.Value = 1;
				txtIssuedTo.Clear();
				if (Controls.Find("txtDepartment", true).Length > 0)
					(Controls.Find("txtDepartment", true)[0] as TextBox)?.Clear();
				if (Controls.Find("txtReference", true).Length > 0)
					(Controls.Find("txtReference", true)[0] as TextBox)?.Clear();
				dtpDate.Value = DateTime.Now;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Error recording distribution: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
