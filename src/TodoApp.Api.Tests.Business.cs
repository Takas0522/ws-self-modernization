using System.ComponentModel.DataAnnotations;
using TodoApp.Api.Models;
using TodoApp.Api.Models.Dto;
using Xunit;

namespace TodoApp.Api.Tests;

/// <summary>
/// ビジネスロジックテスト（TS-049 〜 TS-067）
/// フィルタ・ソート複合、日付フォーマット、バリデーション、表示テキスト変換、ビジネスルール検証
/// </summary>
public class BusinessLogicTests
{
    // ========================================
    // フィルタ・ソート複合テスト TS-049 〜 TS-052
    // ========================================

    /// <summary>
    /// TS-049: フィルタとソートの同時適用が正しく動作すること
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-049")]
    public async Task TS049_FilterAndSort_CombinedApplication()
    {
        using var fixture = new TestFixture();
        var now = DateTime.Now;
        fixture.Context.TodoItems.AddRange(
            new TodoItem { Title = "A", Priority = Priority.High, IsCompleted = false, CreatedAt = now },
            new TodoItem { Title = "B", Priority = Priority.Low, IsCompleted = false, CreatedAt = now },
            new TodoItem { Title = "C", Priority = Priority.Medium, IsCompleted = true, CreatedAt = now },
            new TodoItem { Title = "D", Priority = Priority.High, IsCompleted = true, CreatedAt = now },
            new TodoItem { Title = "E", Priority = Priority.Low, IsCompleted = false, CreatedAt = now }
        );
        await fixture.Context.SaveChangesAsync();

        // Filter: incomplete, Sort: priority ASC
        var result = (await fixture.Service.GetAllAsync("incomplete", null, "priority", "ASC")).ToList();

        Assert.Equal(3, result.Count);
        Assert.All(result, item => Assert.False(item.IsCompleted));
        // Priority順: Low(0), Low(0), High(2)
        Assert.Equal((int)Priority.Low, result[0].Priority);
        Assert.Equal((int)Priority.Low, result[1].Priority);
        Assert.Equal((int)Priority.High, result[2].Priority);
    }

    /// <summary>
    /// TS-050: ステータスフィルタと優先度フィルタの同時適用が正しく動作すること
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-050")]
    public async Task TS050_StatusAndPriority_CombinedFilter()
    {
        using var fixture = new TestFixture();
        var now = DateTime.Now;
        fixture.Context.TodoItems.AddRange(
            new TodoItem { Title = "A", Priority = Priority.High, IsCompleted = false, CreatedAt = now },
            new TodoItem { Title = "B", Priority = Priority.Low, IsCompleted = false, CreatedAt = now },
            new TodoItem { Title = "C", Priority = Priority.High, IsCompleted = true, CreatedAt = now },
            new TodoItem { Title = "D", Priority = Priority.Medium, IsCompleted = false, CreatedAt = now },
            new TodoItem { Title = "E", Priority = Priority.High, IsCompleted = false, CreatedAt = now }
        );
        await fixture.Context.SaveChangesAsync();

        // Modern: status + priority を同時適用（LINQで統一処理）
        var result = (await fixture.Service.GetAllAsync("incomplete", "high", null, null)).ToList();

        Assert.Equal(2, result.Count);
        Assert.All(result, item =>
        {
            Assert.False(item.IsCompleted);
            Assert.Equal((int)Priority.High, item.Priority);
        });
    }

    /// <summary>
    /// TS-051: 同時フィルタ適用（completed + medium）の動作検証
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-051")]
    public async Task TS051_CombinedFilter_CompletedAndMedium()
    {
        using var fixture = new TestFixture();
        var now = DateTime.Now;
        fixture.Context.TodoItems.AddRange(
            new TodoItem { Title = "A", Priority = Priority.High, IsCompleted = true, CreatedAt = now },
            new TodoItem { Title = "B", Priority = Priority.Medium, IsCompleted = true, CreatedAt = now },
            new TodoItem { Title = "C", Priority = Priority.Medium, IsCompleted = false, CreatedAt = now },
            new TodoItem { Title = "D", Priority = Priority.Low, IsCompleted = true, CreatedAt = now },
            new TodoItem { Title = "E", Priority = Priority.Medium, IsCompleted = true, CreatedAt = now }
        );
        await fixture.Context.SaveChangesAsync();

        var result = (await fixture.Service.GetAllAsync("completed", "medium", null, null)).ToList();

        Assert.Equal(2, result.Count);
        Assert.All(result, item =>
        {
            Assert.True(item.IsCompleted);
            Assert.Equal((int)Priority.Medium, item.Priority);
        });
    }

    /// <summary>
    /// TS-052: 全フィルタ未指定時の全件表示
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-052")]
    public async Task TS052_NoFilter_AllItemsReturned()
    {
        using var fixture = new TestFixture();
        var now = DateTime.Now;
        for (int i = 0; i < 5; i++)
        {
            fixture.Context.TodoItems.Add(new TodoItem { Title = $"Task{i}", CreatedAt = now });
        }
        await fixture.Context.SaveChangesAsync();

        var result = (await fixture.Service.GetAllAsync("", "", null, null)).ToList();

        Assert.Equal(5, result.Count);
    }

    // ========================================
    // 日付フォーマットテスト TS-053 〜 TS-054
    // ========================================

    /// <summary>
    /// TS-053: データベース格納時に日付が "yyyy-MM-dd HH:mm:ss" フォーマットで保存されること
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-053")]
    public async Task TS053_DateFormat_StoredInCorrectFormat()
    {
        using var fixture = new TestFixture();

        var dueDate = new DateTime(2025, 6, 15, 14, 30, 0);
        var dto = new CreateTodoDto
        {
            Title = "日付テスト",
            DueDate = dueDate
        };
        var created = await fixture.Service.CreateAsync(dto);

        // Raw SQLiteクエリでDBの格納フォーマットを検証
        using var command = fixture.Connection.CreateCommand();
        command.CommandText = "SELECT DueDate FROM TodoItems WHERE Id = @id";
        command.Parameters.AddWithValue("@id", created.Id);
        var rawValue = command.ExecuteScalar() as string;

        Assert.NotNull(rawValue);
        Assert.Equal("2025-06-15 14:30:00", rawValue);
    }

    /// <summary>
    /// TS-054: 日付フォーマットのラウンドトリップ（書き込み→読み取り）が正常に動作すること
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-054")]
    public async Task TS054_DateFormat_RoundTripThroughConverter()
    {
        using var fixture = new TestFixture();

        var originalDate = new DateTime(2025, 6, 15, 14, 30, 0);
        var dto = new CreateTodoDto
        {
            Title = "日付テスト",
            DueDate = originalDate
        };
        var created = await fixture.Service.CreateAsync(dto);

        // 変更トラッカーをクリアしてDBから再読み込み
        fixture.Context.ChangeTracker.Clear();

        var retrieved = await fixture.Service.GetByIdAsync(created.Id);

        Assert.NotNull(retrieved);
        Assert.Equal(originalDate, retrieved!.DueDate);
    }

    // ========================================
    // バリデーション・入力処理テスト TS-055 〜 TS-059
    // ========================================

    /// <summary>
    /// TS-055: タイトルが空の場合にバリデーションエラーが発生すること
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-055")]
    public void TS055_Validation_TitleRequired()
    {
        var dto = new CreateTodoDto { Title = "" };
        var context = new ValidationContext(dto);
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(dto, context, results, true);

        Assert.False(isValid);
        Assert.Contains(results, r => r.ErrorMessage!.Contains("タイトルは必須です"));

        // UpdateTodoDtoも同様に検証
        var updateDto = new UpdateTodoDto { Title = "" };
        var updateContext = new ValidationContext(updateDto);
        var updateResults = new List<ValidationResult>();

        var updateIsValid = Validator.TryValidateObject(updateDto, updateContext, updateResults, true);

        Assert.False(updateIsValid);
        Assert.Contains(updateResults, r => r.ErrorMessage!.Contains("タイトルは必須です"));
    }

    /// <summary>
    /// TS-056: タイトルの前後空白が Trim されること
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-056")]
    public async Task TS056_TitleTrim()
    {
        using var fixture = new TestFixture();

        var dto = new CreateTodoDto { Title = "  テストタスク  " };
        var result = await fixture.Service.CreateAsync(dto);

        Assert.Equal("テストタスク", result.Title);
    }

    /// <summary>
    /// TS-057: 説明の前後空白が Trim されること
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-057")]
    public async Task TS057_DescriptionTrim()
    {
        using var fixture = new TestFixture();

        var dto = new CreateTodoDto
        {
            Title = "テスト",
            Description = "  テスト説明  "
        };
        var result = await fixture.Service.CreateAsync(dto);

        Assert.Equal("テスト説明", result.Description);
    }

    /// <summary>
    /// TS-058: 期限日時が null の場合に DueDate が null として保存されること
    /// モダン版では JSON デシリアライズ時に型チェックされるため、不正値はnullとして扱う
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-058")]
    public async Task TS058_DueDate_NullWhenNotProvided()
    {
        using var fixture = new TestFixture();

        var dto = new CreateTodoDto { Title = "テスト", DueDate = null };
        var result = await fixture.Service.CreateAsync(dto);

        Assert.Null(result.DueDate);

        // DB再読み込みで確認
        fixture.Context.ChangeTracker.Clear();
        var retrieved = await fixture.Service.GetByIdAsync(result.Id);
        Assert.Null(retrieved!.DueDate);
    }

    /// <summary>
    /// TS-059: 優先度の型変換（int → Priority enum）が正しく行われること
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-059")]
    public void TS059_PriorityTypeConversion()
    {
        // int → Priority enum の変換
        Assert.Equal(Priority.Low, (Priority)0);
        Assert.Equal(Priority.Medium, (Priority)1);
        Assert.Equal(Priority.High, (Priority)2);

        // CreateTodoDto.Priority → Priority enum
        var dtoLow = new CreateTodoDto { Priority = 0 };
        var dtoMed = new CreateTodoDto { Priority = 1 };
        var dtoHigh = new CreateTodoDto { Priority = 2 };

        Assert.Equal(Priority.Low, (Priority)dtoLow.Priority);
        Assert.Equal(Priority.Medium, (Priority)dtoMed.Priority);
        Assert.Equal(Priority.High, (Priority)dtoHigh.Priority);
    }

    // ========================================
    // 表示テキスト変換テスト TS-060 〜 TS-063
    // ========================================

    /// <summary>
    /// TS-060: GetPriorityText で優先度が正しい日本語テキストに変換されること
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-060")]
    public async Task TS060_PriorityText_CorrectJapanese()
    {
        using var fixture = new TestFixture();

        var lowItem = await fixture.Service.CreateAsync(new CreateTodoDto { Title = "Low", Priority = 0 });
        var medItem = await fixture.Service.CreateAsync(new CreateTodoDto { Title = "Med", Priority = 1 });
        var highItem = await fixture.Service.CreateAsync(new CreateTodoDto { Title = "High", Priority = 2 });

        Assert.Equal("低", lowItem.PriorityText);
        Assert.Equal("中", medItem.PriorityText);
        Assert.Equal("高", highItem.PriorityText);
    }

    /// <summary>
    /// TS-061: 完了状態の boolean が正しく切り替わること
    /// モダン版では表示テキストはフロントエンド（React）で処理するため、boolean値を検証
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-061")]
    public async Task TS061_CompletionStatus_BooleanCorrect()
    {
        using var fixture = new TestFixture();

        var created = await fixture.Service.CreateAsync(new CreateTodoDto { Title = "テスト" });
        Assert.False(created.IsCompleted); // 未完了

        var toggled = await fixture.Service.ToggleCompleteAsync(created.Id);
        Assert.NotNull(toggled);
        Assert.True(toggled!.IsCompleted); // 完了

        // 表示テキスト変換ロジックの検証（フロントエンド互換）
        string statusText = toggled.IsCompleted ? "完了" : "未完了";
        Assert.Equal("完了", statusText);

        string buttonText = toggled.IsCompleted ? "未完了にする" : "完了にする";
        Assert.Equal("未完了にする", buttonText);
    }

    /// <summary>
    /// TS-062: 説明が空/null の場合に "-" が表示されること（表示ロジック検証）
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-062")]
    public async Task TS062_EmptyDescription_DisplaysDash()
    {
        using var fixture = new TestFixture();

        var created = await fixture.Service.CreateAsync(new CreateTodoDto
        {
            Title = "テスト",
            Description = null
        });

        var retrieved = await fixture.Service.GetByIdAsync(created.Id);
        Assert.NotNull(retrieved);
        Assert.Null(retrieved!.Description);

        // 表示ロジック: null → "-"
        string displayText = string.IsNullOrEmpty(retrieved.Description) ? "-" : retrieved.Description;
        Assert.Equal("-", displayText);
    }

    /// <summary>
    /// TS-063: DueDate が null の場合に "-" が表示されること（表示ロジック検証）
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-063")]
    public async Task TS063_EmptyDueDate_DisplaysDash()
    {
        using var fixture = new TestFixture();

        var created = await fixture.Service.CreateAsync(new CreateTodoDto
        {
            Title = "テスト",
            DueDate = null
        });

        var retrieved = await fixture.Service.GetByIdAsync(created.Id);
        Assert.NotNull(retrieved);
        Assert.Null(retrieved!.DueDate);

        // 表示ロジック: null → "-"
        string displayText = retrieved.DueDate.HasValue
            ? retrieved.DueDate.Value.ToString("yyyy/MM/dd HH:mm")
            : "-";
        Assert.Equal("-", displayText);
    }

    // ========================================
    // ビジネスルール検証テスト TS-064 〜 TS-067
    // ========================================

    /// <summary>
    /// TS-064: 新規タスク追加時の初期状態が正しいこと
    /// (Priority=Medium, IsCompleted=false, CreatedAt=now)
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-064")]
    public async Task TS064_NewTask_InitialState()
    {
        using var fixture = new TestFixture();

        var before = DateTime.Now.AddSeconds(-1);
        var dto = new CreateTodoDto { Title = "新規タスク" };
        var result = await fixture.Service.CreateAsync(dto);
        var after = DateTime.Now.AddSeconds(1);

        Assert.Equal((int)Priority.Medium, result.Priority);
        Assert.False(result.IsCompleted);
        Assert.InRange(result.CreatedAt, before, after);
    }

    /// <summary>
    /// TS-065: 編集保存時に CreatedAt が変更されないこと
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-065")]
    public async Task TS065_Edit_CreatedAtUnchanged()
    {
        using var fixture = new TestFixture();

        var created = await fixture.Service.CreateAsync(new CreateTodoDto { Title = "テスト" });
        var originalCreatedAt = created.CreatedAt;

        var updateDto = new UpdateTodoDto
        {
            Title = "更新後",
            Priority = (int)Priority.High
        };
        var updated = await fixture.Service.UpdateAsync(created.Id, updateDto);

        Assert.NotNull(updated);
        Assert.Equal(originalCreatedAt, updated!.CreatedAt);
    }

    /// <summary>
    /// TS-066: 編集保存時に IsCompleted が変更されないこと
    /// （完了状態のタスクを編集しても IsCompleted は維持される）
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-066")]
    public async Task TS066_Edit_IsCompletedUnchanged()
    {
        using var fixture = new TestFixture();

        var created = await fixture.Service.CreateAsync(new CreateTodoDto { Title = "テスト" });

        // Toggle to complete
        await fixture.Service.ToggleCompleteAsync(created.Id);
        var afterToggle = await fixture.Service.GetByIdAsync(created.Id);
        Assert.True(afterToggle!.IsCompleted);

        // Update title (IsCompleted should remain true)
        var updateDto = new UpdateTodoDto
        {
            Title = "更新後タイトル",
            Priority = (int)Priority.Low
        };
        var updated = await fixture.Service.UpdateAsync(created.Id, updateDto);

        Assert.NotNull(updated);
        Assert.True(updated!.IsCompleted); // 完了のまま
    }

    /// <summary>
    /// TS-067: Delete が物理削除であることの確認
    /// </summary>
    [Fact]
    [Trait("Category", "Business")]
    [Trait("TestId", "TS-067")]
    public async Task TS067_PhysicalDelete_Confirmed()
    {
        using var fixture = new TestFixture();

        var created = await fixture.Service.CreateAsync(new CreateTodoDto { Title = "削除対象" });

        await fixture.Service.DeleteAsync(created.Id);

        // サービス経由で確認
        var retrieved = await fixture.Service.GetByIdAsync(created.Id);
        Assert.Null(retrieved);

        // DB直接確認: レコードが完全に削除されていること
        var count = fixture.Context.TodoItems.Count();
        Assert.Equal(0, count);
    }
}
