using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
using PropertyManagement.Data;
using PropertyManagement.Models;

namespace PropertyManagement.Services
{
	public class AuthService
	{
		private readonly DatabaseContext _db;

		public AuthService(DatabaseContext db)
		{
			_db = db;
		}

		public User? Authenticate(string username, string password)
		{
			var passwordHash = HashPassword(password);
			
			var query = "SELECT Id, Username, PasswordHash, FullName, Email, CreatedAt, LastLogin FROM Users WHERE Username = @username";
			
			using var cmd = _db.Connection.CreateCommand();
			cmd.CommandText = query;
			cmd.Parameters.AddWithValue("@username", username);

			User? user = null;
			using (var reader = cmd.ExecuteReader())
			{
				if (reader.Read())
				{
					var idOrd = reader.GetOrdinal("Id");
					var userOrd = reader.GetOrdinal("Username");
					var hashOrd = reader.GetOrdinal("PasswordHash");
					var nameOrd = reader.GetOrdinal("FullName");
					var emailOrd = reader.GetOrdinal("Email");
					var createdOrd = reader.GetOrdinal("CreatedAt");
					var loginOrd = reader.GetOrdinal("LastLogin");
					var storedHash = reader.GetString(hashOrd);
					if (storedHash == passwordHash)
					{
						user = new User
						{
							Id = reader.GetInt32(idOrd),
							Username = reader.GetString(userOrd),
							PasswordHash = storedHash,
							FullName = reader.GetString(nameOrd),
							Email = reader.IsDBNull(emailOrd) ? string.Empty : reader.GetString(emailOrd),
							CreatedAt = reader.GetDateTime(createdOrd),
							LastLogin = reader.IsDBNull(loginOrd) ? null : reader.GetDateTime(loginOrd)
						};
					}
				}
			}

			if (user != null)
			{
				UpdateLastLogin(username);
			}

			return user;
		}

		private void UpdateLastLogin(string username)
		{
			using var cmd = _db.Connection.CreateCommand();
			cmd.CommandText = "UPDATE Users SET LastLogin = CURRENT_TIMESTAMP WHERE Username = @username";
			cmd.Parameters.AddWithValue("@username", username);
			cmd.ExecuteNonQuery();
		}

		public static string HashPassword(string password)
		{
			using var sha256 = SHA256.Create();
			var bytes = Encoding.UTF8.GetBytes(password);
			var hash = sha256.ComputeHash(bytes);
			var builder = new StringBuilder();
			foreach (var b in hash)
			{
				builder.Append(b.ToString("x2"));
			}
			return builder.ToString();
		}

		public bool CreateUser(string username, string password, string fullName, string email = "")
		{
			try
			{
				var passwordHash = HashPassword(password);
				using var cmd = _db.Connection.CreateCommand();
				cmd.CommandText = @"
					INSERT INTO Users (Username, PasswordHash, FullName, Email, CreatedAt)
					VALUES (@username, @hash, @fullName, @email, CURRENT_TIMESTAMP)";
				cmd.Parameters.AddWithValue("@username", username);
				cmd.Parameters.AddWithValue("@hash", passwordHash);
				cmd.Parameters.AddWithValue("@fullName", fullName);
				cmd.Parameters.AddWithValue("@email", email);
				cmd.ExecuteNonQuery();
				return true;
			}
			catch
			{
				return false;
			}
		}

		public bool UpdatePassword(string username, string newPassword)
		{
			try
			{
				var passwordHash = HashPassword(newPassword);
				using var cmd = _db.Connection.CreateCommand();
				cmd.CommandText = "UPDATE Users SET PasswordHash = @hash WHERE Username = @username";
				cmd.Parameters.AddWithValue("@hash", passwordHash);
				cmd.Parameters.AddWithValue("@username", username);
				cmd.ExecuteNonQuery();
				return true;
			}
			catch
			{
				return false;
			}
		}
	}
}

