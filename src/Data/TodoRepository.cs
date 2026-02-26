using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SQLite;
using TodoApp.Models;

namespace TodoApp.Data
{
    public class TodoRepository
    {
        private readonly string _connectionString;
        private const string DateFormat = "yyyy-MM-dd HH:mm:ss";
        private static readonly string[] DateFormats = new[] { DateFormat, "o", "yyyy-MM-dd'T'HH:mm:ss.fffffffzzz", "yyyy-MM-dd'T'HH:mm:ss.fffffff" };

        public TodoRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["TodoDb"].ConnectionString;
        }

        public List<TodoItem> GetAll(string sortField = null, string sortDirection = "ASC", string filter = null)
        {
            var items = new List<TodoItem>();

            string sql = "SELECT Id, Title, Description, CreatedAt, DueDate, Priority, IsCompleted FROM TodoItems";

            // Apply filter
            if (!string.IsNullOrEmpty(filter))
            {
                switch (filter.ToLower())
                {
                    case "completed":
                        sql += " WHERE IsCompleted = 1";
                        break;
                    case "incomplete":
                        sql += " WHERE IsCompleted = 0";
                        break;
                    case "low":
                        sql += " WHERE Priority = 0";
                        break;
                    case "medium":
                        sql += " WHERE Priority = 1";
                        break;
                    case "high":
                        sql += " WHERE Priority = 2";
                        break;
                }
            }

            // Apply sort
            if (!string.IsNullOrEmpty(sortField))
            {
                string direction = sortDirection?.ToUpper() == "DESC" ? "DESC" : "ASC";
                switch (sortField.ToLower())
                {
                    case "priority":
                        sql += " ORDER BY Priority " + direction;
                        break;
                    case "duedate":
                        sql += " ORDER BY DueDate " + direction;
                        break;
                    default:
                        sql += " ORDER BY CreatedAt DESC";
                        break;
                }
            }
            else
            {
                sql += " ORDER BY CreatedAt DESC";
            }

            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                using (var command = new SQLiteCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(MapToTodoItem(reader));
                    }
                }
            }

            return items;
        }

        public TodoItem GetById(int id)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string sql = "SELECT Id, Title, Description, CreatedAt, DueDate, Priority, IsCompleted FROM TodoItems WHERE Id = @Id";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapToTodoItem(reader);
                        }
                    }
                }
            }

            return null;
        }

        public void Add(TodoItem item)
        {
            item.CreatedAt = DateTime.Now;

            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string sql = @"INSERT INTO TodoItems (Title, Description, CreatedAt, DueDate, Priority, IsCompleted)
                               VALUES (@Title, @Description, @CreatedAt, @DueDate, @Priority, @IsCompleted)";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Title", item.Title);
                    command.Parameters.AddWithValue("@Description", (object)item.Description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@CreatedAt", item.CreatedAt.ToString(DateFormat));
                    command.Parameters.AddWithValue("@DueDate", item.DueDate.HasValue ? (object)item.DueDate.Value.ToString(DateFormat) : DBNull.Value);
                    command.Parameters.AddWithValue("@Priority", (int)item.Priority);
                    command.Parameters.AddWithValue("@IsCompleted", item.IsCompleted ? 1 : 0);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Update(TodoItem item)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string sql = @"UPDATE TodoItems 
                               SET Title = @Title, Description = @Description, DueDate = @DueDate, Priority = @Priority 
                               WHERE Id = @Id";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", item.Id);
                    command.Parameters.AddWithValue("@Title", item.Title);
                    command.Parameters.AddWithValue("@Description", (object)item.Description ?? DBNull.Value);
                    command.Parameters.AddWithValue("@DueDate", item.DueDate.HasValue ? (object)item.DueDate.Value.ToString(DateFormat) : DBNull.Value);
                    command.Parameters.AddWithValue("@Priority", (int)item.Priority);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string sql = "DELETE FROM TodoItems WHERE Id = @Id";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void ToggleComplete(int id)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string sql = "UPDATE TodoItems SET IsCompleted = CASE WHEN IsCompleted = 1 THEN 0 ELSE 1 END WHERE Id = @Id";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        private TodoItem MapToTodoItem(SQLiteDataReader reader)
        {
            var item = new TodoItem
            {
                Id = Convert.ToInt32(reader["Id"]),
                Title = reader["Title"].ToString(),
                Description = reader["Description"] == DBNull.Value ? null : reader["Description"].ToString(),
                CreatedAt = DateTime.ParseExact(reader["CreatedAt"].ToString(), DateFormats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None),
                Priority = (Priority)Convert.ToInt32(reader["Priority"]),
                IsCompleted = Convert.ToInt32(reader["IsCompleted"]) == 1
            };

            if (reader["DueDate"] != DBNull.Value && !string.IsNullOrEmpty(reader["DueDate"].ToString()))
            {
                item.DueDate = DateTime.ParseExact(reader["DueDate"].ToString(), DateFormats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
            }

            return item;
        }
    }
}
