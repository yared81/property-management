using System;

namespace PropertyManagement.Models
{
	public class PropertyItem
	{
		public string PropertyId { get; set; } = string.Empty;
		public string Name { get; set; } = string.Empty;
		public string Category { get; set; } = string.Empty;
		public int Quantity { get; set; }
		public DateTime? ExpiryDate { get; set; }
	}
}
