using System;

namespace PropertyManagement.Models
{
	public class DistributionRecord
	{
		public int Id { get; set; }
		public string PropertyId { get; set; } = string.Empty;
		public int Quantity { get; set; }
		public string DistributedTo { get; set; } = string.Empty;
		public DateTime Date { get; set; }
		public string? Department { get; set; }
		public string? ReferenceNumber { get; set; }
		public DateTime CreatedAt { get; set; }
	}
}

