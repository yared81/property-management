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
	public partial class MaintenanceUserControl : UserControl
	{
		private readonly DatabaseContext? _dbContext;
		private SqliteRepository? _repository;

		public MaintenanceUserControl(DatabaseContext? dbContext = null)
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
					Text = "Record maintenance, repairs, and service activities for properties. Track service history, costs, and technician information.",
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
			StyleAdvancedFormInput(txtTechnician);
			StyleAdvancedFormInput(txtDescription);
			StyleAdvancedFormInput(txtCost);
			StyleAdvancedComboBox(cbMaintenanceType);
			StyleAdvancedComboBox(cbStatus);
			StyleAdvancedDateInput(dtpDate);
			
			// Style labels
			StyleFormLabel(lblPropertyId);
			StyleFormLabel(lblMaintenanceType);
			StyleFormLabel(lblDate);
			StyleFormLabel(lblTechnician);
			StyleFormLabel(lblDescription);
			StyleFormLabel(lblCost);
			StyleFormLabel(lblStatus);
			
			// Style button with gradient
			AdvancedUIHelper.ApplyAdvancedButtonStyle(btnRecord, AdvancedUIHelper.Colors.Secondary, AdvancedUIHelper.Colors.SecondaryLight, 10);
			btnRecord.Size = new Size(220, 50);
			btnRecord.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
			btnRecord.Click += BtnRecord_Click;
			AdvancedUIHelper.AnimateButtonClick(btnRecord);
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

		private void StyleAdvancedComboBox(ComboBox cb)
		{
			cb.Font = new Font("Segoe UI", 11F);
			cb.Height = 45;
			cb.FlatStyle = FlatStyle.Flat;
			cb.BackColor = AdvancedUIHelper.Colors.BorderLight;
			cb.ForeColor = AdvancedUIHelper.Colors.TextPrimary;
		}

		private void StyleAdvancedDateInput(DateTimePicker dtp)
		{
			dtp.Font = new Font("Segoe UI", 11F);
			dtp.Height = 45;
			dtp.Format = DateTimePickerFormat.Short;
			dtp.CalendarForeColor = AdvancedUIHelper.Colors.TextPrimary;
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

		private void BtnRecord_Click(object? sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtPropertyId.Text) || string.IsNullOrWhiteSpace(cbMaintenanceType.Text) || string.IsNullOrWhiteSpace(txtDescription.Text))
			{
				MessageBox.Show("Please fill in all required fields:\n• Property ID\n• Maintenance Type\n• Description", 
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
				}
				
				var technician = txtTechnician.Text.Trim();
				var cost = txtCost.Text.Trim();
				var status = cbStatus.Text;
				
				// Save to database
				if (_repository != null)
				{
					var record = new MaintenanceRecord
					{
						PropertyId = txtPropertyId.Text.Trim(),
						MaintenanceType = cbMaintenanceType.Text,
						Date = dtpDate.Value,
						Technician = string.IsNullOrEmpty(technician) ? null : technician,
						Cost = string.IsNullOrEmpty(cost) ? null : cost,
						Status = string.IsNullOrEmpty(status) ? null : status,
						Description = txtDescription.Text.Trim()
					};
					
					_repository.AddMaintenanceRecord(record);
				}
				
				MessageBox.Show($"✓ Maintenance Recorded Successfully\n\n" +
					$"Property: {txtPropertyId.Text}\n" +
					$"Type: {cbMaintenanceType.Text}\n" +
					$"Date: {dtpDate.Value:dd MMM yyyy}\n" +
					$"Description: {txtDescription.Text}\n" +
					$"{(string.IsNullOrEmpty(technician) ? "" : $"Technician: {technician}\n")}" +
					$"{(string.IsNullOrEmpty(cost) ? "" : $"Cost: {cost}\n")}" +
					$"{(string.IsNullOrEmpty(status) ? "" : $"Status: {status}\n")}", 
					"Maintenance Recorded", MessageBoxButtons.OK, MessageBoxIcon.Information);
				
				// Clear form
				txtPropertyId.Clear();
				cbMaintenanceType.SelectedIndex = -1;
				txtDescription.Clear();
				txtTechnician.Clear();
				txtCost.Clear();
				cbStatus.SelectedIndex = -1;
				dtpDate.Value = DateTime.Now;
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Error recording maintenance: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}

