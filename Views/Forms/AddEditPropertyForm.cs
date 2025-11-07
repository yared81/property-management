using System;
using System.Drawing;
using System.Windows.Forms;
using PropertyManagement.Models;

namespace PropertyManagement.Views.Forms
{
	public partial class AddEditPropertyForm : Form
	{
		public PropertyItem Result { get; private set; } = new PropertyItem();
		private readonly bool _isEdit;

		public AddEditPropertyForm(PropertyItem? item = null)
		{
			InitializeComponent();
			_isEdit = item != null;
			this.Text = _isEdit ? "Edit Property" : "Add Property";

			if (item != null)
			{
				txtId.Text = item.PropertyId;
				txtName.Text = item.Name;
				txtCategory.Text = item.Category;
				nudQuantity.Value = item.Quantity;
				if (item.ExpiryDate.HasValue)
				{
					chkNoExpiry.Checked = false;
					dtpExpiry.Value = item.ExpiryDate.Value;
					dtpExpiry.Enabled = true;
				}
				else
				{
					chkNoExpiry.Checked = true;
					dtpExpiry.Enabled = false;
				}
				txtId.Enabled = false; // ID immutable during edit
			}
			else
			{
				chkNoExpiry.Checked = false;
			}
		}

		private void btnOk_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtName.Text))
			{
				MessageBox.Show("Property ID and Name are required.");
				return;
			}

			Result = new PropertyItem
			{
				PropertyId = txtId.Text.Trim(),
				Name = txtName.Text.Trim(),
				Category = txtCategory.Text.Trim(),
				Quantity = (int)nudQuantity.Value,
				ExpiryDate = chkNoExpiry.Checked ? null : dtpExpiry.Value.Date
			};
			DialogResult = DialogResult.OK;
			Close();
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
			Close();
		}

		private void chkNoExpiry_CheckedChanged(object sender, EventArgs e)
		{
			dtpExpiry.Enabled = !chkNoExpiry.Checked;
		}
	}
}
