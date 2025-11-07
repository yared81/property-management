using System;
using System.Drawing;
using System.Windows.Forms;
using PropertyManagement.Views.Helpers;

namespace PropertyManagement.Views.UserControls
{
	public partial class NotificationsUserControl : UserControl
	{
		public NotificationsUserControl()
		{
			InitializeComponent();
			SetupModernStyles();
			LoadSampleNotifications();
		}

		private void SetupModernStyles()
		{
			this.BackColor = ModernUIHelper.Colors.Background;
			
			// Title
			lblTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
			lblTitle.ForeColor = ModernUIHelper.Colors.TextPrimary;
			
			// DataGridView styling
			dataGridViewNotifications.BackgroundColor = Color.White;
			dataGridViewNotifications.BorderStyle = BorderStyle.None;
			dataGridViewNotifications.GridColor = Color.FromArgb(230, 230, 230);
			dataGridViewNotifications.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(103, 126, 217);
			dataGridViewNotifications.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
			dataGridViewNotifications.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
			dataGridViewNotifications.ColumnHeadersHeight = 40;
			dataGridViewNotifications.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
			dataGridViewNotifications.DefaultCellStyle.ForeColor = ModernUIHelper.Colors.TextPrimary;
			dataGridViewNotifications.DefaultCellStyle.BackColor = Color.White;
			dataGridViewNotifications.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 248, 255);
			dataGridViewNotifications.DefaultCellStyle.SelectionForeColor = ModernUIHelper.Colors.TextPrimary;
			dataGridViewNotifications.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
			dataGridViewNotifications.RowTemplate.Height = 44;
			dataGridViewNotifications.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 252);
			dataGridViewNotifications.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 248, 255);
			dataGridViewNotifications.EnableHeadersVisualStyles = false;
			dataGridViewNotifications.ReadOnly = true;
			dataGridViewNotifications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridViewNotifications.MultiSelect = false;
		}

		private void LoadSampleNotifications()
		{
			dataGridViewNotifications.Rows.Add(DateTime.Now.AddHours(-2).ToString("yyyy-MM-dd HH:mm"), "New property added: Office Chair");
			dataGridViewNotifications.Rows.Add(DateTime.Now.AddHours(-5).ToString("yyyy-MM-dd HH:mm"), "Property updated: Laptop Computer");
			dataGridViewNotifications.Rows.Add(DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd HH:mm"), "Goods issued: 10 units of Printer Paper");
			dataGridViewNotifications.Rows.Add(DateTime.Now.AddDays(-2).ToString("yyyy-MM-dd HH:mm"), "Reminder: 5 items expiring soon");
			dataGridViewNotifications.Rows.Add(DateTime.Now.AddDays(-3).ToString("yyyy-MM-dd HH:mm"), "System backup completed successfully");
		}
	}
}
