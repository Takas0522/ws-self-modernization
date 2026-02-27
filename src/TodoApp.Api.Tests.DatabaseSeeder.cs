using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.Models;
using Xunit;

namespace TodoApp.Api.Tests;

/// <summary>
/// データベース初期化テスト（TS-068 〜 TS-077）
/// EF Core EnsureCreated + DatabaseSeeder の動作を検証
/// </summary>
public class DatabaseSeederTests
{
    /// <summary>
    /// テスト用の独立したコンテキストを作成（TestFixtureを使わない直接制御版）
    /// </summary>
    private static (SqliteConnection connection, TodoDbContext context) CreateRawContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<TodoDbContext>()
            .UseSqlite(connection)
            .Options;
        var context = new TodoDbContext(options);
        return (connection, context);
    }

    // ========================================
    // テーブル作成テスト TS-068 〜 TS-070
    // ========================================

    /// <summary>
    /// TS-068: EnsureCreated でテーブルが正常に作成されること
    /// </summary>
    [Fact]
    [Trait("Category", "Database")]
    [Trait("TestId", "TS-068")]
    public void TS068_EnsureCreated_TableExists()
    {
        var (connection, context) = CreateRawContext();
        using (connection)
        using (context)
        {
            context.Database.EnsureCreated();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='TodoItems'";
            var result = command.ExecuteScalar();

            Assert.Equal("TodoItems", result);
        }
    }

    /// <summary>
    /// TS-069: EnsureCreated を複数回実行してもエラーが発生しないこと（冪等性）
    /// </summary>
    [Fact]
    [Trait("Category", "Database")]
    [Trait("TestId", "TS-069")]
    public void TS069_EnsureCreated_MultipleCallsIdempotent()
    {
        var (connection, context) = CreateRawContext();
        using (connection)
        using (context)
        {
            // 3回呼び出しても例外なし
            context.Database.EnsureCreated();
            context.Database.EnsureCreated();
            context.Database.EnsureCreated();

            // テーブルが存在すること
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='TodoItems'";
            var result = command.ExecuteScalar();
            Assert.Equal("TodoItems", result);
        }
    }

    /// <summary>
    /// TS-070: TodoItems テーブルのカラム構造が仕様通りであること
    /// </summary>
    [Fact]
    [Trait("Category", "Database")]
    [Trait("TestId", "TS-070")]
    public void TS070_TableStructure_CorrectColumns()
    {
        var (connection, context) = CreateRawContext();
        using (connection)
        using (context)
        {
            context.Database.EnsureCreated();

            using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA table_info(TodoItems)";
            using var reader = command.ExecuteReader();

            var columns = new Dictionary<string, (string type, bool notNull, string? defaultValue)>();
            while (reader.Read())
            {
                var name = reader.GetString(1);
                var type = reader.GetString(2);
                var notNull = reader.GetInt32(3) == 1;
                var dfltValue = reader.IsDBNull(4) ? null : reader.GetString(4);
                columns[name] = (type, notNull, dfltValue);
            }

            // 7カラム存在すること
            Assert.Equal(7, columns.Count);

            // カラム名の存在確認
            Assert.Contains("Id", columns.Keys);
            Assert.Contains("Title", columns.Keys);
            Assert.Contains("Description", columns.Keys);
            Assert.Contains("CreatedAt", columns.Keys);
            Assert.Contains("DueDate", columns.Keys);
            Assert.Contains("Priority", columns.Keys);
            Assert.Contains("IsCompleted", columns.Keys);

            // 型の検証
            Assert.Equal("INTEGER", columns["Id"].type);
            Assert.Equal("TEXT", columns["Title"].type);
            Assert.Equal("TEXT", columns["Description"].type);
            Assert.Equal("TEXT", columns["CreatedAt"].type);
            Assert.Equal("TEXT", columns["DueDate"].type);
            Assert.Equal("INTEGER", columns["Priority"].type);
            Assert.Equal("INTEGER", columns["IsCompleted"].type);

            // NOT NULL制約の検証
            Assert.True(columns["Title"].notNull);
            Assert.False(columns["Description"].notNull);
            Assert.True(columns["CreatedAt"].notNull);
            Assert.False(columns["DueDate"].notNull);
            Assert.True(columns["Priority"].notNull);
            Assert.True(columns["IsCompleted"].notNull);
        }
    }

    // ========================================
    // シードデータ投入テスト TS-071 〜 TS-076
    // ========================================

    /// <summary>
    /// TS-071: 空のテーブルに5件のシードデータが投入されること
    /// </summary>
    [Fact]
    [Trait("Category", "Database")]
    [Trait("TestId", "TS-071")]
    public async Task TS071_Seed_InsertsExactly5Items()
    {
        using var fixture = new TestFixture();

        await DatabaseSeeder.SeedAsync(fixture.Context);

        var count = await fixture.Context.TodoItems.CountAsync();
        Assert.Equal(5, count);
    }

    /// <summary>
    /// TS-072: シードデータの内容が仕様通りであること
    /// </summary>
    [Fact]
    [Trait("Category", "Database")]
    [Trait("TestId", "TS-072")]
    public async Task TS072_Seed_CorrectContent()
    {
        using var fixture = new TestFixture();

        await DatabaseSeeder.SeedAsync(fixture.Context);

        var items = await fixture.Context.TodoItems.OrderBy(t => t.Id).ToListAsync();

        Assert.Equal(5, items.Count);

        // Item 1: 買い物リストを作成する
        Assert.Equal("買い物リストを作成する", items[0].Title);
        Assert.Equal("今週の食材を整理してリストにまとめる", items[0].Description);
        Assert.Equal(Priority.Medium, items[0].Priority);
        Assert.False(items[0].IsCompleted);

        // Item 2: プレゼン資料の準備
        Assert.Equal("プレゼン資料の準備", items[1].Title);
        Assert.Equal("来週の会議に向けてスライドを作成する", items[1].Description);
        Assert.Equal(Priority.High, items[1].Priority);
        Assert.False(items[1].IsCompleted);

        // Item 3: メールの返信
        Assert.Equal("メールの返信", items[2].Title);
        Assert.Equal("取引先からの問い合わせに回答する", items[2].Description);
        Assert.Equal(Priority.High, items[2].Priority);
        Assert.False(items[2].IsCompleted);

        // Item 4: ドキュメントの更新
        Assert.Equal("ドキュメントの更新", items[3].Title);
        Assert.Equal("プロジェクトの仕様書を最新版に更新する", items[3].Description);
        Assert.Equal(Priority.Medium, items[3].Priority);
        Assert.False(items[3].IsCompleted);

        // Item 5: 環境構築手順の確認
        Assert.Equal("環境構築手順の確認", items[4].Title);
        Assert.Equal("開発環境のセットアップ手順を検証済み", items[4].Description);
        Assert.Equal(Priority.Low, items[4].Priority);
        Assert.True(items[4].IsCompleted);
    }

    /// <summary>
    /// TS-073: テーブルが空の場合のみシードデータが投入されること（重複投入されないこと）
    /// </summary>
    [Fact]
    [Trait("Category", "Database")]
    [Trait("TestId", "TS-073")]
    public async Task TS073_Seed_EmptyTableOnly()
    {
        using var fixture = new TestFixture();

        // 1回目: 5件投入
        await DatabaseSeeder.SeedAsync(fixture.Context);
        var count1 = await fixture.Context.TodoItems.CountAsync();
        Assert.Equal(5, count1);

        // 2回目: 重複投入されないこと
        await DatabaseSeeder.SeedAsync(fixture.Context);
        var count2 = await fixture.Context.TodoItems.CountAsync();
        Assert.Equal(5, count2);
    }

    /// <summary>
    /// TS-074: 既にデータが存在する場合にシードデータが投入されないこと
    /// </summary>
    [Fact]
    [Trait("Category", "Database")]
    [Trait("TestId", "TS-074")]
    public async Task TS074_Seed_ExistingData_NoSeed()
    {
        using var fixture = new TestFixture();

        // 手動で1件追加
        fixture.Context.TodoItems.Add(new TodoItem
        {
            Title = "手動追加",
            CreatedAt = DateTime.Now
        });
        await fixture.Context.SaveChangesAsync();

        // シード実行（既にデータがあるのでスキップされるべき）
        await DatabaseSeeder.SeedAsync(fixture.Context);

        var items = await fixture.Context.TodoItems.ToListAsync();
        Assert.Single(items);
        Assert.Equal("手動追加", items[0].Title);
    }

    /// <summary>
    /// TS-075: シードデータの DueDate が起動日からの相対日数で設定されること
    /// </summary>
    [Fact]
    [Trait("Category", "Database")]
    [Trait("TestId", "TS-075")]
    public async Task TS075_Seed_DueDateRelativeDays()
    {
        using var fixture = new TestFixture();

        var before = DateTime.Now;
        await DatabaseSeeder.SeedAsync(fixture.Context);
        var after = DateTime.Now;

        var items = await fixture.Context.TodoItems.OrderBy(t => t.Id).ToListAsync();

        // 各レコードのDueDateが相対日数に基づくこと
        // Record 1: +2日
        Assert.NotNull(items[0].DueDate);
        Assert.InRange(items[0].DueDate!.Value,
            before.AddDays(2).AddMinutes(-1),
            after.AddDays(2).AddMinutes(1));

        // Record 2: +5日
        Assert.NotNull(items[1].DueDate);
        Assert.InRange(items[1].DueDate!.Value,
            before.AddDays(5).AddMinutes(-1),
            after.AddDays(5).AddMinutes(1));

        // Record 3: +1日
        Assert.NotNull(items[2].DueDate);
        Assert.InRange(items[2].DueDate!.Value,
            before.AddDays(1).AddMinutes(-1),
            after.AddDays(1).AddMinutes(1));

        // Record 4: +7日
        Assert.NotNull(items[3].DueDate);
        Assert.InRange(items[3].DueDate!.Value,
            before.AddDays(7).AddMinutes(-1),
            after.AddDays(7).AddMinutes(1));

        // Record 5: -1日（過去）
        Assert.NotNull(items[4].DueDate);
        Assert.InRange(items[4].DueDate!.Value,
            before.AddDays(-1).AddMinutes(-1),
            after.AddDays(-1).AddMinutes(1));
    }

    /// <summary>
    /// TS-076: シードデータの CreatedAt が全レコード同一の値であること
    /// </summary>
    [Fact]
    [Trait("Category", "Database")]
    [Trait("TestId", "TS-076")]
    public async Task TS076_Seed_CreatedAt_AllSame()
    {
        using var fixture = new TestFixture();

        await DatabaseSeeder.SeedAsync(fixture.Context);

        // 変更トラッカーをクリアしてDBから再読み込み
        fixture.Context.ChangeTracker.Clear();

        var items = await fixture.Context.TodoItems.ToListAsync();
        var createdAts = items.Select(i => i.CreatedAt).Distinct().ToList();

        // ValueConverterで秒単位に丸められるため、全て同一値になるべき
        Assert.Single(createdAts);
    }

    // ========================================
    // 接続・設定テスト TS-077
    // ========================================

    /// <summary>
    /// TS-077: 接続文字列で TodoDbContext が正常に動作すること
    /// モダン版では ConfigurationManager ではなく DI 構成で接続文字列を管理
    /// </summary>
    [Fact]
    [Trait("Category", "Database")]
    [Trait("TestId", "TS-077")]
    public void TS077_ConnectionString_CanCreateContext()
    {
        using var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<TodoDbContext>()
            .UseSqlite(connection)
            .Options;

        using var context = new TodoDbContext(options);
        context.Database.EnsureCreated();

        // コンテキストが正常に動作すること
        Assert.True(context.Database.CanConnect());
        Assert.NotNull(context.TodoItems);
    }
}
