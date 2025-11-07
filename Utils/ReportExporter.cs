using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using OfficeOpenXml;
using PropertyManagement.Models;

namespace PropertyManagement.Utils
{
	public static class ReportExporter
	{
		static ReportExporter()
		{
			ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
		}
		public static void ExportToCsv(IEnumerable<PropertyItem> items, string path)
		{
			var sb = new StringBuilder();
			sb.AppendLine("Property ID,Name,Category,Quantity,Expiry Date");
			foreach (var i in items)
			{
				var expiryDate = i.ExpiryDate.HasValue ? i.ExpiryDate.Value.ToString("yyyy-MM-dd") : "-";
				sb.AppendLine($"{Escape(i.PropertyId)},{Escape(i.Name)},{Escape(i.Category)},{i.Quantity},{expiryDate}");
			}
			File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
		}

		private static string Escape(string value)
		{
			if (value.Contains(",") || value.Contains("\""))
			{
				return '"' + value.Replace("\"", "\"\"") + '"';
			}
			return value;
		}

		public static void PrintToPdf(IEnumerable<PropertyItem> items)
		{
			var list = items.ToList();
			int rowIndex = 0;
			PrintDocument doc = new PrintDocument();
			doc.DocumentName = "Properties Report";
			doc.PrintPage += (s, e) =>
			{
				if (e.Graphics == null) return;
				float x = 50, y = 50;
				var fontHeader = new Font("Segoe UI", 12, FontStyle.Bold);
				var fontCell = new Font("Segoe UI", 10);
				float[] widths = { 100, 180, 150, 80, 120 };
				string[] headers = { "Property ID", "Name", "Category", "Qty", "Expiry" };

				// Header
				for (int i = 0; i < headers.Length; i++)
				{
					e.Graphics.DrawString(headers[i], fontHeader, Brushes.Black, x, y);
					x += widths[i];
				}
				y += 28;
				e.Graphics.DrawLine(Pens.Black, 50, y, 50 + widths.Sum(), y);
				y += 8;

				// Rows per page
				int rowsPerPage = (int)((e.MarginBounds.Bottom - y) / 24f);
				for (int r = 0; r < rowsPerPage && rowIndex < list.Count; r++, rowIndex++)
				{
					x = 50;
					var item = list[rowIndex];
					string[] cells =
					{
						item.PropertyId,
						item.Name,
						item.Category,
						item.Quantity.ToString(),
						item.ExpiryDate.HasValue ? item.ExpiryDate.Value.ToString("yyyy-MM-dd") : "-"
					};
					for (int i = 0; i < cells.Length; i++)
					{
						e.Graphics?.DrawString(cells[i], fontCell, Brushes.Black, x, y);
						x += widths[i];
					}
					y += 24;
				}

				e.HasMorePages = rowIndex < list.Count;
			};

			// Use system's Print to PDF by letting user choose printer
			PrintDialog dialog = new PrintDialog();
			dialog.Document = doc;
			if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
			{
				doc.Print();
			}
		}

		public static void ExportToExcel(IEnumerable<PropertyItem> items, string filePath)
		{
			var list = items.ToList();
			using (var package = new ExcelPackage())
			{
				var worksheet = package.Workbook.Worksheets.Add("Properties");
				
				// Header row
				worksheet.Cells[1, 1].Value = "Property ID";
				worksheet.Cells[1, 2].Value = "Name";
				worksheet.Cells[1, 3].Value = "Category";
				worksheet.Cells[1, 4].Value = "Quantity";
				worksheet.Cells[1, 5].Value = "Expiry Date";
				
				// Style header
				using (var range = worksheet.Cells[1, 1, 1, 5])
				{
					range.Style.Font.Bold = true;
					range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
					range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(103, 126, 217));
					range.Style.Font.Color.SetColor(System.Drawing.Color.White);
				}
				
				// Data rows
				for (int i = 0; i < list.Count; i++)
				{
					var item = list[i];
					worksheet.Cells[i + 2, 1].Value = item.PropertyId;
					worksheet.Cells[i + 2, 2].Value = item.Name;
					worksheet.Cells[i + 2, 3].Value = item.Category;
					worksheet.Cells[i + 2, 4].Value = item.Quantity;
					worksheet.Cells[i + 2, 5].Value = item.ExpiryDate.HasValue ? item.ExpiryDate.Value.ToString("yyyy-MM-dd") : "-";
				}
				
				// Auto-fit columns
				worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
				
				// Save
				var fileInfo = new FileInfo(filePath);
				package.SaveAs(fileInfo);
			}
		}

		public static void ExportMaintenanceToExcel(IEnumerable<MaintenanceRecord> records, string filePath)
		{
			var list = records.ToList();
			using (var package = new ExcelPackage())
			{
				var worksheet = package.Workbook.Worksheets.Add("Maintenance Records");
				
				// Header row
				worksheet.Cells[1, 1].Value = "Property ID";
				worksheet.Cells[1, 2].Value = "Maintenance Type";
				worksheet.Cells[1, 3].Value = "Date";
				worksheet.Cells[1, 4].Value = "Technician";
				worksheet.Cells[1, 5].Value = "Cost";
				worksheet.Cells[1, 6].Value = "Status";
				worksheet.Cells[1, 7].Value = "Description";
				
				// Style header
				using (var range = worksheet.Cells[1, 1, 1, 7])
				{
					range.Style.Font.Bold = true;
					range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
					range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(103, 126, 217));
					range.Style.Font.Color.SetColor(System.Drawing.Color.White);
				}
				
				// Data rows
				for (int i = 0; i < list.Count; i++)
				{
					var record = list[i];
					worksheet.Cells[i + 2, 1].Value = record.PropertyId;
					worksheet.Cells[i + 2, 2].Value = record.MaintenanceType;
					worksheet.Cells[i + 2, 3].Value = record.Date.ToString("yyyy-MM-dd");
					worksheet.Cells[i + 2, 4].Value = record.Technician ?? "";
					worksheet.Cells[i + 2, 5].Value = record.Cost ?? "";
					worksheet.Cells[i + 2, 6].Value = record.Status ?? "";
					worksheet.Cells[i + 2, 7].Value = record.Description;
				}
				
				// Auto-fit columns
				worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
				
				// Save
				var fileInfo = new FileInfo(filePath);
				package.SaveAs(fileInfo);
			}
		}

		public static void ExportDistributionToExcel(IEnumerable<DistributionRecord> records, string filePath)
		{
			var list = records.ToList();
			using (var package = new ExcelPackage())
			{
				var worksheet = package.Workbook.Worksheets.Add("Distribution Records");
				
				// Header row
				worksheet.Cells[1, 1].Value = "Property ID";
				worksheet.Cells[1, 2].Value = "Quantity";
				worksheet.Cells[1, 3].Value = "Distributed To";
				worksheet.Cells[1, 4].Value = "Date";
				worksheet.Cells[1, 5].Value = "Department";
				worksheet.Cells[1, 6].Value = "Reference Number";
				
				// Style header
				using (var range = worksheet.Cells[1, 1, 1, 6])
				{
					range.Style.Font.Bold = true;
					range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
					range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(103, 126, 217));
					range.Style.Font.Color.SetColor(System.Drawing.Color.White);
				}
				
				// Data rows
				for (int i = 0; i < list.Count; i++)
				{
					var record = list[i];
					worksheet.Cells[i + 2, 1].Value = record.PropertyId;
					worksheet.Cells[i + 2, 2].Value = record.Quantity;
					worksheet.Cells[i + 2, 3].Value = record.DistributedTo;
					worksheet.Cells[i + 2, 4].Value = record.Date.ToString("yyyy-MM-dd");
					worksheet.Cells[i + 2, 5].Value = record.Department ?? "";
					worksheet.Cells[i + 2, 6].Value = record.ReferenceNumber ?? "";
				}
				
				// Auto-fit columns
				worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
				
				// Save
				var fileInfo = new FileInfo(filePath);
				package.SaveAs(fileInfo);
			}
		}
	}
}
