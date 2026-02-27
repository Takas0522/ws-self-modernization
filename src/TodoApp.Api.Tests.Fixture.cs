using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.Services;

namespace TodoApp.Api.Tests;

/// <summary>
/// テスト用フィクスチャ：SQLite InMemory DBで独立したテスト環境を提供
/// 各テストメソッドで using var fixture = new TestFixture(); として使用
/// </summary>
public class TestFixture : IDisposable
{
    public SqliteConnection Connection { get; }
    public TodoDbContext Context { get; }
    public TodoService Service { get; }

    public TestFixture()
    {
        Connection = new SqliteConnection("DataSource=:memory:");
        Connection.Open();

        var options = new DbContextOptionsBuilder<TodoDbContext>()
            .UseSqlite(Connection)
            .Options;

        Context = new TodoDbContext(options);
        Context.Database.EnsureCreated();
        Service = new TodoService(Context);
    }

    public void Dispose()
    {
        Context.Dispose();
        Connection.Dispose();
    }
}
