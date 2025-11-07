using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using PropertyManagement.Data;
using PropertyManagement.Models;

namespace PropertyManagement.Services
{
	public class SqliteRepository : IDisposable
	{
		private readonly DatabaseContext _db;

		public SqliteRepository(DatabaseContext db)
		{
			_db = db;
		}

		public IReadOnlyList<PropertyItem> GetAllProperties()
		{
			var properties = new List<PropertyItem>();
			using var cmd = _db.Connection.CreateCommand();
			cmd.CommandText = "SELECT PropertyId, Name, Category, Quantity, ExpiryDate FROM Properties ORDER BY PropertyId";

			using var reader = cmd.ExecuteReader();
			var propIdOrd = reader.GetOrdinal("PropertyId");
			var nameOrd = reader.GetOrdinal("Name");
			var catOrd = reader.GetOrdinal("Category");
			var qtyOrd = reader.GetOrdinal("Quantity");
			var expOrd = reader.GetOrdinal("ExpiryDate");
			while (reader.Read())
			{
				properties.Add(new PropertyItem
				{
					PropertyId = reader.GetString(propIdOrd),
					Name = reader.GetString(nameOrd),
					Category = reader.GetString(catOrd),
					Quantity = reader.GetInt32(qtyOrd),
					ExpiryDate = reader.IsDBNull(expOrd) ? null : reader.GetDateTime(expOrd)
				});
			}

			return properties;
		}

		public void AddProperty(PropertyItem item)
		{
			using var cmd = _db.Connection.CreateCommand();
			cmd.CommandText = @"
				INSERT INTO Properties (PropertyId, Name, Category, Quantity, ExpiryDate, CreatedAt, UpdatedAt)
				VALUES (@id, @name, @category, @quantity, @expiry, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)";
			cmd.Parameters.AddWithValue("@id", item.PropertyId);
			cmd.Parameters.AddWithValue("@name", item.Name);
			cmd.Parameters.AddWithValue("@category", item.Category);
			cmd.Parameters.AddWithValue("@quantity", item.Quantity);
			cmd.Parameters.AddWithValue("@expiry", (object?)item.ExpiryDate ?? DBNull.Value);
			cmd.ExecuteNonQuery();
		}

		public void UpdateProperty(PropertyItem item)
		{
			using var cmd = _db.Connection.CreateCommand();
			cmd.CommandText = @"
				UPDATE Properties 
				SET Name = @name, Category = @category, Quantity = @quantity, ExpiryDate = @expiry, UpdatedAt = CURRENT_TIMESTAMP
				WHERE PropertyId = @id";
			cmd.Parameters.AddWithValue("@id", item.PropertyId);
			cmd.Parameters.AddWithValue("@name", item.Name);
			cmd.Parameters.AddWithValue("@category", item.Category);
			cmd.Parameters.AddWithValue("@quantity", item.Quantity);
			cmd.Parameters.AddWithValue("@expiry", (object?)item.ExpiryDate ?? DBNull.Value);
			cmd.ExecuteNonQuery();
		}

		public void DeleteProperty(string propertyId)
		{
			using var cmd = _db.Connection.CreateCommand();
			cmd.CommandText = "DELETE FROM Properties WHERE PropertyId = @id";
			cmd.Parameters.AddWithValue("@id", propertyId);
			cmd.ExecuteNonQuery();
		}

		public PropertyItem? GetPropertyById(string propertyId)
		{
			using var cmd = _db.Connection.CreateCommand();
			cmd.CommandText = "SELECT PropertyId, Name, Category, Quantity, ExpiryDate FROM Properties WHERE PropertyId = @id";
			cmd.Parameters.AddWithValue("@id", propertyId);

			using var reader = cmd.ExecuteReader();
			if (reader.Read())
			{
				var propIdOrd = reader.GetOrdinal("PropertyId");
				var nameOrd = reader.GetOrdinal("Name");
				var catOrd = reader.GetOrdinal("Category");
				var qtyOrd = reader.GetOrdinal("Quantity");
				var expOrd = reader.GetOrdinal("ExpiryDate");
				return new PropertyItem
				{
					PropertyId = reader.GetString(propIdOrd),
					Name = reader.GetString(nameOrd),
					Category = reader.GetString(catOrd),
					Quantity = reader.GetInt32(qtyOrd),
					ExpiryDate = reader.IsDBNull(expOrd) ? null : reader.GetDateTime(expOrd)
				};
			}

			return null;
		}

		// Maintenance Records
		public void AddMaintenanceRecord(MaintenanceRecord record)
		{
			using var cmd = _db.Connection.CreateCommand();
			cmd.CommandText = @"
				INSERT INTO MaintenanceRecords (PropertyId, MaintenanceType, Date, Technician, Cost, Status, Description, CreatedAt)
				VALUES (@propertyId, @type, @date, @technician, @cost, @status, @description, CURRENT_TIMESTAMP)";
			cmd.Parameters.AddWithValue("@propertyId", record.PropertyId);
			cmd.Parameters.AddWithValue("@type", record.MaintenanceType);
			cmd.Parameters.AddWithValue("@date", record.Date);
			cmd.Parameters.AddWithValue("@technician", (object?)record.Technician ?? DBNull.Value);
			cmd.Parameters.AddWithValue("@cost", (object?)record.Cost ?? DBNull.Value);
			cmd.Parameters.AddWithValue("@status", (object?)record.Status ?? DBNull.Value);
			cmd.Parameters.AddWithValue("@description", record.Description);
			cmd.ExecuteNonQuery();
		}

		public IReadOnlyList<MaintenanceRecord> GetAllMaintenanceRecords()
		{
			var records = new List<MaintenanceRecord>();
			using var cmd = _db.Connection.CreateCommand();
			cmd.CommandText = "SELECT Id, PropertyId, MaintenanceType, Date, Technician, Cost, Status, Description, CreatedAt FROM MaintenanceRecords ORDER BY Date DESC";

			using var reader = cmd.ExecuteReader();
			var idOrd = reader.GetOrdinal("Id");
			var propIdOrd = reader.GetOrdinal("PropertyId");
			var typeOrd = reader.GetOrdinal("MaintenanceType");
			var dateOrd = reader.GetOrdinal("Date");
			var techOrd = reader.GetOrdinal("Technician");
			var costOrd = reader.GetOrdinal("Cost");
			var statusOrd = reader.GetOrdinal("Status");
			var descOrd = reader.GetOrdinal("Description");
			var createdOrd = reader.GetOrdinal("CreatedAt");

			while (reader.Read())
			{
				records.Add(new MaintenanceRecord
				{
					Id = reader.GetInt32(idOrd),
					PropertyId = reader.GetString(propIdOrd),
					MaintenanceType = reader.GetString(typeOrd),
					Date = reader.GetDateTime(dateOrd),
					Technician = reader.IsDBNull(techOrd) ? null : reader.GetString(techOrd),
					Cost = reader.IsDBNull(costOrd) ? null : reader.GetString(costOrd),
					Status = reader.IsDBNull(statusOrd) ? null : reader.GetString(statusOrd),
					Description = reader.IsDBNull(descOrd) ? string.Empty : reader.GetString(descOrd),
					CreatedAt = reader.GetDateTime(createdOrd)
				});
			}

			return records;
		}

		// Distribution Records
		public void AddDistributionRecord(DistributionRecord record)
		{
			using var cmd = _db.Connection.CreateCommand();
			cmd.CommandText = @"
				INSERT INTO DistributionRecords (PropertyId, Quantity, DistributedTo, Date, Department, ReferenceNumber, CreatedAt)
				VALUES (@propertyId, @quantity, @distributedTo, @date, @department, @reference, CURRENT_TIMESTAMP)";
			cmd.Parameters.AddWithValue("@propertyId", record.PropertyId);
			cmd.Parameters.AddWithValue("@quantity", record.Quantity);
			cmd.Parameters.AddWithValue("@distributedTo", record.DistributedTo);
			cmd.Parameters.AddWithValue("@date", record.Date);
			cmd.Parameters.AddWithValue("@department", (object?)record.Department ?? DBNull.Value);
			cmd.Parameters.AddWithValue("@reference", (object?)record.ReferenceNumber ?? DBNull.Value);
			cmd.ExecuteNonQuery();
		}

		public IReadOnlyList<DistributionRecord> GetAllDistributionRecords()
		{
			var records = new List<DistributionRecord>();
			using var cmd = _db.Connection.CreateCommand();
			cmd.CommandText = "SELECT Id, PropertyId, Quantity, DistributedTo, Date, Department, ReferenceNumber, CreatedAt FROM DistributionRecords ORDER BY Date DESC";

			using var reader = cmd.ExecuteReader();
			var idOrd = reader.GetOrdinal("Id");
			var propIdOrd = reader.GetOrdinal("PropertyId");
			var qtyOrd = reader.GetOrdinal("Quantity");
			var distToOrd = reader.GetOrdinal("DistributedTo");
			var dateOrd = reader.GetOrdinal("Date");
			var deptOrd = reader.GetOrdinal("Department");
			var refOrd = reader.GetOrdinal("ReferenceNumber");
			var createdOrd = reader.GetOrdinal("CreatedAt");

			while (reader.Read())
			{
				records.Add(new DistributionRecord
				{
					Id = reader.GetInt32(idOrd),
					PropertyId = reader.GetString(propIdOrd),
					Quantity = reader.GetInt32(qtyOrd),
					DistributedTo = reader.GetString(distToOrd),
					Date = reader.GetDateTime(dateOrd),
					Department = reader.IsDBNull(deptOrd) ? null : reader.GetString(deptOrd),
					ReferenceNumber = reader.IsDBNull(refOrd) ? null : reader.GetString(refOrd),
					CreatedAt = reader.GetDateTime(createdOrd)
				});
			}

			return records;
		}

		public void Dispose()
		{
			_db?.Dispose();
		}
	}
}

