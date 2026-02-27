using TodoApp.Api.Models;
using TodoApp.Api.Models.Dto;
using Xunit;

namespace TodoApp.Api.Tests;

/// <summary>
/// フィルタリング・ソートテスト（TS-034 〜 TS-048）
/// TodoService の GetAllAsync のフィルタ・ソート機能を検証
/// </summary>
public class ServiceFilterSortTests
{
    /// <summary>
    /// フィルタテスト用データを投入（5件）
    /// Task1: Low/incomplete, Task2: Medium/complete, Task3: High/incomplete,
    /// Task4: High/complete, Task5: Medium/incomplete
    /// </summary>
    private static async Task SeedFilterData(TestFixture fixture)
    {
        var now = DateTime.Now;
        var items = new[]
        {
            new TodoItem { Title = "Task1", Priority = Priority.Low, IsCompleted = false, CreatedAt = now },
            new TodoItem { Title = "Task2", Priority = Priority.Medium, IsCompleted = true, CreatedAt = now },
            new TodoItem { Title = "Task3", Priority = Priority.High, IsCompleted = false, CreatedAt = now },
            new TodoItem { Title = "Task4", Priority = Priority.High, IsCompleted = true, CreatedAt = now },
            new TodoItem { Title = "Task5", Priority = Priority.Medium, IsCompleted = false, CreatedAt = now },
        };
        fixture.Context.TodoItems.AddRange(items);
        await fixture.Context.SaveChangesAsync();
    }

    /// <summary>
    /// ソートテスト用データを投入（3件）
    /// Task1: Low, DueDate=1/3, CreatedAt=10:00
    /// Task2: High, DueDate=1/1, CreatedAt=11:00
    /// Task3: Medium, DueDate=1/2, CreatedAt=12:00
    /// </summary>
    private static async Task SeedSortData(TestFixture fixture)
    {
        var items = new[]
        {
            new TodoItem
            {
                Title = "Task1", Priority = Priority.Low,
                DueDate = new DateTime(2025, 1, 3, 0, 0, 0),
                CreatedAt = new DateTime(2025, 1, 1, 10, 0, 0)
            },
            new TodoItem
            {
                Title = "Task2", Priority = Priority.High,
                DueDate = new DateTime(2025, 1, 1, 0, 0, 0),
                CreatedAt = new DateTime(2025, 1, 1, 11, 0, 0)
            },
            new TodoItem
            {
                Title = "Task3", Priority = Priority.Medium,
                DueDate = new DateTime(2025, 1, 2, 0, 0, 0),
                CreatedAt = new DateTime(2025, 1, 1, 12, 0, 0)
            },
        };
        fixture.Context.TodoItems.AddRange(items);
        await fixture.Context.SaveChangesAsync();
    }

    // ========================================
    // フィルタリングテスト TS-034 〜 TS-041
    // ========================================

    /// <summary>
    /// TS-034: GetAll フィルタ - "completed" で完了タスクのみ取得されること
    /// </summary>
    [Fact]
    [Trait("Category", "Filter")]
    [Trait("TestId", "TS-034")]
    public async Task TS034_Filter_Completed_ReturnsOnlyCompleted()
    {
        using var fixture = new TestFixture();
        await SeedFilterData(fixture);

        var result = (await fixture.Service.GetAllAsync("completed", null, null, null)).ToList();

        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.True(item.IsCompleted));
    }

    /// <summary>
    /// TS-035: GetAll フィルタ - "incomplete" で未完了タスクのみ取得されること
    /// </summary>
    [Fact]
    [Trait("Category", "Filter")]
    [Trait("TestId", "TS-035")]
    public async Task TS035_Filter_Incomplete_ReturnsOnlyIncomplete()
    {
        using var fixture = new TestFixture();
        await SeedFilterData(fixture);

        var result = (await fixture.Service.GetAllAsync("incomplete", null, null, null)).ToList();

        Assert.Equal(3, result.Count);
        Assert.All(result, item => Assert.False(item.IsCompleted));
    }

    /// <summary>
    /// TS-036: GetAll フィルタ - "low" で優先度 Low のタスクのみ取得されること
    /// </summary>
    [Fact]
    [Trait("Category", "Filter")]
    [Trait("TestId", "TS-036")]
    public async Task TS036_Filter_Low_ReturnsOnlyLow()
    {
        using var fixture = new TestFixture();
        await SeedFilterData(fixture);

        var result = (await fixture.Service.GetAllAsync(null, "low", null, null)).ToList();

        Assert.Single(result);
        Assert.Equal((int)Priority.Low, result[0].Priority);
    }

    /// <summary>
    /// TS-037: GetAll フィルタ - "medium" で優先度 Medium のタスクのみ取得されること
    /// </summary>
    [Fact]
    [Trait("Category", "Filter")]
    [Trait("TestId", "TS-037")]
    public async Task TS037_Filter_Medium_ReturnsOnlyMedium()
    {
        using var fixture = new TestFixture();
        await SeedFilterData(fixture);

        var result = (await fixture.Service.GetAllAsync(null, "medium", null, null)).ToList();

        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.Equal((int)Priority.Medium, item.Priority));
    }

    /// <summary>
    /// TS-038: GetAll フィルタ - "high" で優先度 High のタスクのみ取得されること
    /// </summary>
    [Fact]
    [Trait("Category", "Filter")]
    [Trait("TestId", "TS-038")]
    public async Task TS038_Filter_High_ReturnsOnlyHigh()
    {
        using var fixture = new TestFixture();
        await SeedFilterData(fixture);

        var result = (await fixture.Service.GetAllAsync(null, "high", null, null)).ToList();

        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.Equal((int)Priority.High, item.Priority));
    }

    /// <summary>
    /// TS-039: GetAll フィルタ - 空文字列でフィルタなし（全件取得）
    /// </summary>
    [Fact]
    [Trait("Category", "Filter")]
    [Trait("TestId", "TS-039")]
    public async Task TS039_Filter_EmptyString_ReturnsAll()
    {
        using var fixture = new TestFixture();
        await SeedFilterData(fixture);

        var result = (await fixture.Service.GetAllAsync("", "", null, null)).ToList();

        Assert.Equal(5, result.Count);
    }

    /// <summary>
    /// TS-040: GetAll フィルタ - null でフィルタなし（全件取得）
    /// </summary>
    [Fact]
    [Trait("Category", "Filter")]
    [Trait("TestId", "TS-040")]
    public async Task TS040_Filter_Null_ReturnsAll()
    {
        using var fixture = new TestFixture();
        await SeedFilterData(fixture);

        var result = (await fixture.Service.GetAllAsync(null, null, null, null)).ToList();

        Assert.Equal(5, result.Count);
    }

    /// <summary>
    /// TS-041: GetAll フィルタ - フィルタ条件に該当するレコードがない場合に空リストが返却されること
    /// </summary>
    [Fact]
    [Trait("Category", "Filter")]
    [Trait("TestId", "TS-041")]
    public async Task TS041_Filter_NoMatch_ReturnsEmptyList()
    {
        using var fixture = new TestFixture();

        // 全て未完了のタスクのみ投入
        var now = DateTime.Now;
        fixture.Context.TodoItems.AddRange(
            new TodoItem { Title = "A", IsCompleted = false, CreatedAt = now },
            new TodoItem { Title = "B", IsCompleted = false, CreatedAt = now },
            new TodoItem { Title = "C", IsCompleted = false, CreatedAt = now }
        );
        await fixture.Context.SaveChangesAsync();

        // completedフィルタ → 該当なし
        var result = (await fixture.Service.GetAllAsync("completed", null, null, null)).ToList();

        Assert.Empty(result);
    }

    // ========================================
    // ソートテスト TS-042 〜 TS-048
    // ========================================

    /// <summary>
    /// TS-042: GetAll ソート - priority ASC で優先度の昇順にソートされること
    /// </summary>
    [Fact]
    [Trait("Category", "Sort")]
    [Trait("TestId", "TS-042")]
    public async Task TS042_Sort_Priority_ASC()
    {
        using var fixture = new TestFixture();
        await SeedSortData(fixture);

        var result = (await fixture.Service.GetAllAsync(null, null, "priority", "ASC")).ToList();

        Assert.Equal(3, result.Count);
        Assert.Equal((int)Priority.Low, result[0].Priority);    // Low=0
        Assert.Equal((int)Priority.Medium, result[1].Priority); // Medium=1
        Assert.Equal((int)Priority.High, result[2].Priority);   // High=2
    }

    /// <summary>
    /// TS-043: GetAll ソート - priority DESC で優先度の降順にソートされること
    /// </summary>
    [Fact]
    [Trait("Category", "Sort")]
    [Trait("TestId", "TS-043")]
    public async Task TS043_Sort_Priority_DESC()
    {
        using var fixture = new TestFixture();
        await SeedSortData(fixture);

        var result = (await fixture.Service.GetAllAsync(null, null, "priority", "DESC")).ToList();

        Assert.Equal(3, result.Count);
        Assert.Equal((int)Priority.High, result[0].Priority);   // High=2
        Assert.Equal((int)Priority.Medium, result[1].Priority); // Medium=1
        Assert.Equal((int)Priority.Low, result[2].Priority);    // Low=0
    }

    /// <summary>
    /// TS-044: GetAll ソート - duedate ASC で期限日の昇順にソートされること
    /// </summary>
    [Fact]
    [Trait("Category", "Sort")]
    [Trait("TestId", "TS-044")]
    public async Task TS044_Sort_DueDate_ASC()
    {
        using var fixture = new TestFixture();
        await SeedSortData(fixture);

        var result = (await fixture.Service.GetAllAsync(null, null, "duedate", "ASC")).ToList();

        Assert.Equal(3, result.Count);
        // DueDate ASC: 2025-01-01 < 2025-01-02 < 2025-01-03
        Assert.True(result[0].DueDate <= result[1].DueDate);
        Assert.True(result[1].DueDate <= result[2].DueDate);
    }

    /// <summary>
    /// TS-045: GetAll ソート - duedate DESC で期限日の降順にソートされること
    /// </summary>
    [Fact]
    [Trait("Category", "Sort")]
    [Trait("TestId", "TS-045")]
    public async Task TS045_Sort_DueDate_DESC()
    {
        using var fixture = new TestFixture();
        await SeedSortData(fixture);

        var result = (await fixture.Service.GetAllAsync(null, null, "duedate", "DESC")).ToList();

        Assert.Equal(3, result.Count);
        // DueDate DESC: 2025-01-03 > 2025-01-02 > 2025-01-01
        Assert.True(result[0].DueDate >= result[1].DueDate);
        Assert.True(result[1].DueDate >= result[2].DueDate);
    }

    /// <summary>
    /// TS-046: GetAll ソート - createdAt 指定時はソート方向指定が無視され常に DESC になること
    /// </summary>
    [Fact]
    [Trait("Category", "Sort")]
    [Trait("TestId", "TS-046")]
    public async Task TS046_Sort_CreatedAt_AlwaysDESC()
    {
        using var fixture = new TestFixture();
        await SeedSortData(fixture);

        // sortDirection="ASC" を指定しても、createdAtは常にDESC
        var result = (await fixture.Service.GetAllAsync(null, null, "createdAt", "ASC")).ToList();

        Assert.Equal(3, result.Count);
        // CreatedAt DESC: 12:00 > 11:00 > 10:00
        Assert.True(result[0].CreatedAt >= result[1].CreatedAt);
        Assert.True(result[1].CreatedAt >= result[2].CreatedAt);
    }

    /// <summary>
    /// TS-047: GetAll ソート - sortField 未指定時にデフォルトソート（CreatedAt DESC）が適用されること
    /// </summary>
    [Fact]
    [Trait("Category", "Sort")]
    [Trait("TestId", "TS-047")]
    public async Task TS047_Sort_Default_CreatedAtDESC()
    {
        using var fixture = new TestFixture();
        await SeedSortData(fixture);

        var result = (await fixture.Service.GetAllAsync(null, null, null, null)).ToList();

        Assert.Equal(3, result.Count);
        // Default: CreatedAt DESC
        Assert.True(result[0].CreatedAt >= result[1].CreatedAt);
        Assert.True(result[1].CreatedAt >= result[2].CreatedAt);
    }

    /// <summary>
    /// TS-048: GetAll ソート - 不明な sortField 値を指定した場合にデフォルトソートが適用されること
    /// </summary>
    [Fact]
    [Trait("Category", "Sort")]
    [Trait("TestId", "TS-048")]
    public async Task TS048_Sort_UnknownField_FallbackToDefault()
    {
        using var fixture = new TestFixture();
        await SeedSortData(fixture);

        var result = (await fixture.Service.GetAllAsync(null, null, "unknown_field", "ASC")).ToList();

        Assert.Equal(3, result.Count);
        // Fallback: CreatedAt DESC
        Assert.True(result[0].CreatedAt >= result[1].CreatedAt);
        Assert.True(result[1].CreatedAt >= result[2].CreatedAt);
    }
}
