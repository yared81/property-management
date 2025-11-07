using System;

namespace PropertyManagement.Models
{
	public class MaintenanceRecord
	{
		public int Id { get; set; }
		public string PropertyId { get; set; } = string.Empty;
		public string MaintenanceType { get; set; } = string.Empty;
		public DateTime Date { get; set; }
		public string? Technician { get; set; }
		public string? Cost { get; set; }
		public string? Status { get; set; }
		public string Description { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; }
	}
}

