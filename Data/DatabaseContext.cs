using System;
using System.IO;
using Microsoft.Data.Sqlite;
using PropertyManagement.Models;

namespace PropertyManagement.Data
{
	public class DatabaseContext : IDisposable
	{
		private readonly SqliteConnection _connection;
		private readonly string _connectionString;

		public DatabaseContext()
		{
			var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PropertyManagement.db");
			_connectionString = $"Data Source={dbPath};";
			_connection = new SqliteConnection(_connectionString);
			_connection.Open();
			InitializeDatabase();
		}

		private void InitializeDatabase()
		{
			CreateTables();
			SeedDefaultUsers();
			SeedDefaultProperties();
		}

		private string HashPassword(string password)
		{
			using var sha256 = System.Security.Cryptography.SHA256.Create();
			var bytes = System.Text.Encoding.UTF8.GetBytes(password);
			var hash = sha256.ComputeHash(bytes);
			return BitConverter.ToString(hash).Replace("-", "").ToLower();
		}

		private void CreateTables()
		{
			const string createUsersTable = @"
				CREATE TABLE IF NOT EXISTS Users (
					Id INTEGER PRIMARY KEY AUTOINCREMENT,
					Username TEXT NOT NULL UNIQUE,
					PasswordHash TEXT NOT NULL,
					FullName TEXT NOT NULL,
					Email TEXT,
					CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
					LastLogin DATETIME
				);";

			const string createPropertiesTable = @"
				CREATE TABLE IF NOT EXISTS Properties (
					PropertyId TEXT PRIMARY KEY,
					Name TEXT NOT NULL,
					Category TEXT NOT NULL,
					Quantity INTEGER NOT NULL DEFAULT 0,
					ExpiryDate DATETIME,
					CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
					UpdatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
				);";
			
			// Alter existing table if it has NOT NULL constraint
			using var alterCmd = _connection.CreateCommand();
			try
			{
				alterCmd.CommandText = "PRAGMA table_info(Properties)";
				using var infoReader = alterCmd.ExecuteReader();
				bool hasExpiryDate = false;
				while (infoReader.Read())
				{
					if (infoReader.GetString(1) == "ExpiryDate")
					{
						hasExpiryDate = true;
						break;
					}
				}
				infoReader.Close();
				
				if (hasExpiryDate)
				{
					// SQLite doesn't support ALTER COLUMN, so we'll recreate if needed
					// For now, we'll just ensure new tables allow NULL
				}
			}
			catch { }

			const string createMaintenanceRecordsTable = @"
				CREATE TABLE IF NOT EXISTS MaintenanceRecords (
					Id INTEGER PRIMARY KEY AUTOINCREMENT,
					PropertyId TEXT NOT NULL,
					MaintenanceType TEXT NOT NULL,
					Date DATETIME NOT NULL,
					Technician TEXT,
					Cost TEXT,
					Status TEXT,
					Description TEXT,
					CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
					FOREIGN KEY (PropertyId) REFERENCES Properties(PropertyId)
				);";

			const string createDistributionRecordsTable = @"
				CREATE TABLE IF NOT EXISTS DistributionRecords (
					Id INTEGER PRIMARY KEY AUTOINCREMENT,
					PropertyId TEXT NOT NULL,
					Quantity INTEGER NOT NULL,
					DistributedTo TEXT NOT NULL,
					Date DATETIME NOT NULL,
					Department TEXT,
					ReferenceNumber TEXT,
					CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
					FOREIGN KEY (PropertyId) REFERENCES Properties(PropertyId)
				);";

			using var cmd = _connection.CreateCommand();
			cmd.CommandText = createUsersTable;
			cmd.ExecuteNonQuery();
			cmd.CommandText = createPropertiesTable;
			cmd.ExecuteNonQuery();
			cmd.CommandText = createMaintenanceRecordsTable;
			cmd.ExecuteNonQuery();
			cmd.CommandText = createDistributionRecordsTable;
			cmd.ExecuteNonQuery();
		}

		private void SeedDefaultUsers()
		{
			using var countCmd = _connection.CreateCommand();
			countCmd.CommandText = "SELECT COUNT(*) FROM Users";
			var userCount = Convert.ToInt64(countCmd.ExecuteScalar() ?? 0);
			if (userCount > 0) return;

			InsertUser("admin", "admin123", "Administrator", "admin@property.gov.et");
			InsertUser("senait", "senait2025", "Senait Desta", "senait.desta@addis.gov.et");
			InsertUser("tesfaye", "tesfayeKebele12", "Tesfaye Alemu", "tesfaye.alemu@buna.et");
		}

		private void InsertUser(string username, string password, string fullName, string email)
		{
			using var insertCmd = _connection.CreateCommand();
			insertCmd.CommandText = @"
				INSERT INTO Users (Username, PasswordHash, FullName, Email, CreatedAt)
				VALUES (@username, @hash, @fullName, @email, CURRENT_TIMESTAMP);";
			insertCmd.Parameters.AddWithValue("@username", username);
			insertCmd.Parameters.AddWithValue("@hash", HashPassword(password));
			insertCmd.Parameters.AddWithValue("@fullName", fullName);
			insertCmd.Parameters.AddWithValue("@email", email);
			insertCmd.ExecuteNonQuery();
		}

		private void SeedDefaultProperties()
		{
			using var countCmd = _connection.CreateCommand();
			countCmd.CommandText = "SELECT COUNT(*) FROM Properties";
			var propertyCount = Convert.ToInt64(countCmd.ExecuteScalar() ?? 0);
			if (propertyCount > 0) return;

			var sampleProperties = new[]
			{
				new PropertyItem { PropertyId = "AA-CHAIR-001", Name = "Executive Chair", Category = "Furniture", Quantity = 24, ExpiryDate = new DateTime(2027, 6, 30) },
				new PropertyItem { PropertyId = "AA-LAPTOP-003", Name = "Dell Latitude Laptop", Category = "Electronics", Quantity = 12, ExpiryDate = new DateTime(2026, 12, 31) },
				new PropertyItem { PropertyId = "AA-PRJ-002", Name = "Epson Projector", Category = "Electronics", Quantity = 4, ExpiryDate = new DateTime(2028, 1, 15) },
				new PropertyItem { PropertyId = "AA-CAB-005", Name = "Steel Filing Cabinet", Category = "Furniture", Quantity = 18, ExpiryDate = new DateTime(2030, 5, 1) },
				new PropertyItem { PropertyId = "AA-WATER-010", Name = "AquaSafe Water Dispenser", Category = "Utilities", Quantity = 9, ExpiryDate = new DateTime(2025, 11, 30) }
			};

			foreach (var item in sampleProperties)
			{
				using var insertCmd = _connection.CreateCommand();
				insertCmd.CommandText = @"
					INSERT INTO Properties (PropertyId, Name, Category, Quantity, ExpiryDate, CreatedAt, UpdatedAt)
					VALUES (@id, @name, @category, @quantity, @expiry, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP);";
				insertCmd.Parameters.AddWithValue("@id", item.PropertyId);
				insertCmd.Parameters.AddWithValue("@name", item.Name);
				insertCmd.Parameters.AddWithValue("@category", item.Category);
				insertCmd.Parameters.AddWithValue("@quantity", item.Quantity);
				insertCmd.Parameters.AddWithValue("@expiry", item.ExpiryDate);
				insertCmd.ExecuteNonQuery();
			}
		}

		public SqliteConnection Connection => _connection;

		public void Dispose()
		{
			_connection?.Dispose();
		}
	}
}

