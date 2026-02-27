using TodoApp.Api.Models;
using Xunit;

namespace TodoApp.Api.Tests;

/// <summary>
/// モデル層テスト（TS-001 〜 TS-010）
/// TodoItem コンストラクタのデフォルト値、Priority 列挙型の値を検証
/// </summary>
public class ModelTests
{
    /// <summary>
    /// TS-001: TodoItem コンストラクタ - CreatedAt の初期値が DateTime.Now に近い値であること
    /// </summary>
    [Fact]
    [Trait("Category", "Model")]
    [Trait("TestId", "TS-001")]
    public void TS001_TodoItem_CreatedAt_DefaultIsCloseToNow()
    {
        var before = DateTime.Now.AddSeconds(-1);
        var item = new TodoItem();
        var after = DateTime.Now.AddSeconds(1);

        Assert.InRange(item.CreatedAt, before, after);
    }

    /// <summary>
    /// TS-002: TodoItem コンストラクタ - Priority の初期値が Medium であること
    /// </summary>
    [Fact]
    [Trait("Category", "Model")]
    [Trait("TestId", "TS-002")]
    public void TS002_TodoItem_Priority_DefaultIsMedium()
    {
        var item = new TodoItem();
        Assert.Equal(Priority.Medium, item.Priority);
    }

    /// <summary>
    /// TS-003: TodoItem コンストラクタ - IsCompleted の初期値が false であること
    /// </summary>
    [Fact]
    [Trait("Category", "Model")]
    [Trait("TestId", "TS-003")]
    public void TS003_TodoItem_IsCompleted_DefaultIsFalse()
    {
        var item = new TodoItem();
        Assert.False(item.IsCompleted);
    }

    /// <summary>
    /// TS-004: TodoItem コンストラクタ - DueDate の初期値が null であること
    /// </summary>
    [Fact]
    [Trait("Category", "Model")]
    [Trait("TestId", "TS-004")]
    public void TS004_TodoItem_DueDate_DefaultIsNull()
    {
        var item = new TodoItem();
        Assert.Null(item.DueDate);
    }

    /// <summary>
    /// TS-005: TodoItem コンストラクタ - Description の初期値が null であること
    /// </summary>
    [Fact]
    [Trait("Category", "Model")]
    [Trait("TestId", "TS-005")]
    public void TS005_TodoItem_Description_DefaultIsNull()
    {
        var item = new TodoItem();
        Assert.Null(item.Description);
    }

    /// <summary>
    /// TS-006: TodoItem コンストラクタ - Id の初期値が 0 であること
    /// </summary>
    [Fact]
    [Trait("Category", "Model")]
    [Trait("TestId", "TS-006")]
    public void TS006_TodoItem_Id_DefaultIsZero()
    {
        var item = new TodoItem();
        Assert.Equal(0, item.Id);
    }

    /// <summary>
    /// TS-007: TodoItem コンストラクタ - Title の初期値
    /// モダン版では string.Empty（レガシーでは null だったが、nullable reference types 対応で string.Empty に変更）
    /// </summary>
    [Fact]
    [Trait("Category", "Model")]
    [Trait("TestId", "TS-007")]
    public void TS007_TodoItem_Title_DefaultIsEmpty()
    {
        var item = new TodoItem();
        Assert.Equal(string.Empty, item.Title);
    }

    /// <summary>
    /// TS-008: Priority 列挙型 - Low の値が 0 であること
    /// </summary>
    [Fact]
    [Trait("Category", "Model")]
    [Trait("TestId", "TS-008")]
    public void TS008_Priority_Low_Equals0()
    {
        Assert.Equal(0, (int)Priority.Low);
    }

    /// <summary>
    /// TS-009: Priority 列挙型 - Medium の値が 1 であること
    /// </summary>
    [Fact]
    [Trait("Category", "Model")]
    [Trait("TestId", "TS-009")]
    public void TS009_Priority_Medium_Equals1()
    {
        Assert.Equal(1, (int)Priority.Medium);
    }

    /// <summary>
    /// TS-010: Priority 列挙型 - High の値が 2 であること
    /// </summary>
    [Fact]
    [Trait("Category", "Model")]
    [Trait("TestId", "TS-010")]
    public void TS010_Priority_High_Equals2()
    {
        Assert.Equal(2, (int)Priority.High);
    }
}
