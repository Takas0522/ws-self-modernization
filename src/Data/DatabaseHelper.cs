using System;
using System.Configuration;
using System.Data.SQLite;

namespace TodoApp.Data
{
    public static class DatabaseHelper
    {
        public static void InitializeDatabase()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["TodoDb"].ConnectionString;

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string createTableSql = @"CREATE TABLE IF NOT EXISTS TodoItems (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Description TEXT,
                    CreatedAt TEXT NOT NULL,
                    DueDate TEXT,
                    Priority INTEGER NOT NULL DEFAULT 1,
                    IsCompleted INTEGER NOT NULL DEFAULT 0
                )";

                using (var command = new SQLiteCommand(createTableSql, connection))
                {
                    command.ExecuteNonQuery();
                }

                SeedData(connection);
            }
        }

        private static void SeedData(SQLiteConnection connection)
        {
            const string countSql = "SELECT COUNT(*) FROM TodoItems";
            using (var command = new SQLiteCommand(countSql, connection))
            {
                long count = (long)command.ExecuteScalar();
                if (count > 0)
                    return;
            }

            const string DateFormat = "yyyy-MM-dd HH:mm:ss";
            string now = DateTime.Now.ToString(DateFormat);

            var seeds = new[]
            {
                new { Title = "買い物リストを作成する", Description = "今週の食材を整理してリストにまとめる", DueDays = 2, Priority = 1, IsCompleted = 0 },
                new { Title = "プレゼン資料の準備", Description = "来週の会議に向けてスライドを作成する", DueDays = 5, Priority = 2, IsCompleted = 0 },
                new { Title = "メールの返信", Description = "取引先からの問い合わせに回答する", DueDays = 1, Priority = 2, IsCompleted = 0 },
                new { Title = "ドキュメントの更新", Description = "プロジェクトの仕様書を最新版に更新する", DueDays = 7, Priority = 1, IsCompleted = 0 },
                new { Title = "環境構築手順の確認", Description = "開発環境のセットアップ手順を検証済み", DueDays = -1, Priority = 0, IsCompleted = 1 },
            };

            const string insertSql = @"INSERT INTO TodoItems (Title, Description, CreatedAt, DueDate, Priority, IsCompleted)
                VALUES (@Title, @Description, @CreatedAt, @DueDate, @Priority, @IsCompleted)";

            foreach (var seed in seeds)
            {
                using (var command = new SQLiteCommand(insertSql, connection))
                {
                    command.Parameters.AddWithValue("@Title", seed.Title);
                    command.Parameters.AddWithValue("@Description", seed.Description);
                    command.Parameters.AddWithValue("@CreatedAt", now);
                    command.Parameters.AddWithValue("@DueDate", DateTime.Now.AddDays(seed.DueDays).ToString(DateFormat));
                    command.Parameters.AddWithValue("@Priority", seed.Priority);
                    command.Parameters.AddWithValue("@IsCompleted", seed.IsCompleted);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
