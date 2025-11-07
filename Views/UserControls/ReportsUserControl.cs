using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PropertyManagement.Data;
using PropertyManagement.Services;
using PropertyManagement.Utils;
using PropertyManagement.Views.Helpers;
using PropertyManagement.Models;

namespace PropertyManagement.Views.UserControls
{
	public partial class ReportsUserControl : UserControl
	{
		private readonly DatabaseContext _dbContext;
		private SqliteRepository? _repository;

		public ReportsUserControl(DatabaseContext dbContext)
		{
			_dbContext = dbContext;
			InitializeComponent();
			SetupAdvancedStyles();
			LoadReportStats();
		}

		private void SetupAdvancedStyles()
		{
			this.BackColor = AdvancedUIHelper.Colors.Background;
			this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
			
			// Title
			lblTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point);
			lblTitle.ForeColor = AdvancedUIHelper.Colors.TextPrimary;
			
			// Message
			lblMessage.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
			lblMessage.ForeColor = AdvancedUIHelper.Colors.TextSecondary;
			
			// Advanced Buttons with gradients
			AdvancedUIHelper.ApplyAdvancedButtonStyle(btnExportPDF, AdvancedUIHelper.Colors.Danger, 
				AdvancedUIHelper.LightenColor(AdvancedUIHelper.Colors.Danger, 15), 12);
			AdvancedUIHelper.ApplyAdvancedButtonStyle(btnExportExcel, AdvancedUIHelper.Colors.Secondary, 
				AdvancedUIHelper.Colors.SecondaryLight, 12);
			
			btnExportPDF.Size = new Size(320, 75);
			btnExportExcel.Size = new Size(320, 75);
			btnExportPDF.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
			btnExportExcel.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
		}

		private void LoadReportStats()
		{
			try
			{
				_repository = new SqliteRepository(_dbContext);
				var properties = _repository.GetAllProperties().ToList();
				var maintenance = _repository.GetAllMaintenanceRecords().ToList();
				var distributions = _repository.GetAllDistributionRecords().ToList();
				
				lblMessage.Text = $"Properties: {properties.Count} | Maintenance: {maintenance.Count} | Distributions: {distributions.Count}";
			}
			catch (Exception ex)
			{
				lblMessage.Text = $"Error loading stats: {ex.Message}";
			}
		}

		private void btnExportPDF_Click(object sender, EventArgs e)
		{
			try
			{
				if (cbReportType.SelectedIndex < 0)
				{
					MessageBox.Show("Please select a report type first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (_repository == null) _repository = new SqliteRepository(_dbContext);
				
				var reportType = cbReportType.Text;
				if (reportType == "Properties Report")
				{
					var items = _repository.GetAllProperties();
					ReportExporter.PrintToPdf(items);
				}
				else
				{
					MessageBox.Show("PDF export is currently available for Properties Report only.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Error generating PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnExportExcel_Click(object sender, EventArgs e)
		{
			try
			{
				if (cbReportType.SelectedIndex < 0)
				{
					MessageBox.Show("Please select a report type first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				if (_repository == null) _repository = new SqliteRepository(_dbContext);
				
				var reportType = cbReportType.Text;
				string defaultFileName;
				
				using var sfd = new SaveFileDialog
				{
					Filter = "Excel Files (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.csv"
				};
				
				if (reportType == "Properties Report")
				{
					var items = _repository.GetAllProperties();
					defaultFileName = $"Properties_{DateTime.Now:yyyyMMdd}.xlsx";
					sfd.FileName = defaultFileName;
					
					if (sfd.ShowDialog() == DialogResult.OK)
					{
						if (sfd.FileName.EndsWith(".xlsx"))
						{
							ReportExporter.ExportToExcel(items, sfd.FileName);
							MessageBox.Show("Properties exported to Excel successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
						else
						{
							ReportExporter.ExportToCsv(items, sfd.FileName);
							MessageBox.Show("Properties exported to CSV successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
					}
				}
				else if (reportType == "Maintenance Report")
				{
					var records = _repository.GetAllMaintenanceRecords();
					defaultFileName = $"Maintenance_{DateTime.Now:yyyyMMdd}.xlsx";
					sfd.FileName = defaultFileName;
					
					if (sfd.ShowDialog() == DialogResult.OK)
					{
						if (sfd.FileName.EndsWith(".xlsx"))
						{
							ReportExporter.ExportMaintenanceToExcel(records, sfd.FileName);
							MessageBox.Show("Maintenance records exported to Excel successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
						else
						{
							MessageBox.Show("CSV export for Maintenance records is not yet implemented.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
					}
				}
				else if (reportType == "Distribution Report")
				{
					var records = _repository.GetAllDistributionRecords();
					defaultFileName = $"Distribution_{DateTime.Now:yyyyMMdd}.xlsx";
					sfd.FileName = defaultFileName;
					
					if (sfd.ShowDialog() == DialogResult.OK)
					{
						if (sfd.FileName.EndsWith(".xlsx"))
						{
							ReportExporter.ExportDistributionToExcel(records, sfd.FileName);
							MessageBox.Show("Distribution records exported to Excel successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
						else
						{
							MessageBox.Show("CSV export for Distribution records is not yet implemented.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Error exporting: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}

