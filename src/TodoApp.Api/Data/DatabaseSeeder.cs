using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Models;

namespace TodoApp.Api.Data
{
    /// <summary>
    /// シードデータ投入クラス（BR-12: 5件投入, BR-13: テーブル空時のみ）
    /// </summary>
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(TodoDbContext context)
        {
            if (await context.TodoItems.AnyAsync())
                return;

            var now = DateTime.Now;

            var seeds = new List<TodoItem>
            {
                new TodoItem
                {
                    Title = "買い物リストを作成する",
                    Description = "今週の食材を整理してリストにまとめる",
                    CreatedAt = now,
                    DueDate = now.AddDays(2),
                    Priority = Priority.Medium,
                    IsCompleted = false
                },
                new TodoItem
                {
                    Title = "プレゼン資料の準備",
                    Description = "来週の会議に向けてスライドを作成する",
                    CreatedAt = now,
                    DueDate = now.AddDays(5),
                    Priority = Priority.High,
                    IsCompleted = false
                },
                new TodoItem
                {
                    Title = "メールの返信",
                    Description = "取引先からの問い合わせに回答する",
                    CreatedAt = now,
                    DueDate = now.AddDays(1),
                    Priority = Priority.High,
                    IsCompleted = false
                },
                new TodoItem
                {
                    Title = "ドキュメントの更新",
                    Description = "プロジェクトの仕様書を最新版に更新する",
                    CreatedAt = now,
                    DueDate = now.AddDays(7),
                    Priority = Priority.Medium,
                    IsCompleted = false
                },
                new TodoItem
                {
                    Title = "環境構築手順の確認",
                    Description = "開発環境のセットアップ手順を検証済み",
                    CreatedAt = now,
                    DueDate = now.AddDays(-1),
                    Priority = Priority.Low,
                    IsCompleted = true
                }
            };

            await context.TodoItems.AddRangeAsync(seeds);
            await context.SaveChangesAsync();
        }
    }
}