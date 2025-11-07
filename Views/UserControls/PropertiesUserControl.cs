using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PropertyManagement.Models;
using PropertyManagement.Data;
using PropertyManagement.Services;
using PropertyManagement.Views.Forms;
using PropertyManagement.Utils;
using PropertyManagement.Views.Helpers;

namespace PropertyManagement.Views.UserControls
{
	public partial class PropertiesUserControl : UserControl
	{
		private readonly DatabaseContext _dbContext;
		private SqliteRepository? _repository;
		private readonly BindingSource _bindingSource = new BindingSource();
		private List<PropertyItem> _allItems = new List<PropertyItem>();
		private List<PropertyItem> _filtered = new List<PropertyItem>();

		// Pagination
		private int _currentPage = 1;
		private int _pageSize = 10;

		// Master-detail controls (created in code)
		private Panel _panelDetails = new Panel();
		private Label _lblDetailTitle = new Label();
		private Label _lblId = new Label();
		private Label _lblName = new Label();
		private Label _lblCategory = new Label();
		private Label _lblQuantity = new Label();
		private Label _lblExpiry = new Label();

		// Pagination controls
		private Panel _panelPagination = new Panel();
		private Button _btnPrev = new Button();
		private Button _btnNext = new Button();
		private ComboBox _cbPageSize = new ComboBox();
		private Label _lblPageInfo = new Label();

		public PropertiesUserControl(DatabaseContext dbContext)
		{
			_dbContext = dbContext;
			InitializeComponent();
			SetupAdvancedStyles();
			InitializeMasterDetail();
			InitializePaginationControls();
			InitializeGridBehaviors();
			RefreshData();
		}

		private void SetupAdvancedStyles()
		{
			this.BackColor = AdvancedUIHelper.Colors.Background;
			this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
			
			// Title with better spacing
			lblTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point);
			lblTitle.ForeColor = AdvancedUIHelper.Colors.TextPrimary;
			lblTitle.Margin = new Padding(0, 0, 0, 10);
			
			// Enhanced Buttons with advanced styling
			AdvancedUIHelper.ApplyAdvancedButtonStyle(btnAdd, AdvancedUIHelper.Colors.Secondary, AdvancedUIHelper.Colors.SecondaryLight, 10);
			AdvancedUIHelper.ApplyAdvancedButtonStyle(btnEdit, AdvancedUIHelper.Colors.Warning, AdvancedUIHelper.Colors.Accent, 10);
			AdvancedUIHelper.ApplyAdvancedButtonStyle(btnDelete, AdvancedUIHelper.Colors.Danger, AdvancedUIHelper.LightenColor(AdvancedUIHelper.Colors.Danger, 10), 10);
			
			// Enhanced TextBox with focus effects
			StyleSearchBox(txtSearch);
			
			// Enhanced DataGridView with advanced styling
			dataGridViewProperties.BackgroundColor = AdvancedUIHelper.Colors.CardBackground;
			dataGridViewProperties.BorderStyle = BorderStyle.None;
			dataGridViewProperties.GridColor = AdvancedUIHelper.Colors.Border;
			dataGridViewProperties.ColumnHeadersDefaultCellStyle.BackColor = AdvancedUIHelper.Colors.Primary;
			dataGridViewProperties.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
			dataGridViewProperties.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
			dataGridViewProperties.ColumnHeadersDefaultCellStyle.SelectionBackColor = AdvancedUIHelper.Colors.Primary;
			dataGridViewProperties.ColumnHeadersHeight = 45;
			dataGridViewProperties.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F);
			dataGridViewProperties.DefaultCellStyle.ForeColor = AdvancedUIHelper.Colors.TextPrimary;
			dataGridViewProperties.DefaultCellStyle.BackColor = Color.White;
			dataGridViewProperties.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 248, 255);
			dataGridViewProperties.DefaultCellStyle.SelectionForeColor = Color.Black;
			dataGridViewProperties.DefaultCellStyle.Padding = new Padding(12, 6, 12, 6);
			dataGridViewProperties.RowTemplate.Height = 48;
			dataGridViewProperties.AlternatingRowsDefaultCellStyle.BackColor = AdvancedUIHelper.Colors.BorderLight;
			dataGridViewProperties.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 248, 255);
			dataGridViewProperties.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;
			
			// Handle cell formatting to make selected cells bold and format expiry dates
			dataGridViewProperties.CellFormatting += (s, e) =>
			{
				if (e.RowIndex >= 0 && e.RowIndex < dataGridViewProperties.Rows.Count && dataGridViewProperties.Rows.Count > 0)
				{
					var row = dataGridViewProperties.Rows[e.RowIndex];
					if (row != null && e.CellStyle != null)
					{
						// Make selected cells bold
						if (row.Selected)
						{
							e.CellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
							e.CellStyle.ForeColor = Color.Black;
						}
						
						// Format ExpiryDate column to show "-" for null values
						if (e.ColumnIndex >= 0 && dataGridViewProperties.Columns[e.ColumnIndex].DataPropertyName == nameof(PropertyItem.ExpiryDate))
						{
							if (row.DataBoundItem is PropertyItem item && !item.ExpiryDate.HasValue)
							{
								e.Value = "-";
								e.FormattingApplied = true;
							}
							else if (e.Value is DateTime date)
							{
								e.Value = date.ToString("dd MMM yyyy");
								e.FormattingApplied = true;
							}
						}
					}
				}
			};
			dataGridViewProperties.EnableHeadersVisualStyles = false;
			// Enable cell editing
			dataGridViewProperties.ReadOnly = false;
			dataGridViewProperties.AllowUserToAddRows = false;
			dataGridViewProperties.AllowUserToDeleteRows = false;
		}

		private void StyleSearchBox(TextBox textBox)
		{
			textBox.BorderStyle = BorderStyle.FixedSingle;
			textBox.BackColor = Color.FromArgb(250, 250, 252);
			textBox.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
			textBox.ForeColor = Color.FromArgb(33, 33, 33);
			textBox.Enter += (s, e) => {
				textBox.BackColor = Color.White;
				textBox.BorderStyle = BorderStyle.FixedSingle;
			};
			textBox.Leave += (s, e) => {
				textBox.BackColor = Color.FromArgb(250, 250, 252);
			};
		}


		private void InitializeGridBehaviors()
		{
			dataGridViewProperties.AutoGenerateColumns = false;
			dataGridViewProperties.Columns[0].DataPropertyName = nameof(PropertyItem.PropertyId);
			dataGridViewProperties.Columns[1].DataPropertyName = nameof(PropertyItem.Name);
			dataGridViewProperties.Columns[2].DataPropertyName = nameof(PropertyItem.Category);
			dataGridViewProperties.Columns[3].DataPropertyName = nameof(PropertyItem.Quantity);
			dataGridViewProperties.Columns[4].DataPropertyName = nameof(PropertyItem.ExpiryDate);

			// Make PropertyId read-only, others editable
			dataGridViewProperties.Columns[0].ReadOnly = true;
			dataGridViewProperties.Columns[1].ReadOnly = false;
			dataGridViewProperties.Columns[2].ReadOnly = false;
			dataGridViewProperties.Columns[3].ReadOnly = false;
			dataGridViewProperties.Columns[4].ReadOnly = false;

			foreach (DataGridViewColumn col in dataGridViewProperties.Columns)
			{
				col.SortMode = DataGridViewColumnSortMode.Programmatic;
			}

			dataGridViewProperties.DataSource = _bindingSource;
			dataGridViewProperties.SelectionChanged += DataGridViewProperties_SelectionChanged;
			dataGridViewProperties.ColumnHeaderMouseClick += DataGridViewProperties_ColumnHeaderMouseClick;
			dataGridViewProperties.CellValueChanged += DataGridViewProperties_CellValueChanged;
			dataGridViewProperties.CellEndEdit += DataGridViewProperties_CellEndEdit;
		}

		private void DataGridViewProperties_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
			{
				var row = dataGridViewProperties.Rows[e.RowIndex];
				if (row.DataBoundItem is PropertyItem item)
				{
					// Handle ExpiryDate column specially - if user types "-" or empty, set to null
					if (dataGridViewProperties.Columns[e.ColumnIndex].DataPropertyName == nameof(PropertyItem.ExpiryDate))
					{
						var cellValue = dataGridViewProperties.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
						if (cellValue == null || cellValue.ToString() == "-" || string.IsNullOrWhiteSpace(cellValue.ToString()))
						{
							item.ExpiryDate = null;
						}
						else if (cellValue is DateTime date)
						{
							item.ExpiryDate = date;
						}
						else if (DateTime.TryParse(cellValue.ToString(), out var parsedDate))
						{
							item.ExpiryDate = parsedDate;
						}
					}
					
					try
					{
						if (_repository != null)
						{
							_repository.UpdateProperty(item);
							RefreshData();
						}
					}
					catch (Exception ex)
					{
						MessageBox.Show($"Error updating property: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
						RefreshData(); // Reload to revert changes
					}
				}
			}
		}

		private void DataGridViewProperties_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
		{
			// Validation can be added here if needed
		}

		private void DataGridViewProperties_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
		{
			var col = dataGridViewProperties.Columns[e.ColumnIndex];
			bool ascending = col.HeaderCell.SortGlyphDirection != SortOrder.Ascending;
			Func<PropertyItem, object?> keySelector = col.DataPropertyName switch
			{
				nameof(PropertyItem.PropertyId) => (PropertyItem p) => (object?)p.PropertyId,
				nameof(PropertyItem.Name) => (PropertyItem p) => (object?)p.Name,
				nameof(PropertyItem.Category) => (PropertyItem p) => (object?)p.Category,
				nameof(PropertyItem.Quantity) => (PropertyItem p) => (object?)p.Quantity,
				nameof(PropertyItem.ExpiryDate) => (PropertyItem p) => (object?)p.ExpiryDate,
				_ => (PropertyItem p) => (object?)p.Name
			};
			_filtered = ascending ? _filtered.OrderBy(keySelector).ToList() : _filtered.OrderByDescending(keySelector).ToList();
			col.HeaderCell.SortGlyphDirection = ascending ? SortOrder.Ascending : SortOrder.Descending;
			_currentPage = 1;
			ApplyPagination();
		}

		private void InitializeMasterDetail()
		{
			// Change DataGridView to not dock fully, leave space for detail panel
			dataGridViewProperties.Dock = DockStyle.None;
			dataGridViewProperties.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			
			// Detail panel positioned to the right
			_panelDetails.Dock = DockStyle.Right;
			_panelDetails.Width = 380;
			_panelDetails.BackColor = Color.White;
			_panelDetails.Padding = new Padding(20);
			_panelDetails.BorderStyle = BorderStyle.None;
			_panelDetails.MinimumSize = new Size(380, 0);
			_panelDetails.AutoScroll = true;

			_lblDetailTitle.Text = "Property Details";
			_lblDetailTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
			_lblDetailTitle.ForeColor = AdvancedUIHelper.Colors.Primary;
			_lblDetailTitle.Location = new Point(20, 20);
			_lblDetailTitle.AutoSize = true;
			_lblDetailTitle.Width = 340;

			int y = 70; int step = 60; // Increased step for better spacing
			SetupDetailLabel(_lblId, ref y, step);
			SetupDetailLabel(_lblName, ref y, step);
			SetupDetailLabel(_lblCategory, ref y, step);
			SetupDetailLabel(_lblQuantity, ref y, step);
			SetupDetailLabel(_lblExpiry, ref y, step);

			_panelDetails.Controls.AddRange(new Control[] { _lblDetailTitle, _lblId, _lblName, _lblCategory, _lblQuantity, _lblExpiry });
			panelMain.Controls.Add(_panelDetails);
			_panelDetails.BringToFront();
		}

		private void SetupDetailLabel(Label label, ref int y, int step)
		{
			label.AutoSize = false;
			label.Width = 340;
			label.Height = 65; // Increased height for better readability
			label.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
			label.ForeColor = AdvancedUIHelper.Colors.TextPrimary;
			label.BackColor = Color.Transparent;
			label.Location = new Point(20, y);
			label.Padding = new Padding(10, 8, 10, 8);
			label.TextAlign = ContentAlignment.TopLeft;
			label.UseCompatibleTextRendering = true;
			label.MinimumSize = new Size(340, 65);
			y += step + 15; // Increased spacing between labels
		}

		private void InitializePaginationControls()
		{
			_panelPagination.Dock = DockStyle.Bottom;
			_panelPagination.Height = 50;
			_panelPagination.BackColor = Color.White;
			_panelPagination.Padding = new Padding(15, 8, 15, 8);
			_panelPagination.BorderStyle = BorderStyle.None;

			// Style Prev button
			_btnPrev.Text = "◀ Previous";
			_btnPrev.Width = 100;
			_btnPrev.Height = 32;
			_btnPrev.Location = new Point(15, 9);
			StylePaginationButton(_btnPrev);
			_btnPrev.Click += (s, e) => { if (_currentPage > 1) { _currentPage--; ApplyPagination(); } };

			// Style Next button
			_btnNext.Text = "Next ▶";
			_btnNext.Width = 100;
			_btnNext.Height = 32;
			_btnNext.Location = new Point(125, 9);
			StylePaginationButton(_btnNext);
			_btnNext.Click += (s, e) => { int pages = TotalPages(); if (_currentPage < pages) { _currentPage++; ApplyPagination(); } };

			// Style page size combo
			_cbPageSize.DropDownStyle = ComboBoxStyle.DropDownList;
			_cbPageSize.Items.AddRange(new object[] { 5, 10, 20, 50 });
			_cbPageSize.SelectedIndex = 1; // 10
			_cbPageSize.Width = 80;
			_cbPageSize.Height = 32;
			_cbPageSize.Location = new Point(240, 9);
			_cbPageSize.FlatStyle = FlatStyle.Flat;
			_cbPageSize.Font = new Font("Segoe UI", 10F);
			_cbPageSize.SelectedIndexChanged += (s, e) => { _pageSize = Convert.ToInt32(_cbPageSize.SelectedItem); _currentPage = 1; ApplyPagination(); };

			// Style page info label
			_lblPageInfo.AutoSize = true;
			_lblPageInfo.Location = new Point(340, 15);
			_lblPageInfo.Font = new Font("Segoe UI", 10F);
			_lblPageInfo.ForeColor = ModernUIHelper.Colors.TextSecondary;

			_panelPagination.Controls.AddRange(new Control[] { _btnPrev, _btnNext, _cbPageSize, _lblPageInfo });
			panelMain.Controls.Add(_panelPagination);
			_panelPagination.BringToFront();
			panelButtons.BringToFront();
		}

		private void StylePaginationButton(Button btn)
		{
			btn.FlatStyle = FlatStyle.Flat;
			btn.FlatAppearance.BorderSize = 1;
			btn.FlatAppearance.BorderColor = Color.FromArgb(230, 230, 230);
			btn.BackColor = Color.White;
			btn.ForeColor = ModernUIHelper.Colors.TextPrimary;
			btn.Font = new Font("Segoe UI", 10F);
			btn.Cursor = Cursors.Hand;
			btn.MouseEnter += (s, e) => { btn.BackColor = Color.FromArgb(250, 250, 252); btn.FlatAppearance.BorderColor = ModernUIHelper.Colors.Primary; };
			btn.MouseLeave += (s, e) => { btn.BackColor = Color.White; btn.FlatAppearance.BorderColor = Color.FromArgb(230, 230, 230); };
		}

		private void InitializeToolbarData()
		{
			// Populate category filter
			var categories = _allItems.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();
			categories.Insert(0, "All");
			cbCategory.DataSource = categories;
			cbCategory.SelectedIndex = 0;
			
			// Style toolbar controls
			StyleToolbarControls();
		}

		private void StyleToolbarControls()
		{
			// Style category combo
			cbCategory.FlatStyle = FlatStyle.Flat;
			cbCategory.BackColor = Color.White;
			cbCategory.Font = new Font("Segoe UI", 10F);
			
			// Style buttons with hover effects
			StyleToolbarButton(btnRefresh, ModernUIHelper.Colors.Warning);
			StyleToolbarButton(btnExportCsv, ModernUIHelper.Colors.Secondary);
		}

		private void StyleToolbarButton(Button btn, Color color)
		{
			btn.FlatStyle = FlatStyle.Flat;
			btn.FlatAppearance.BorderSize = 0;
			btn.BackColor = color;
			btn.ForeColor = Color.White;
			btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
			btn.Cursor = Cursors.Hand;
			btn.MouseEnter += (s, e) => btn.BackColor = ModernUIHelper.LightenColor(color, 10);
			btn.MouseLeave += (s, e) => btn.BackColor = color;
		}

		private void RefreshData()
		{
			try
			{
				_repository = new SqliteRepository(_dbContext);
				_allItems = _repository.GetAllProperties().ToList();
				InitializeToolbarData();
				ApplyFilter();
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Error loading properties: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void ApplyFilter()
		{
			string term = txtSearch.Text?.Trim() ?? string.Empty;
			string selectedCategory = cbCategory?.SelectedItem as string ?? "All";
			var baseList = string.IsNullOrWhiteSpace(term)
				? _allItems.ToList()
				: _allItems.Where(p => (p.PropertyId + " " + p.Name + " " + p.Category)
					.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
			if (!string.Equals(selectedCategory, "All", StringComparison.OrdinalIgnoreCase))
			{
				baseList = baseList.Where(p => string.Equals(p.Category, selectedCategory, StringComparison.OrdinalIgnoreCase)).ToList();
			}
			_filtered = baseList;
			_currentPage = 1;
			ApplyPagination();
		}

		private void ApplyPagination()
		{
			int total = _filtered.Count;
			int pages = TotalPages();
			_currentPage = Math.Max(1, Math.Min(_currentPage, pages == 0 ? 1 : pages));
			var pageItems = _filtered.Skip((_currentPage - 1) * _pageSize).Take(_pageSize).ToList();
			_bindingSource.DataSource = pageItems;
			_lblPageInfo.Text = $"Page {_currentPage} / {Math.Max(1, pages)}  •  Items: {total}";
			UpdateDetailsFromSelection();
		}

		private int TotalPages() => (int)Math.Ceiling(_filtered.Count / (double)_pageSize);

		private void DataGridViewProperties_SelectionChanged(object? sender, EventArgs e)
		{
			UpdateDetailsFromSelection();
		}

		private void UpdateDetailsFromSelection()
		{
			if (dataGridViewProperties.CurrentRow?.DataBoundItem is PropertyItem item)
			{
				_lblId.Text = $"Property ID:\n{item.PropertyId}";
				_lblName.Text = $"Name:\n{item.Name}";
				_lblCategory.Text = $"Category:\n{item.Category}";
				_lblQuantity.Text = $"Quantity:\n{item.Quantity:N0} units";
				_lblExpiry.Text = item.ExpiryDate.HasValue ? $"Expiry Date:\n{item.ExpiryDate.Value:dd MMM yyyy}" : "Expiry Date:\n-";
			}
			else
			{
				_lblId.Text = "Property ID:\n(Select a property to view details)";
				_lblName.Text = "Name:\n-";
				_lblCategory.Text = "Category:\n-";
				_lblQuantity.Text = "Quantity:\n-";
				_lblExpiry.Text = "Expiry Date:\n-";
			}
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			var dlg = new AddEditPropertyForm();
			if (dlg.ShowDialog() == DialogResult.OK)
			{
				try
				{
					if (_repository == null) _repository = new SqliteRepository(_dbContext);
					_repository.AddProperty(dlg.Result);
					RefreshData();
					MessageBox.Show("Property added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Error adding property: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			if (dataGridViewProperties.SelectedRows.Count == 0 || dataGridViewProperties.CurrentRow?.DataBoundItem is not PropertyItem selected)
			{
				MessageBox.Show("Please select a property from the list to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			var dlg = new AddEditPropertyForm(selected);
			if (dlg.ShowDialog() == DialogResult.OK)
			{
				try
				{
					if (_repository == null) _repository = new SqliteRepository(_dbContext);
					_repository.UpdateProperty(dlg.Result);
					RefreshData();
					MessageBox.Show("Property updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Error updating property: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			if (dataGridViewProperties.SelectedRows.Count == 0 || dataGridViewProperties.CurrentRow?.DataBoundItem is not PropertyItem selected)
			{
				MessageBox.Show("Please select a property from the list to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
				return;
			}
			var result = MessageBox.Show($"Are you sure you want to delete property '{selected.Name}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (result == DialogResult.Yes)
			{
				try
				{
					if (_repository == null) _repository = new SqliteRepository(_dbContext);
					_repository.DeleteProperty(selected.PropertyId);
					RefreshData();
					MessageBox.Show("Property deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Error deleting property: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		private void txtSearch_TextChanged(object sender, EventArgs e)
		{
			ApplyFilter();
		}

		// Event handlers for Designer
		private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
		{
			ApplyFilter();
		}

		private void btnRefresh_Click(object sender, EventArgs e)
		{
			RefreshData();
		}

		private void btnExportCsv_Click(object sender, EventArgs e)
		{
			using var sfd = new SaveFileDialog 
			{ 
				Filter = "CSV Files (*.csv)|*.csv", 
				FileName = "Properties.csv" 
			};
			if (sfd.ShowDialog() == DialogResult.OK)
			{
				ReportExporter.ExportToCsv(_filtered, sfd.FileName);
				MessageBox.Show("Exported to CSV successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}
		}
	}
}

