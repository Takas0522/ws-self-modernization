using TodoApp.Api.Models;
using TodoApp.Api.Models.Dto;
using Xunit;

namespace TodoApp.Api.Tests;

/// <summary>
/// データアクセス層 CRUD テスト（TS-011 〜 TS-033）
/// TodoService の Create/GetById/GetAll/Update/Delete/ToggleComplete を検証
/// </summary>
public class ServiceCrudTests
{
    // ========================================
    // Add（タスク追加）テスト TS-011 〜 TS-014
    // ========================================

    /// <summary>
    /// TS-011: Add - 全フィールド指定で正常にタスクが追加されること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-011")]
    public async Task TS011_Create_AllFields_SuccessfullyAdded()
    {
        using var fixture = new TestFixture();
        var dueDate = new DateTime(2025, 6, 15, 14, 30, 0);

        var dto = new CreateTodoDto
        {
            Title = "テストタスク",
            Description = "テスト説明",
            DueDate = dueDate,
            Priority = (int)Priority.High
        };

        var result = await fixture.Service.CreateAsync(dto);

        Assert.Equal("テストタスク", result.Title);
        Assert.Equal("テスト説明", result.Description);
        Assert.NotNull(result.DueDate);
        Assert.Equal((int)Priority.High, result.Priority);

        // GetAllで取得確認
        var all = (await fixture.Service.GetAllAsync(null, null, null, null)).ToList();
        Assert.Single(all);
    }

    /// <summary>
    /// TS-012: Add - 任意フィールド（Description, DueDate）を省略して正常に追加できること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-012")]
    public async Task TS012_Create_OptionalFieldsNull_SuccessfullyAdded()
    {
        using var fixture = new TestFixture();

        var dto = new CreateTodoDto
        {
            Title = "テストタスク",
            Description = null,
            DueDate = null,
            Priority = (int)Priority.Medium
        };

        var result = await fixture.Service.CreateAsync(dto);

        Assert.Equal("テストタスク", result.Title);
        Assert.Null(result.Description);
        Assert.Null(result.DueDate);
    }

    /// <summary>
    /// TS-013: Add - CreatedAt が Add メソッド内で DateTime.Now に設定されること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-013")]
    public async Task TS013_Create_CreatedAt_AutoSetToNow()
    {
        using var fixture = new TestFixture();

        var before = DateTime.Now.AddSeconds(-1);
        var dto = new CreateTodoDto { Title = "テストタスク" };
        var result = await fixture.Service.CreateAsync(dto);
        var after = DateTime.Now.AddSeconds(1);

        // CreatedAtはサービス層でDateTime.Nowに設定される
        Assert.InRange(result.CreatedAt, before, after);
    }

    /// <summary>
    /// TS-014: Add - IsCompleted がデフォルト値 false で保存されること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-014")]
    public async Task TS014_Create_IsCompleted_DefaultFalse()
    {
        using var fixture = new TestFixture();

        var dto = new CreateTodoDto { Title = "テストタスク" };
        var result = await fixture.Service.CreateAsync(dto);

        Assert.False(result.IsCompleted);

        // DB再読み込みで確認
        fixture.Context.ChangeTracker.Clear();
        var retrieved = await fixture.Service.GetByIdAsync(result.Id);
        Assert.NotNull(retrieved);
        Assert.False(retrieved!.IsCompleted);
    }

    // ========================================
    // GetById（ID指定取得）テスト TS-015 〜 TS-017
    // ========================================

    /// <summary>
    /// TS-015: GetById - 存在するIDを指定して正常にタスクが取得できること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-015")]
    public async Task TS015_GetById_ExistingId_ReturnsItem()
    {
        using var fixture = new TestFixture();

        var dto = new CreateTodoDto
        {
            Title = "テストタスク",
            Description = "テスト説明",
            Priority = (int)Priority.High
        };
        var created = await fixture.Service.CreateAsync(dto);

        var result = await fixture.Service.GetByIdAsync(created.Id);

        Assert.NotNull(result);
        Assert.Equal(created.Id, result!.Id);
        Assert.Equal("テストタスク", result.Title);
    }

    /// <summary>
    /// TS-016: GetById - 存在しないIDを指定した場合 null が返却されること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-016")]
    public async Task TS016_GetById_NonExistingId_ReturnsNull()
    {
        using var fixture = new TestFixture();

        var result = await fixture.Service.GetByIdAsync(99999);

        Assert.Null(result);
    }

    /// <summary>
    /// TS-017: GetById - 全フィールドが正確にマッピングされること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-017")]
    public async Task TS017_GetById_AllFieldsMapped()
    {
        using var fixture = new TestFixture();

        var dueDate = new DateTime(2025, 6, 15, 14, 30, 0);
        var dto = new CreateTodoDto
        {
            Title = "マッピングテスト",
            Description = "説明テスト",
            DueDate = dueDate,
            Priority = (int)Priority.High
        };
        var created = await fixture.Service.CreateAsync(dto);

        fixture.Context.ChangeTracker.Clear();
        var result = await fixture.Service.GetByIdAsync(created.Id);

        Assert.NotNull(result);
        Assert.True(result!.Id > 0);
        Assert.Equal("マッピングテスト", result.Title);
        Assert.Equal("説明テスト", result.Description);
        Assert.Equal(dueDate, result.DueDate);
        Assert.Equal((int)Priority.High, result.Priority);
        Assert.Equal("高", result.PriorityText);
        Assert.False(result.IsCompleted);
    }

    // ========================================
    // GetAll（全件取得）テスト TS-018 〜 TS-020
    // ========================================

    /// <summary>
    /// TS-018: GetAll - デフォルトパラメータで全件取得できること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-018")]
    public async Task TS018_GetAll_DefaultReturnsAll()
    {
        using var fixture = new TestFixture();

        await fixture.Service.CreateAsync(new CreateTodoDto { Title = "タスク1" });
        await fixture.Service.CreateAsync(new CreateTodoDto { Title = "タスク2" });
        await fixture.Service.CreateAsync(new CreateTodoDto { Title = "タスク3" });

        var result = (await fixture.Service.GetAllAsync(null, null, null, null)).ToList();

        Assert.Equal(3, result.Count);
    }

    /// <summary>
    /// TS-019: GetAll - 空テーブルの場合に空のリストが返却されること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-019")]
    public async Task TS019_GetAll_EmptyTable_ReturnsEmptyList()
    {
        using var fixture = new TestFixture();

        var result = (await fixture.Service.GetAllAsync(null, null, null, null)).ToList();

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    /// <summary>
    /// TS-020: GetAll - 複数件のデータが全て正しく取得されること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-020")]
    public async Task TS020_GetAll_MultipleItems_AllReturned()
    {
        using var fixture = new TestFixture();

        for (int i = 0; i < 5; i++)
        {
            await fixture.Service.CreateAsync(new CreateTodoDto
            {
                Title = $"タスク{i + 1}",
                Priority = i % 3
            });
        }

        var result = (await fixture.Service.GetAllAsync(null, null, null, null)).ToList();

        Assert.Equal(5, result.Count);
    }

    // ========================================
    // Update（タスク更新）テスト TS-021 〜 TS-026
    // ========================================

    /// <summary>
    /// TS-021: Update - Title, Description, DueDate, Priority が正常に更新されること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-021")]
    public async Task TS021_Update_NormalUpdate_FieldsChanged()
    {
        using var fixture = new TestFixture();

        var created = await fixture.Service.CreateAsync(new CreateTodoDto
        {
            Title = "元タイトル",
            Description = "元説明",
            DueDate = DateTime.Now.AddDays(1),
            Priority = (int)Priority.Medium
        });

        var newDueDate = new DateTime(2025, 12, 31, 23, 59, 0);
        var updateDto = new UpdateTodoDto
        {
            Title = "更新後タイトル",
            Description = "更新後説明",
            DueDate = newDueDate,
            Priority = (int)Priority.Low
        };

        var updated = await fixture.Service.UpdateAsync(created.Id, updateDto);

        Assert.NotNull(updated);
        Assert.Equal("更新後タイトル", updated!.Title);
        Assert.Equal("更新後説明", updated.Description);
        Assert.Equal(newDueDate, updated.DueDate);
        Assert.Equal((int)Priority.Low, updated.Priority);
    }

    /// <summary>
    /// TS-022: Update - CreatedAt が更新されないこと
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-022")]
    public async Task TS022_Update_CreatedAt_NotChanged()
    {
        using var fixture = new TestFixture();

        var created = await fixture.Service.CreateAsync(new CreateTodoDto
        {
            Title = "テストタスク"
        });
        var originalCreatedAt = created.CreatedAt;

        var updateDto = new UpdateTodoDto
        {
            Title = "更新後タイトル",
            Priority = (int)Priority.High
        };

        var updated = await fixture.Service.UpdateAsync(created.Id, updateDto);

        Assert.NotNull(updated);
        Assert.Equal(originalCreatedAt, updated!.CreatedAt);
    }

    /// <summary>
    /// TS-023: Update - IsCompleted が更新されないこと
    /// モダン版ではUpdateTodoDtoにIsCompletedフィールドがないため、設計上変更不可
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-023")]
    public async Task TS023_Update_IsCompleted_NotChanged()
    {
        using var fixture = new TestFixture();

        var created = await fixture.Service.CreateAsync(new CreateTodoDto
        {
            Title = "テストタスク"
        });
        Assert.False(created.IsCompleted);

        var updateDto = new UpdateTodoDto
        {
            Title = "更新後タイトル",
            Priority = (int)Priority.High
        };

        var updated = await fixture.Service.UpdateAsync(created.Id, updateDto);

        Assert.NotNull(updated);
        Assert.False(updated!.IsCompleted);
    }

    /// <summary>
    /// TS-024: Update - Description を null に更新できること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-024")]
    public async Task TS024_Update_Description_ToNull()
    {
        using var fixture = new TestFixture();

        var created = await fixture.Service.CreateAsync(new CreateTodoDto
        {
            Title = "テストタスク",
            Description = "初期説明"
        });

        var updateDto = new UpdateTodoDto
        {
            Title = "テストタスク",
            Description = null,
            Priority = (int)Priority.Medium
        };

        var updated = await fixture.Service.UpdateAsync(created.Id, updateDto);

        Assert.NotNull(updated);
        Assert.Null(updated!.Description);

        // DB再読み込みで確認
        fixture.Context.ChangeTracker.Clear();
        var retrieved = await fixture.Service.GetByIdAsync(created.Id);
        Assert.Null(retrieved!.Description);
    }

    /// <summary>
    /// TS-025: Update - DueDate を null に更新できること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-025")]
    public async Task TS025_Update_DueDate_ToNull()
    {
        using var fixture = new TestFixture();

        var created = await fixture.Service.CreateAsync(new CreateTodoDto
        {
            Title = "テストタスク",
            DueDate = DateTime.Now.AddDays(1)
        });

        var updateDto = new UpdateTodoDto
        {
            Title = "テストタスク",
            DueDate = null,
            Priority = (int)Priority.Medium
        };

        var updated = await fixture.Service.UpdateAsync(created.Id, updateDto);

        Assert.NotNull(updated);
        Assert.Null(updated!.DueDate);

        // DB再読み込みで確認
        fixture.Context.ChangeTracker.Clear();
        var retrieved = await fixture.Service.GetByIdAsync(created.Id);
        Assert.Null(retrieved!.DueDate);
    }

    /// <summary>
    /// TS-026: Update - 存在しないIDを指定した場合にエラーが発生しないこと
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-026")]
    public async Task TS026_Update_NonExistingId_ReturnsNull()
    {
        using var fixture = new TestFixture();

        var updateDto = new UpdateTodoDto
        {
            Title = "テストタスク",
            Priority = (int)Priority.Medium
        };

        // 例外がスローされないこと、nullが返却されること
        var result = await fixture.Service.UpdateAsync(99999, updateDto);
        Assert.Null(result);
    }

    // ========================================
    // Delete（タスク削除）テスト TS-027 〜 TS-029
    // ========================================

    /// <summary>
    /// TS-027: Delete - 指定IDのタスクが正常に削除されること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-027")]
    public async Task TS027_Delete_ExistingId_Removed()
    {
        using var fixture = new TestFixture();

        var created = await fixture.Service.CreateAsync(new CreateTodoDto
        {
            Title = "削除テスト"
        });

        var result = await fixture.Service.DeleteAsync(created.Id);

        Assert.True(result);
        var all = (await fixture.Service.GetAllAsync(null, null, null, null)).ToList();
        Assert.Empty(all);
    }

    /// <summary>
    /// TS-028: Delete - 削除後に GetById で null が返却されること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-028")]
    public async Task TS028_Delete_ThenGetById_ReturnsNull()
    {
        using var fixture = new TestFixture();

        var created = await fixture.Service.CreateAsync(new CreateTodoDto
        {
            Title = "削除テスト"
        });

        await fixture.Service.DeleteAsync(created.Id);

        var result = await fixture.Service.GetByIdAsync(created.Id);
        Assert.Null(result);
    }

    /// <summary>
    /// TS-029: Delete - 存在しないIDを指定した場合にエラーが発生しないこと
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-029")]
    public async Task TS029_Delete_NonExistingId_NoException()
    {
        using var fixture = new TestFixture();

        // 例外がスローされないこと
        var result = await fixture.Service.DeleteAsync(99999);
        Assert.False(result);
    }

    // ========================================
    // ToggleComplete（完了状態トグル）テスト TS-030 〜 TS-033
    // ========================================

    /// <summary>
    /// TS-030: ToggleComplete - 未完了のタスクが完了に切り替わること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-030")]
    public async Task TS030_ToggleComplete_IncompleteToComplete()
    {
        using var fixture = new TestFixture();

        var created = await fixture.Service.CreateAsync(new CreateTodoDto
        {
            Title = "テストタスク"
        });
        Assert.False(created.IsCompleted);

        var toggled = await fixture.Service.ToggleCompleteAsync(created.Id);

        Assert.NotNull(toggled);
        Assert.True(toggled!.IsCompleted);
    }

    /// <summary>
    /// TS-031: ToggleComplete - 完了のタスクが未完了に切り替わること
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-031")]
    public async Task TS031_ToggleComplete_CompleteToIncomplete()
    {
        using var fixture = new TestFixture();

        var created = await fixture.Service.CreateAsync(new CreateTodoDto
        {
            Title = "テストタスク"
        });

        // 1回目: 未完了→完了
        await fixture.Service.ToggleCompleteAsync(created.Id);

        // 2回目: 完了→未完了
        var toggled = await fixture.Service.ToggleCompleteAsync(created.Id);

        Assert.NotNull(toggled);
        Assert.False(toggled!.IsCompleted);
    }

    /// <summary>
    /// TS-032: ToggleComplete - 完了状態の変更が他のフィールドに影響しないこと
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-032")]
    public async Task TS032_ToggleComplete_OtherFields_Unchanged()
    {
        using var fixture = new TestFixture();

        var dueDate = new DateTime(2025, 6, 15, 14, 30, 0);
        var created = await fixture.Service.CreateAsync(new CreateTodoDto
        {
            Title = "テストタスク",
            Description = "テスト説明",
            DueDate = dueDate,
            Priority = (int)Priority.High
        });

        // トグル前の値を記録
        var beforeToggle = await fixture.Service.GetByIdAsync(created.Id);

        // トグル実行
        var toggled = await fixture.Service.ToggleCompleteAsync(created.Id);

        Assert.NotNull(toggled);
        Assert.NotNull(beforeToggle);

        // IsCompleted以外のフィールドが不変であること
        Assert.Equal(beforeToggle!.Title, toggled!.Title);
        Assert.Equal(beforeToggle.Description, toggled.Description);
        Assert.Equal(beforeToggle.CreatedAt, toggled.CreatedAt);
        Assert.Equal(beforeToggle.DueDate, toggled.DueDate);
        Assert.Equal(beforeToggle.Priority, toggled.Priority);

        // IsCompletedのみ反転
        Assert.NotEqual(beforeToggle.IsCompleted, toggled.IsCompleted);
    }

    /// <summary>
    /// TS-033: ToggleComplete - 存在しないIDを指定した場合にエラーが発生しないこと
    /// </summary>
    [Fact]
    [Trait("Category", "DataAccess")]
    [Trait("TestId", "TS-033")]
    public async Task TS033_ToggleComplete_NonExistingId_NoException()
    {
        using var fixture = new TestFixture();

        // 例外がスローされないこと
        var result = await fixture.Service.ToggleCompleteAsync(99999);
        Assert.Null(result);
    }
}
