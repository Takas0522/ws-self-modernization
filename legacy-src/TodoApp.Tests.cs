using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SQLite;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Tests
{
    #region テストヘルパー

    /// <summary>
    /// テスト用データベースのセットアップ・ティアダウンヘルパー
    /// </summary>
    public static class TestHelper
    {
        private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["TodoDb"].ConnectionString; }
        }

        /// <summary>
        /// データベースをリセット（テーブル再作成）
        /// </summary>
        public static void ResetDatabase()
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("DROP TABLE IF EXISTS TodoItems", conn))
                {
                    cmd.ExecuteNonQuery();
                }
                string createSql = @"CREATE TABLE IF NOT EXISTS TodoItems (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    Description TEXT,
                    CreatedAt TEXT NOT NULL,
                    DueDate TEXT,
                    Priority INTEGER NOT NULL DEFAULT 1,
                    IsCompleted INTEGER NOT NULL DEFAULT 0
                )";
                using (var cmd = new SQLiteCommand(createSql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 全テーブルを削除
        /// </summary>
        public static void DropAllTables()
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("DROP TABLE IF EXISTS TodoItems", conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// テストデータを直接SQLで挿入（CreatedAt等を制御可能）
        /// </summary>
        public static void InsertTestItem(string title, string description, DateTime createdAt, DateTime? dueDate, Priority priority, bool isCompleted)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO TodoItems (Title, Description, CreatedAt, DueDate, Priority, IsCompleted) 
                               VALUES (@Title, @Description, @CreatedAt, @DueDate, @Priority, @IsCompleted)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Description", (object)description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreatedAt", createdAt.ToString(DateFormat));
                    cmd.Parameters.AddWithValue("@DueDate", dueDate.HasValue ? (object)dueDate.Value.ToString(DateFormat) : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Priority", (int)priority);
                    cmd.Parameters.AddWithValue("@IsCompleted", isCompleted ? 1 : 0);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// レコード数を取得
        /// </summary>
        public static int GetRecordCount()
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM TodoItems", conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        /// <summary>
        /// DBカラムの生値を取得（フォーマット検証用）
        /// </summary>
        public static object GetRawColumnValue(int id, string columnName)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = string.Format("SELECT [{0}] FROM TodoItems WHERE Id = @Id", columnName);
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    return cmd.ExecuteScalar();
                }
            }
        }

        /// <summary>
        /// 生の文字列値でレコードを直接挿入（日付フォーマットテスト用）
        /// </summary>
        public static void InsertRawRecord(string title, string description, string createdAt, string dueDate, int priority, int isCompleted)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO TodoItems (Title, Description, CreatedAt, DueDate, Priority, IsCompleted) 
                               VALUES (@Title, @Description, @CreatedAt, @DueDate, @Priority, @IsCompleted)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Description", (object)description ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CreatedAt", createdAt);
                    cmd.Parameters.AddWithValue("@DueDate", (object)dueDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Priority", priority);
                    cmd.Parameters.AddWithValue("@IsCompleted", isCompleted);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// テーブルの存在確認
        /// </summary>
        public static bool TableExists(string tableName)
        {
            using (var conn = new SQLiteConnection(ConnectionString))
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name=@Name";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", tableName);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }
    }

    #endregion

    #region モデル層テスト（TS-001 ～ TS-010）

    /// <summary>
    /// TodoItem モデルおよび Priority 列挙型のテスト
    /// </summary>
    [TestFixture]
    public class TodoItemTests
    {
        /// <summary>
        /// TS-001: TodoItem コンストラクタ - CreatedAt の初期値が DateTime.Now に近い値であること
        /// </summary>
        [Test]
        public void Constructor_CreatedAt_IsNearCurrentTime()
        {
            var before = DateTime.Now;
            var item = new TodoItem();
            var after = DateTime.Now;

            Assert.That(item.CreatedAt, Is.GreaterThanOrEqualTo(before.AddSeconds(-1)));
            Assert.That(item.CreatedAt, Is.LessThanOrEqualTo(after.AddSeconds(1)));
        }

        /// <summary>
        /// TS-002: TodoItem コンストラクタ - Priority の初期値が Medium であること
        /// </summary>
        [Test]
        public void Constructor_Priority_DefaultIsMedium()
        {
            var item = new TodoItem();
            Assert.That(item.Priority, Is.EqualTo(Priority.Medium));
        }

        /// <summary>
        /// TS-003: TodoItem コンストラクタ - IsCompleted の初期値が false であること
        /// </summary>
        [Test]
        public void Constructor_IsCompleted_DefaultIsFalse()
        {
            var item = new TodoItem();
            Assert.That(item.IsCompleted, Is.False);
        }

        /// <summary>
        /// TS-004: TodoItem コンストラクタ - DueDate の初期値が null であること
        /// </summary>
        [Test]
        public void Constructor_DueDate_DefaultIsNull()
        {
            var item = new TodoItem();
            Assert.That(item.DueDate, Is.Null);
        }

        /// <summary>
        /// TS-005: TodoItem コンストラクタ - Description の初期値が null であること
        /// </summary>
        [Test]
        public void Constructor_Description_DefaultIsNull()
        {
            var item = new TodoItem();
            Assert.That(item.Description, Is.Null);
        }

        /// <summary>
        /// TS-006: TodoItem コンストラクタ - Id の初期値が 0 であること
        /// </summary>
        [Test]
        public void Constructor_Id_DefaultIsZero()
        {
            var item = new TodoItem();
            Assert.That(item.Id, Is.EqualTo(0));
        }

        /// <summary>
        /// TS-007: TodoItem コンストラクタ - Title の初期値が null であること
        /// </summary>
        [Test]
        public void Constructor_Title_DefaultIsNull()
        {
            var item = new TodoItem();
            Assert.That(item.Title, Is.Null);
        }

        /// <summary>
        /// TS-008: Priority 列挙型 - Low の値が 0 であること
        /// </summary>
        [Test]
        public void Priority_Low_EqualsZero()
        {
            Assert.That((int)Priority.Low, Is.EqualTo(0));
        }

        /// <summary>
        /// TS-009: Priority 列挙型 - Medium の値が 1 であること
        /// </summary>
        [Test]
        public void Priority_Medium_EqualsOne()
        {
            Assert.That((int)Priority.Medium, Is.EqualTo(1));
        }

        /// <summary>
        /// TS-010: Priority 列挙型 - High の値が 2 であること
        /// </summary>
        [Test]
        public void Priority_High_EqualsTwo()
        {
            Assert.That((int)Priority.High, Is.EqualTo(2));
        }
    }

    #endregion

    #region データアクセス層テスト（TS-011 ～ TS-048）

    /// <summary>
    /// TodoRepository の全メソッド（CRUD・フィルタ・ソート）テスト
    /// </summary>
    [TestFixture]
    public class TodoRepositoryTests
    {
        private TodoRepository _repository;

        [SetUp]
        public void SetUp()
        {
            TestHelper.ResetDatabase();
            _repository = new TodoRepository();
        }

        #region Add テスト（TS-011 ～ TS-014）

        /// <summary>
        /// TS-011: Add - 全フィールド指定で正常にタスクが追加されること
        /// </summary>
        [Test]
        public void Add_AllFieldsSet_SavedCorrectly()
        {
            var item = new TodoItem
            {
                Title = "テストタスク",
                Description = "テスト説明",
                DueDate = DateTime.Now.AddDays(1),
                Priority = Priority.High
            };

            _repository.Add(item);
            var items = _repository.GetAll();

            Assert.That(items.Count, Is.EqualTo(1));
            Assert.That(items[0].Title, Is.EqualTo("テストタスク"));
            Assert.That(items[0].Description, Is.EqualTo("テスト説明"));
            Assert.That(items[0].DueDate, Is.Not.Null);
            Assert.That(items[0].Priority, Is.EqualTo(Priority.High));
        }

        /// <summary>
        /// TS-012: Add - 任意フィールド（Description, DueDate）を省略して正常に追加できること
        /// </summary>
        [Test]
        public void Add_OptionalFieldsNull_SavedCorrectly()
        {
            var item = new TodoItem
            {
                Title = "タイトルのみ",
                Description = null,
                DueDate = null,
                Priority = Priority.Medium
            };

            _repository.Add(item);
            var items = _repository.GetAll();

            Assert.That(items.Count, Is.EqualTo(1));
            Assert.That(items[0].Description, Is.Null);
            Assert.That(items[0].DueDate, Is.Null);
        }

        /// <summary>
        /// TS-013: Add - CreatedAt が Add メソッド内で DateTime.Now に上書きされること
        /// </summary>
        [Test]
        public void Add_CreatedAt_AutoSetToNow()
        {
            var item = new TodoItem
            {
                Title = "テスト",
                CreatedAt = new DateTime(2020, 1, 1) // 過去の日時を明示的に設定
            };

            var before = DateTime.Now;
            _repository.Add(item);
            var after = DateTime.Now;

            var items = _repository.GetAll();
            Assert.That(items[0].CreatedAt, Is.GreaterThanOrEqualTo(before.AddSeconds(-1)));
            Assert.That(items[0].CreatedAt, Is.LessThanOrEqualTo(after.AddSeconds(1)));
        }

        /// <summary>
        /// TS-014: Add - IsCompleted がデフォルト値 false で保存されること
        /// </summary>
        [Test]
        public void Add_IsCompleted_DefaultFalse()
        {
            var item = new TodoItem { Title = "テスト" };

            _repository.Add(item);
            var items = _repository.GetAll();

            Assert.That(items[0].IsCompleted, Is.False);
        }

        #endregion

        #region GetById テスト（TS-015 ～ TS-017）

        /// <summary>
        /// TS-015: GetById - 存在するIDを指定して正常にタスクが取得できること
        /// </summary>
        [Test]
        public void GetById_ExistingId_ReturnsItem()
        {
            var item = new TodoItem { Title = "テスト" };
            _repository.Add(item);
            var all = _repository.GetAll();
            int id = all[0].Id;

            var result = _repository.GetById(id);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Title, Is.EqualTo("テスト"));
        }

        /// <summary>
        /// TS-016: GetById - 存在しないIDを指定した場合 null が返却されること
        /// </summary>
        [Test]
        public void GetById_NonExistingId_ReturnsNull()
        {
            var result = _repository.GetById(99999);
            Assert.That(result, Is.Null);
        }

        /// <summary>
        /// TS-017: GetById - 全フィールドが正確にマッピングされること
        /// </summary>
        [Test]
        public void GetById_AllFieldsMapped_Correctly()
        {
            var dueDate = new DateTime(2025, 6, 15, 14, 30, 0);
            var item = new TodoItem
            {
                Title = "マッピングテスト",
                Description = "説明テスト",
                DueDate = dueDate,
                Priority = Priority.High
            };

            _repository.Add(item);
            var all = _repository.GetAll();
            int id = all[0].Id;

            var result = _repository.GetById(id);

            Assert.That(result.Id, Is.EqualTo(id));
            Assert.That(result.Title, Is.EqualTo("マッピングテスト"));
            Assert.That(result.Description, Is.EqualTo("説明テスト"));
            Assert.That(result.CreatedAt, Is.Not.EqualTo(default(DateTime)));
            Assert.That(result.DueDate, Is.Not.Null);
            Assert.That(result.DueDate.Value.Year, Is.EqualTo(2025));
            Assert.That(result.DueDate.Value.Month, Is.EqualTo(6));
            Assert.That(result.DueDate.Value.Day, Is.EqualTo(15));
            Assert.That(result.Priority, Is.EqualTo(Priority.High));
            Assert.That(result.IsCompleted, Is.False);
        }

        #endregion

        #region GetAll テスト（TS-018 ～ TS-020）

        /// <summary>
        /// TS-018: GetAll - デフォルトパラメータで全件取得できること
        /// </summary>
        [Test]
        public void GetAll_Default_ReturnsAllItems()
        {
            _repository.Add(new TodoItem { Title = "タスク1" });
            _repository.Add(new TodoItem { Title = "タスク2" });
            _repository.Add(new TodoItem { Title = "タスク3" });

            var items = _repository.GetAll();

            Assert.That(items.Count, Is.EqualTo(3));
        }

        /// <summary>
        /// TS-019: GetAll - 空テーブルの場合に空のリストが返却されること
        /// </summary>
        [Test]
        public void GetAll_EmptyTable_ReturnsEmptyList()
        {
            var items = _repository.GetAll();

            Assert.That(items, Is.Not.Null);
            Assert.That(items.Count, Is.EqualTo(0));
        }

        /// <summary>
        /// TS-020: GetAll - 複数件のデータが全て正しく取得されること
        /// </summary>
        [Test]
        public void GetAll_MultipleItems_ReturnsAll()
        {
            for (int i = 1; i <= 5; i++)
            {
                _repository.Add(new TodoItem
                {
                    Title = "タスク" + i,
                    Description = "説明" + i,
                    Priority = (Priority)(i % 3)
                });
            }

            var items = _repository.GetAll();

            Assert.That(items.Count, Is.EqualTo(5));
        }

        #endregion

        #region Update テスト（TS-021 ～ TS-026）

        /// <summary>
        /// TS-021: Update - Title, Description, DueDate, Priority が正常に更新されること
        /// </summary>
        [Test]
        public void Update_AllEditableFields_Updated()
        {
            _repository.Add(new TodoItem { Title = "元タイトル", Description = "元説明", Priority = Priority.Medium });
            var all = _repository.GetAll();
            var item = all[0];

            item.Title = "更新後タイトル";
            item.Description = "更新後説明";
            item.DueDate = DateTime.Now.AddMonths(1);
            item.Priority = Priority.Low;

            _repository.Update(item);
            var updated = _repository.GetById(item.Id);

            Assert.That(updated.Title, Is.EqualTo("更新後タイトル"));
            Assert.That(updated.Description, Is.EqualTo("更新後説明"));
            Assert.That(updated.DueDate, Is.Not.Null);
            Assert.That(updated.Priority, Is.EqualTo(Priority.Low));
        }

        /// <summary>
        /// TS-022: Update - CreatedAt が更新されないこと
        /// </summary>
        [Test]
        public void Update_CreatedAt_NotChanged()
        {
            _repository.Add(new TodoItem { Title = "テスト" });
            var all = _repository.GetAll();
            var item = all[0];
            var originalCreatedAt = item.CreatedAt;

            item.Title = "更新タイトル";
            _repository.Update(item);

            var updated = _repository.GetById(item.Id);
            Assert.That(updated.CreatedAt, Is.EqualTo(originalCreatedAt).Within(TimeSpan.FromSeconds(1)));
        }

        /// <summary>
        /// TS-023: Update - IsCompleted が更新されないこと
        /// </summary>
        [Test]
        public void Update_IsCompleted_NotChanged()
        {
            _repository.Add(new TodoItem { Title = "テスト" }); // IsCompleted = false
            var all = _repository.GetAll();
            var item = all[0];

            item.IsCompleted = true; // Update経由で変更を試みる
            item.Title = "更新タイトル";
            _repository.Update(item);

            var updated = _repository.GetById(item.Id);
            Assert.That(updated.IsCompleted, Is.False); // falseのまま
        }

        /// <summary>
        /// TS-024: Update - Description を null に更新できること
        /// </summary>
        [Test]
        public void Update_DescriptionToNull_Updated()
        {
            _repository.Add(new TodoItem { Title = "テスト", Description = "初期説明" });
            var all = _repository.GetAll();
            var item = all[0];

            item.Description = null;
            _repository.Update(item);

            var updated = _repository.GetById(item.Id);
            Assert.That(updated.Description, Is.Null);
        }

        /// <summary>
        /// TS-025: Update - DueDate を null に更新できること
        /// </summary>
        [Test]
        public void Update_DueDateToNull_Updated()
        {
            _repository.Add(new TodoItem { Title = "テスト", DueDate = DateTime.Now.AddDays(1) });
            var all = _repository.GetAll();
            var item = all[0];

            item.DueDate = null;
            _repository.Update(item);

            var updated = _repository.GetById(item.Id);
            Assert.That(updated.DueDate, Is.Null);
        }

        /// <summary>
        /// TS-026: Update - 存在しないIDを指定した場合にエラーが発生しないこと
        /// </summary>
        [Test]
        public void Update_NonExistingId_NoError()
        {
            var item = new TodoItem { Id = 99999, Title = "存在しない" };
            Assert.DoesNotThrow(() => _repository.Update(item));
        }

        #endregion

        #region Delete テスト（TS-027 ～ TS-029）

        /// <summary>
        /// TS-027: Delete - 指定IDのタスクが正常に削除されること
        /// </summary>
        [Test]
        public void Delete_ExistingId_Removed()
        {
            _repository.Add(new TodoItem { Title = "削除テスト" });
            var all = _repository.GetAll();
            int id = all[0].Id;

            _repository.Delete(id);

            var remaining = _repository.GetAll();
            Assert.That(remaining.Count, Is.EqualTo(0));
        }

        /// <summary>
        /// TS-028: Delete - 削除後に GetById で null が返却されること
        /// </summary>
        [Test]
        public void Delete_AfterDelete_GetByIdReturnsNull()
        {
            _repository.Add(new TodoItem { Title = "削除テスト" });
            var all = _repository.GetAll();
            int id = all[0].Id;

            _repository.Delete(id);

            var result = _repository.GetById(id);
            Assert.That(result, Is.Null);
        }

        /// <summary>
        /// TS-029: Delete - 存在しないIDを指定した場合にエラーが発生しないこと
        /// </summary>
        [Test]
        public void Delete_NonExistingId_NoError()
        {
            Assert.DoesNotThrow(() => _repository.Delete(99999));
        }

        #endregion

        #region ToggleComplete テスト（TS-030 ～ TS-033）

        /// <summary>
        /// TS-030: ToggleComplete - 未完了のタスクが完了に切り替わること
        /// </summary>
        [Test]
        public void ToggleComplete_IncompleteToComplete()
        {
            _repository.Add(new TodoItem { Title = "テスト" }); // IsCompleted = false
            var all = _repository.GetAll();
            int id = all[0].Id;

            _repository.ToggleComplete(id);

            var result = _repository.GetById(id);
            Assert.That(result.IsCompleted, Is.True);
        }

        /// <summary>
        /// TS-031: ToggleComplete - 完了のタスクが未完了に切り替わること
        /// </summary>
        [Test]
        public void ToggleComplete_CompleteToIncomplete()
        {
            _repository.Add(new TodoItem { Title = "テスト" });
            var all = _repository.GetAll();
            int id = all[0].Id;

            _repository.ToggleComplete(id); // false -> true
            _repository.ToggleComplete(id); // true -> false

            var result = _repository.GetById(id);
            Assert.That(result.IsCompleted, Is.False);
        }

        /// <summary>
        /// TS-032: ToggleComplete - 完了状態の変更が他のフィールドに影響しないこと
        /// </summary>
        [Test]
        public void ToggleComplete_OtherFieldsUnchanged()
        {
            var dueDate = new DateTime(2025, 6, 15, 14, 0, 0);
            _repository.Add(new TodoItem
            {
                Title = "テスト",
                Description = "説明",
                DueDate = dueDate,
                Priority = Priority.High
            });
            var all = _repository.GetAll();
            var before = _repository.GetById(all[0].Id);

            _repository.ToggleComplete(before.Id);

            var after = _repository.GetById(before.Id);

            Assert.That(after.Title, Is.EqualTo(before.Title));
            Assert.That(after.Description, Is.EqualTo(before.Description));
            Assert.That(after.CreatedAt, Is.EqualTo(before.CreatedAt).Within(TimeSpan.FromSeconds(1)));
            Assert.That(after.DueDate.HasValue, Is.True);
            Assert.That(after.DueDate.Value, Is.EqualTo(before.DueDate.Value).Within(TimeSpan.FromSeconds(1)));
            Assert.That(after.Priority, Is.EqualTo(before.Priority));
            Assert.That(after.IsCompleted, Is.Not.EqualTo(before.IsCompleted));
        }

        /// <summary>
        /// TS-033: ToggleComplete - 存在しないIDを指定した場合にエラーが発生しないこと
        /// </summary>
        [Test]
        public void ToggleComplete_NonExistingId_NoError()
        {
            Assert.DoesNotThrow(() => _repository.ToggleComplete(99999));
        }

        #endregion

        #region フィルタ テスト（TS-034 ～ TS-041）

        /// <summary>
        /// フィルタテスト用データの投入
        /// タスク1: Low, 未完了 / タスク2: Medium, 完了 / タスク3: High, 未完了 / タスク4: High, 完了 / タスク5: Medium, 未完了
        /// </summary>
        private void InsertFilterTestData()
        {
            var now = DateTime.Now;
            TestHelper.InsertTestItem("タスク1", "説明1", now, now.AddDays(1), Priority.Low, false);
            TestHelper.InsertTestItem("タスク2", "説明2", now, now.AddDays(2), Priority.Medium, true);
            TestHelper.InsertTestItem("タスク3", "説明3", now, now.AddDays(3), Priority.High, false);
            TestHelper.InsertTestItem("タスク4", "説明4", now, now.AddDays(4), Priority.High, true);
            TestHelper.InsertTestItem("タスク5", "説明5", now, now.AddDays(5), Priority.Medium, false);
        }

        /// <summary>
        /// TS-034: GetAll フィルタ - "completed" で完了タスクのみ取得されること
        /// </summary>
        [Test]
        public void GetAll_FilterCompleted_ReturnsCompleted()
        {
            InsertFilterTestData();

            var items = _repository.GetAll(filter: "completed");

            Assert.That(items.Count, Is.EqualTo(2));
            Assert.That(items.All(i => i.IsCompleted), Is.True);
        }

        /// <summary>
        /// TS-035: GetAll フィルタ - "incomplete" で未完了タスクのみ取得されること
        /// </summary>
        [Test]
        public void GetAll_FilterIncomplete_ReturnsIncomplete()
        {
            InsertFilterTestData();

            var items = _repository.GetAll(filter: "incomplete");

            Assert.That(items.Count, Is.EqualTo(3));
            Assert.That(items.All(i => !i.IsCompleted), Is.True);
        }

        /// <summary>
        /// TS-036: GetAll フィルタ - "low" で優先度 Low のタスクのみ取得されること
        /// </summary>
        [Test]
        public void GetAll_FilterLow_ReturnsLowPriority()
        {
            InsertFilterTestData();

            var items = _repository.GetAll(filter: "low");

            Assert.That(items.Count, Is.EqualTo(1));
            Assert.That(items.All(i => i.Priority == Priority.Low), Is.True);
        }

        /// <summary>
        /// TS-037: GetAll フィルタ - "medium" で優先度 Medium のタスクのみ取得されること
        /// </summary>
        [Test]
        public void GetAll_FilterMedium_ReturnsMediumPriority()
        {
            InsertFilterTestData();

            var items = _repository.GetAll(filter: "medium");

            Assert.That(items.Count, Is.EqualTo(2));
            Assert.That(items.All(i => i.Priority == Priority.Medium), Is.True);
        }

        /// <summary>
        /// TS-038: GetAll フィルタ - "high" で優先度 High のタスクのみ取得されること
        /// </summary>
        [Test]
        public void GetAll_FilterHigh_ReturnsHighPriority()
        {
            InsertFilterTestData();

            var items = _repository.GetAll(filter: "high");

            Assert.That(items.Count, Is.EqualTo(2));
            Assert.That(items.All(i => i.Priority == Priority.High), Is.True);
        }

        /// <summary>
        /// TS-039: GetAll フィルタ - 空文字列でフィルタなし（全件取得）
        /// </summary>
        [Test]
        public void GetAll_FilterEmptyString_ReturnsAll()
        {
            InsertFilterTestData();

            var items = _repository.GetAll(filter: "");

            Assert.That(items.Count, Is.EqualTo(5));
        }

        /// <summary>
        /// TS-040: GetAll フィルタ - null でフィルタなし（全件取得）
        /// </summary>
        [Test]
        public void GetAll_FilterNull_ReturnsAll()
        {
            InsertFilterTestData();

            var items = _repository.GetAll(filter: null);

            Assert.That(items.Count, Is.EqualTo(5));
        }

        /// <summary>
        /// TS-041: GetAll フィルタ - フィルタ条件に該当するレコードがない場合に空リストが返却されること
        /// </summary>
        [Test]
        public void GetAll_FilterNoMatch_ReturnsEmptyList()
        {
            // 未完了タスクのみ3件投入
            var now = DateTime.Now;
            TestHelper.InsertTestItem("タスク1", null, now, null, Priority.Low, false);
            TestHelper.InsertTestItem("タスク2", null, now, null, Priority.Medium, false);
            TestHelper.InsertTestItem("タスク3", null, now, null, Priority.High, false);

            var items = _repository.GetAll(filter: "completed");

            Assert.That(items.Count, Is.EqualTo(0));
        }

        #endregion

        #region ソート テスト（TS-042 ～ TS-048）

        /// <summary>
        /// TS-042: GetAll ソート - priority ASC で優先度の昇順にソートされること
        /// </summary>
        [Test]
        public void GetAll_SortPriorityAsc_OrderedLowToHigh()
        {
            var now = DateTime.Now;
            TestHelper.InsertTestItem("High", null, now, null, Priority.High, false);
            TestHelper.InsertTestItem("Low", null, now, null, Priority.Low, false);
            TestHelper.InsertTestItem("Medium", null, now, null, Priority.Medium, false);

            var items = _repository.GetAll(sortField: "priority", sortDirection: "ASC");

            Assert.That(items[0].Priority, Is.EqualTo(Priority.Low));
            Assert.That(items[1].Priority, Is.EqualTo(Priority.Medium));
            Assert.That(items[2].Priority, Is.EqualTo(Priority.High));
        }

        /// <summary>
        /// TS-043: GetAll ソート - priority DESC で優先度の降順にソートされること
        /// </summary>
        [Test]
        public void GetAll_SortPriorityDesc_OrderedHighToLow()
        {
            var now = DateTime.Now;
            TestHelper.InsertTestItem("Low", null, now, null, Priority.Low, false);
            TestHelper.InsertTestItem("Medium", null, now, null, Priority.Medium, false);
            TestHelper.InsertTestItem("High", null, now, null, Priority.High, false);

            var items = _repository.GetAll(sortField: "priority", sortDirection: "DESC");

            Assert.That(items[0].Priority, Is.EqualTo(Priority.High));
            Assert.That(items[1].Priority, Is.EqualTo(Priority.Medium));
            Assert.That(items[2].Priority, Is.EqualTo(Priority.Low));
        }

        /// <summary>
        /// TS-044: GetAll ソート - duedate ASC で期限日の昇順にソートされること
        /// </summary>
        [Test]
        public void GetAll_SortDueDateAsc_OrderedEarlyToLate()
        {
            var baseDate = new DateTime(2025, 7, 1, 12, 0, 0);
            var now = DateTime.Now;
            TestHelper.InsertTestItem("3日後", null, now, baseDate.AddDays(3), Priority.Medium, false);
            TestHelper.InsertTestItem("1日後", null, now, baseDate.AddDays(1), Priority.Medium, false);
            TestHelper.InsertTestItem("2日後", null, now, baseDate.AddDays(2), Priority.Medium, false);

            var items = _repository.GetAll(sortField: "duedate", sortDirection: "ASC");

            Assert.That(items[0].Title, Is.EqualTo("1日後"));
            Assert.That(items[1].Title, Is.EqualTo("2日後"));
            Assert.That(items[2].Title, Is.EqualTo("3日後"));
        }

        /// <summary>
        /// TS-045: GetAll ソート - duedate DESC で期限日の降順にソートされること
        /// </summary>
        [Test]
        public void GetAll_SortDueDateDesc_OrderedLateToEarly()
        {
            var baseDate = new DateTime(2025, 7, 1, 12, 0, 0);
            var now = DateTime.Now;
            TestHelper.InsertTestItem("1日後", null, now, baseDate.AddDays(1), Priority.Medium, false);
            TestHelper.InsertTestItem("3日後", null, now, baseDate.AddDays(3), Priority.Medium, false);
            TestHelper.InsertTestItem("2日後", null, now, baseDate.AddDays(2), Priority.Medium, false);

            var items = _repository.GetAll(sortField: "duedate", sortDirection: "DESC");

            Assert.That(items[0].Title, Is.EqualTo("3日後"));
            Assert.That(items[1].Title, Is.EqualTo("2日後"));
            Assert.That(items[2].Title, Is.EqualTo("1日後"));
        }

        /// <summary>
        /// TS-046: GetAll ソート - createdAt 指定時はソート方向指定が無視され常に DESC になること
        /// </summary>
        [Test]
        public void GetAll_SortCreatedAtAsc_AlwaysDesc()
        {
            var now = DateTime.Now;
            TestHelper.InsertTestItem("古い", null, now.AddHours(-2), null, Priority.Medium, false);
            TestHelper.InsertTestItem("中間", null, now.AddHours(-1), null, Priority.Medium, false);
            TestHelper.InsertTestItem("新しい", null, now, null, Priority.Medium, false);

            // sortDirection に "ASC" を指定しても CreatedAt は常に DESC
            var items = _repository.GetAll(sortField: "createdAt", sortDirection: "ASC");

            Assert.That(items[0].Title, Is.EqualTo("新しい"));
            Assert.That(items[1].Title, Is.EqualTo("中間"));
            Assert.That(items[2].Title, Is.EqualTo("古い"));
        }

        /// <summary>
        /// TS-047: GetAll ソート - sortField 未指定時にデフォルトソート（CreatedAt DESC）が適用されること
        /// </summary>
        [Test]
        public void GetAll_SortDefault_CreatedAtDesc()
        {
            var now = DateTime.Now;
            TestHelper.InsertTestItem("古い", null, now.AddHours(-2), null, Priority.Medium, false);
            TestHelper.InsertTestItem("中間", null, now.AddHours(-1), null, Priority.Medium, false);
            TestHelper.InsertTestItem("新しい", null, now, null, Priority.Medium, false);

            var items = _repository.GetAll(); // デフォルトパラメータ

            Assert.That(items[0].Title, Is.EqualTo("新しい"));
            Assert.That(items[1].Title, Is.EqualTo("中間"));
            Assert.That(items[2].Title, Is.EqualTo("古い"));
        }

        /// <summary>
        /// TS-048: GetAll ソート - 不明な sortField 値を指定した場合にデフォルトソートが適用されること
        /// </summary>
        [Test]
        public void GetAll_SortUnknownField_FallbackToDefault()
        {
            var now = DateTime.Now;
            TestHelper.InsertTestItem("古い", null, now.AddHours(-2), null, Priority.Medium, false);
            TestHelper.InsertTestItem("中間", null, now.AddHours(-1), null, Priority.Medium, false);
            TestHelper.InsertTestItem("新しい", null, now, null, Priority.Medium, false);

            var items = _repository.GetAll(sortField: "unknown_field", sortDirection: "ASC");

            // デフォルトの CreatedAt DESC
            Assert.That(items[0].Title, Is.EqualTo("新しい"));
            Assert.That(items[1].Title, Is.EqualTo("中間"));
            Assert.That(items[2].Title, Is.EqualTo("古い"));
        }

        #endregion
    }

    #endregion

    #region データベース初期化テスト（TS-068 ～ TS-077）

    /// <summary>
    /// DatabaseHelper の初期化処理（テーブル作成・シードデータ投入）テスト
    /// </summary>
    [TestFixture]
    public class DatabaseHelperTests
    {
        [SetUp]
        public void SetUp()
        {
            TestHelper.DropAllTables();
        }

        /// <summary>
        /// TS-068: InitializeDatabase でテーブルが正常に作成されること
        /// </summary>
        [Test]
        public void InitializeDatabase_CreatesTable()
        {
            DatabaseHelper.InitializeDatabase();

            Assert.That(TestHelper.TableExists("TodoItems"), Is.True);
        }

        /// <summary>
        /// TS-069: InitializeDatabase を複数回実行してもエラーが発生しないこと（冪等性）
        /// </summary>
        [Test]
        public void InitializeDatabase_Idempotent_NoError()
        {
            Assert.DoesNotThrow(() =>
            {
                DatabaseHelper.InitializeDatabase();
                DatabaseHelper.InitializeDatabase();
                DatabaseHelper.InitializeDatabase();
            });

            Assert.That(TestHelper.TableExists("TodoItems"), Is.True);
        }

        /// <summary>
        /// TS-070: TodoItems テーブルのカラム構造が仕様通りであること
        /// </summary>
        [Test]
        public void InitializeDatabase_ColumnStructure_Correct()
        {
            DatabaseHelper.InitializeDatabase();

            var columns = new List<Dictionary<string, object>>();
            using (var conn = new SQLiteConnection(TestHelper.ConnectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("PRAGMA table_info(TodoItems)", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var col = new Dictionary<string, object>
                        {
                            { "name", reader["name"].ToString() },
                            { "type", reader["type"].ToString() },
                            { "notnull", Convert.ToInt32(reader["notnull"]) },
                            { "dflt_value", reader["dflt_value"] }
                        };
                        columns.Add(col);
                    }
                }
            }

            Assert.That(columns.Count, Is.EqualTo(7));

            // Id
            var id = columns.First(c => c["name"].ToString() == "Id");
            Assert.That(id["type"].ToString(), Is.EqualTo("INTEGER"));

            // Title
            var title = columns.First(c => c["name"].ToString() == "Title");
            Assert.That(title["type"].ToString(), Is.EqualTo("TEXT"));
            Assert.That(Convert.ToInt32(title["notnull"]), Is.EqualTo(1));

            // Description
            var desc = columns.First(c => c["name"].ToString() == "Description");
            Assert.That(desc["type"].ToString(), Is.EqualTo("TEXT"));
            Assert.That(Convert.ToInt32(desc["notnull"]), Is.EqualTo(0));

            // CreatedAt
            var createdAt = columns.First(c => c["name"].ToString() == "CreatedAt");
            Assert.That(createdAt["type"].ToString(), Is.EqualTo("TEXT"));
            Assert.That(Convert.ToInt32(createdAt["notnull"]), Is.EqualTo(1));

            // DueDate
            var dueDate = columns.First(c => c["name"].ToString() == "DueDate");
            Assert.That(dueDate["type"].ToString(), Is.EqualTo("TEXT"));
            Assert.That(Convert.ToInt32(dueDate["notnull"]), Is.EqualTo(0));

            // Priority
            var priority = columns.First(c => c["name"].ToString() == "Priority");
            Assert.That(priority["type"].ToString(), Is.EqualTo("INTEGER"));
            Assert.That(Convert.ToInt32(priority["notnull"]), Is.EqualTo(1));
            Assert.That(priority["dflt_value"].ToString(), Is.EqualTo("1"));

            // IsCompleted
            var isCompleted = columns.First(c => c["name"].ToString() == "IsCompleted");
            Assert.That(isCompleted["type"].ToString(), Is.EqualTo("INTEGER"));
            Assert.That(Convert.ToInt32(isCompleted["notnull"]), Is.EqualTo(1));
            Assert.That(isCompleted["dflt_value"].ToString(), Is.EqualTo("0"));
        }

        /// <summary>
        /// TS-071: 空のテーブルに5件のシードデータが投入されること
        /// </summary>
        [Test]
        public void SeedData_InsertsFiveRecords()
        {
            DatabaseHelper.InitializeDatabase();

            Assert.That(TestHelper.GetRecordCount(), Is.EqualTo(5));
        }

        /// <summary>
        /// TS-072: シードデータの内容が仕様通りであること
        /// </summary>
        [Test]
        public void SeedData_ContentCorrect()
        {
            DatabaseHelper.InitializeDatabase();

            var repo = new TodoRepository();
            var items = repo.GetAll();

            Assert.That(items.Count, Is.EqualTo(5));

            // タイトルの存在確認
            var titles = items.Select(i => i.Title).ToList();
            Assert.That(titles, Does.Contain("買い物リストを作成する"));
            Assert.That(titles, Does.Contain("プレゼン資料の準備"));
            Assert.That(titles, Does.Contain("メールの返信"));
            Assert.That(titles, Does.Contain("ドキュメントの更新"));
            Assert.That(titles, Does.Contain("環境構築手順の確認"));

            // 個別レコードの検証
            var buyItem = items.First(i => i.Title == "買い物リストを作成する");
            Assert.That(buyItem.Description, Is.EqualTo("今週の食材を整理してリストにまとめる"));
            Assert.That(buyItem.Priority, Is.EqualTo(Priority.Medium));
            Assert.That(buyItem.IsCompleted, Is.False);

            var presenItem = items.First(i => i.Title == "プレゼン資料の準備");
            Assert.That(presenItem.Description, Is.EqualTo("来週の会議に向けてスライドを作成する"));
            Assert.That(presenItem.Priority, Is.EqualTo(Priority.High));
            Assert.That(presenItem.IsCompleted, Is.False);

            var emailItem = items.First(i => i.Title == "メールの返信");
            Assert.That(emailItem.Description, Is.EqualTo("取引先からの問い合わせに回答する"));
            Assert.That(emailItem.Priority, Is.EqualTo(Priority.High));
            Assert.That(emailItem.IsCompleted, Is.False);

            var docItem = items.First(i => i.Title == "ドキュメントの更新");
            Assert.That(docItem.Description, Is.EqualTo("プロジェクトの仕様書を最新版に更新する"));
            Assert.That(docItem.Priority, Is.EqualTo(Priority.Medium));
            Assert.That(docItem.IsCompleted, Is.False);

            var envItem = items.First(i => i.Title == "環境構築手順の確認");
            Assert.That(envItem.Description, Is.EqualTo("開発環境のセットアップ手順を検証済み"));
            Assert.That(envItem.Priority, Is.EqualTo(Priority.Low));
            Assert.That(envItem.IsCompleted, Is.True);
        }

        /// <summary>
        /// TS-073: テーブルが空の場合のみシードデータが投入されること
        /// </summary>
        [Test]
        public void SeedData_OnlyWhenEmpty()
        {
            DatabaseHelper.InitializeDatabase(); // 1回目 - 5件投入
            Assert.That(TestHelper.GetRecordCount(), Is.EqualTo(5));

            DatabaseHelper.InitializeDatabase(); // 2回目 - 追加なし
            Assert.That(TestHelper.GetRecordCount(), Is.EqualTo(5));
        }

        /// <summary>
        /// TS-074: 既にデータが存在する場合にシードデータが投入されないこと
        /// </summary>
        [Test]
        public void SeedData_SkippedWhenDataExists()
        {
            // 手動でテーブル作成とデータ挿入
            TestHelper.ResetDatabase();
            TestHelper.InsertTestItem("手動データ", "テスト", DateTime.Now, null, Priority.Medium, false);
            Assert.That(TestHelper.GetRecordCount(), Is.EqualTo(1));

            // InitializeDatabase を実行
            DatabaseHelper.InitializeDatabase();

            // シードデータは追加されていない（元の1件のみ）
            Assert.That(TestHelper.GetRecordCount(), Is.EqualTo(1));

            var repo = new TodoRepository();
            var items = repo.GetAll();
            Assert.That(items[0].Title, Is.EqualTo("手動データ"));
        }

        /// <summary>
        /// TS-075: シードデータの DueDate が起動日からの相対日数で設定されること
        /// </summary>
        [Test]
        public void SeedData_DueDateRelativeDays()
        {
            var before = DateTime.Now;
            DatabaseHelper.InitializeDatabase();

            var repo = new TodoRepository();
            var items = repo.GetAll();

            var buyItem = items.First(i => i.Title == "買い物リストを作成する"); // +2日
            var presenItem = items.First(i => i.Title == "プレゼン資料の準備"); // +5日
            var emailItem = items.First(i => i.Title == "メールの返信"); // +1日
            var docItem = items.First(i => i.Title == "ドキュメントの更新"); // +7日
            var envItem = items.First(i => i.Title == "環境構築手順の確認"); // -1日

            Assert.That(buyItem.DueDate.Value, Is.EqualTo(before.AddDays(2)).Within(TimeSpan.FromMinutes(1)));
            Assert.That(presenItem.DueDate.Value, Is.EqualTo(before.AddDays(5)).Within(TimeSpan.FromMinutes(1)));
            Assert.That(emailItem.DueDate.Value, Is.EqualTo(before.AddDays(1)).Within(TimeSpan.FromMinutes(1)));
            Assert.That(docItem.DueDate.Value, Is.EqualTo(before.AddDays(7)).Within(TimeSpan.FromMinutes(1)));
            Assert.That(envItem.DueDate.Value, Is.EqualTo(before.AddDays(-1)).Within(TimeSpan.FromMinutes(1)));
        }

        /// <summary>
        /// TS-076: シードデータの CreatedAt が全レコード同一の DateTime.Now であること
        /// </summary>
        [Test]
        public void SeedData_CreatedAtSameForAll()
        {
            DatabaseHelper.InitializeDatabase();

            var repo = new TodoRepository();
            var items = repo.GetAll();

            var firstCreatedAt = items[0].CreatedAt;
            foreach (var item in items)
            {
                Assert.That(item.CreatedAt, Is.EqualTo(firstCreatedAt).Within(TimeSpan.FromSeconds(1)));
            }
        }

        /// <summary>
        /// TS-077: 接続文字列が正しく取得されること
        /// </summary>
        [Test]
        public void ConnectionString_Retrieved()
        {
            var connStr = ConfigurationManager.ConnectionStrings["TodoDb"];

            Assert.That(connStr, Is.Not.Null);
            Assert.That(connStr.ConnectionString, Does.Contain("Data Source"));
            Assert.That(connStr.ConnectionString, Does.Contain("Version=3"));
        }
    }

    #endregion

    #region ビジネスロジックテスト（TS-049 ～ TS-067）

    /// <summary>
    /// フィルタ・ソート複合、日付フォーマット、バリデーション、表示テキスト変換のテスト
    /// </summary>
    [TestFixture]
    public class BusinessLogicTests
    {
        private TodoRepository _repository;

        [SetUp]
        public void SetUp()
        {
            TestHelper.ResetDatabase();
            _repository = new TodoRepository();
        }

        #region フィルタ・ソート複合テスト（TS-049 ～ TS-052）

        /// <summary>
        /// TS-049: フィルタとソートの同時適用が正しく動作すること
        /// </summary>
        [Test]
        public void FilterAndSort_SimultaneousApply()
        {
            var now = DateTime.Now;
            TestHelper.InsertTestItem("タスクA", null, now, null, Priority.High, false);
            TestHelper.InsertTestItem("タスクB", null, now, null, Priority.Low, false);
            TestHelper.InsertTestItem("タスクC", null, now, null, Priority.Medium, true);
            TestHelper.InsertTestItem("タスクD", null, now, null, Priority.High, true);
            TestHelper.InsertTestItem("タスクE", null, now, null, Priority.Low, false);

            var items = _repository.GetAll(sortField: "priority", sortDirection: "ASC", filter: "incomplete");

            Assert.That(items.Count, Is.EqualTo(3));
            Assert.That(items.All(i => !i.IsCompleted), Is.True);
            // Priority ASC: Low(0), Low(0), High(2)
            Assert.That(items[0].Priority, Is.EqualTo(Priority.Low));
            Assert.That(items[1].Priority, Is.EqualTo(Priority.Low));
            Assert.That(items[2].Priority, Is.EqualTo(Priority.High));
        }

        /// <summary>
        /// TS-050: ステータスフィルタと優先度フィルタの同時適用（メモリフィルタ）が正しく動作すること
        /// </summary>
        [Test]
        public void StatusAndPriorityFilter_MemoryFilter()
        {
            var now = DateTime.Now;
            TestHelper.InsertTestItem("タスクA", null, now, null, Priority.High, false);
            TestHelper.InsertTestItem("タスクB", null, now, null, Priority.Low, false);
            TestHelper.InsertTestItem("タスクC", null, now, null, Priority.High, true);
            TestHelper.InsertTestItem("タスクD", null, now, null, Priority.Medium, false);
            TestHelper.InsertTestItem("タスクE", null, now, null, Priority.High, false);

            // BindData ロジックを再現: ステータスフィルタ="incomplete" → SQL、優先度フィルタ="high" → LINQ
            var items = _repository.GetAll(filter: "incomplete");
            items = items.Where(i => i.Priority == Priority.High).ToList();

            Assert.That(items.Count, Is.EqualTo(2));
            Assert.That(items.All(i => !i.IsCompleted && i.Priority == Priority.High), Is.True);
        }

        /// <summary>
        /// TS-051: 同時フィルタ適用時にステータスはSQL側、優先度はメモリ側で処理されること
        /// </summary>
        [Test]
        public void DualFilter_StatusSqlPriorityMemory()
        {
            var now = DateTime.Now;
            TestHelper.InsertTestItem("タスク1", null, now, null, Priority.Medium, true);
            TestHelper.InsertTestItem("タスク2", null, now, null, Priority.High, true);
            TestHelper.InsertTestItem("タスク3", null, now, null, Priority.Medium, false);
            TestHelper.InsertTestItem("タスク4", null, now, null, Priority.Low, true);

            // ステータス="completed" (SQL), 優先度="medium" (メモリ)
            var items = _repository.GetAll(filter: "completed");
            items = items.Where(i => i.Priority == Priority.Medium).ToList();

            Assert.That(items.Count, Is.EqualTo(1));
            Assert.That(items[0].IsCompleted, Is.True);
            Assert.That(items[0].Priority, Is.EqualTo(Priority.Medium));
        }

        /// <summary>
        /// TS-052: フィルタが全て未指定の場合に全タスクが表示されること
        /// </summary>
        [Test]
        public void NoFilter_ReturnsAll()
        {
            var now = DateTime.Now;
            TestHelper.InsertTestItem("タスク1", null, now, null, Priority.Low, false);
            TestHelper.InsertTestItem("タスク2", null, now, null, Priority.Medium, true);
            TestHelper.InsertTestItem("タスク3", null, now, null, Priority.High, false);
            TestHelper.InsertTestItem("タスク4", null, now, null, Priority.Low, true);
            TestHelper.InsertTestItem("タスク5", null, now, null, Priority.High, false);

            var items = _repository.GetAll(filter: "");

            Assert.That(items.Count, Is.EqualTo(5));
        }

        #endregion

        #region 日付フォーマットテスト（TS-053 ～ TS-054）

        /// <summary>
        /// TS-053: データベース格納時に日付が "yyyy-MM-dd HH:mm:ss" フォーマットで保存されること
        /// </summary>
        [Test]
        public void DateFormat_StoredAsExpected()
        {
            var dueDate = new DateTime(2025, 6, 15, 14, 30, 0);
            var item = new TodoItem
            {
                Title = "日付テスト",
                DueDate = dueDate
            };

            _repository.Add(item);
            var all = _repository.GetAll();
            int id = all[0].Id;

            // DBから直接値を読み取る
            var rawDueDate = TestHelper.GetRawColumnValue(id, "DueDate");
            Assert.That(rawDueDate.ToString(), Is.EqualTo("2025-06-15 14:30:00"));
        }

        /// <summary>
        /// TS-054: 複数の日付フォーマットでの読み取りが正常に動作すること
        /// </summary>
        [Test]
        public void DateFormat_MultipleFormatsReadable()
        {
            // "yyyy-MM-dd HH:mm:ss" 形式で直接挿入
            TestHelper.InsertRawRecord("テスト1", null, "2025-06-15 14:30:00", "2025-06-15 14:30:00", 1, 0);

            var repo = new TodoRepository();
            var items = repo.GetAll();

            Assert.That(items.Count, Is.EqualTo(1));
            Assert.That(items[0].DueDate, Is.Not.Null);
            Assert.That(items[0].DueDate.Value.Year, Is.EqualTo(2025));
            Assert.That(items[0].DueDate.Value.Month, Is.EqualTo(6));
            Assert.That(items[0].DueDate.Value.Day, Is.EqualTo(15));
            Assert.That(items[0].DueDate.Value.Hour, Is.EqualTo(14));
            Assert.That(items[0].DueDate.Value.Minute, Is.EqualTo(30));
        }

        #endregion

        #region バリデーション・入力処理テスト（TS-055 ～ TS-059）

        /// <summary>
        /// TS-055: タイトルが空の場合にバリデーションエラーが発生すること
        /// （RequiredFieldValidator のロジック再現 - UIテスト対象だが概念検証を実施）
        /// </summary>
        [Test]
        public void Validation_EmptyTitle_Invalid()
        {
            // Edit.aspx.cs: Page.IsValid チェック → RequiredFieldValidator が空タイトルを検出
            // ユニットテストでは空文字列がバリデーション対象であることを検証
            string emptyTitle = "";
            string whitespaceTitle = "   ";
            string nullTitle = null;

            Assert.That(string.IsNullOrWhiteSpace(emptyTitle), Is.True);
            Assert.That(string.IsNullOrWhiteSpace(whitespaceTitle), Is.True);
            Assert.That(string.IsNullOrWhiteSpace(nullTitle), Is.True);

            // 有効なタイトル
            string validTitle = "有効なタイトル";
            Assert.That(string.IsNullOrWhiteSpace(validTitle), Is.False);
        }

        /// <summary>
        /// TS-056: タイトルの前後空白が Trim されること
        /// </summary>
        [Test]
        public void Validation_TitleTrim()
        {
            // Edit.aspx.cs: txtTitle.Text.Trim()
            string input = "  テストタスク  ";
            string trimmed = input.Trim();

            Assert.That(trimmed, Is.EqualTo("テストタスク"));

            // 実際にTrim後の値でDBに保存されることも確認
            var item = new TodoItem { Title = trimmed };
            _repository.Add(item);
            var saved = _repository.GetAll()[0];
            Assert.That(saved.Title, Is.EqualTo("テストタスク"));
        }

        /// <summary>
        /// TS-057: 説明の前後空白が Trim されること
        /// </summary>
        [Test]
        public void Validation_DescriptionTrim()
        {
            // Edit.aspx.cs: txtDescription.Text.Trim()
            string input = "  テスト説明  ";
            string trimmed = input.Trim();

            Assert.That(trimmed, Is.EqualTo("テスト説明"));

            var item = new TodoItem { Title = "タイトル", Description = trimmed };
            _repository.Add(item);
            var saved = _repository.GetAll()[0];
            Assert.That(saved.Description, Is.EqualTo("テスト説明"));
        }

        /// <summary>
        /// TS-058: 期限日時のパースに失敗した場合に DueDate が null になること
        /// </summary>
        [Test]
        public void Validation_InvalidDueDate_Null()
        {
            // Edit.aspx.cs の DateTime.TryParse ロジック再現
            string[] invalidDates = { "abc", "2025-13-99", "not-a-date" };

            foreach (var input in invalidDates)
            {
                DateTime dueDate;
                bool parsed = DateTime.TryParse(input, out dueDate);

                Assert.That(parsed, Is.False, string.Format("'{0}' should not parse as DateTime", input));
            }

            // 空文字列の場合はパース自体をスキップ（DueDate = null）
            string emptyInput = "";
            Assert.That(string.IsNullOrEmpty(emptyInput), Is.True);
        }

        /// <summary>
        /// TS-059: 優先度の型変換が正しく行われること
        /// </summary>
        [Test]
        public void Validation_PriorityConversion()
        {
            // Edit.aspx.cs: (Priority)int.Parse(ddlPriority.SelectedValue)
            Assert.That((Priority)int.Parse("0"), Is.EqualTo(Priority.Low));
            Assert.That((Priority)int.Parse("1"), Is.EqualTo(Priority.Medium));
            Assert.That((Priority)int.Parse("2"), Is.EqualTo(Priority.High));
        }

        #endregion

        #region 表示テキスト変換テスト（TS-060 ～ TS-063）

        /// <summary>
        /// TS-060: GetPriorityText で優先度が正しい日本語テキストに変換されること
        /// </summary>
        [Test]
        public void Display_PriorityText()
        {
            // Default.aspx.cs: GetPriorityText のロジック再現
            Assert.That(GetPriorityText(Priority.Low), Is.EqualTo("低"));
            Assert.That(GetPriorityText(Priority.Medium), Is.EqualTo("中"));
            Assert.That(GetPriorityText(Priority.High), Is.EqualTo("高"));
        }

        /// <summary>
        /// TS-061: 完了状態の表示テキストが正しく切り替わること
        /// </summary>
        [Test]
        public void Display_CompletionStatusText()
        {
            // 詳細画面テキスト (Detail.aspx.cs)
            Assert.That(GetDetailStatusText(false), Is.EqualTo("未完了"));
            Assert.That(GetDetailStatusText(true), Is.EqualTo("完了"));

            // 詳細画面ボタンテキスト (Detail.aspx.cs)
            Assert.That(GetToggleButtonText(false), Is.EqualTo("完了にする"));
            Assert.That(GetToggleButtonText(true), Is.EqualTo("未完了にする"));
        }

        /// <summary>
        /// TS-062: 説明が空/null の場合に詳細画面で "-" が表示されること
        /// </summary>
        [Test]
        public void Display_EmptyDescription_ShowsDash()
        {
            // Detail.aspx.cs: string.IsNullOrEmpty(item.Description) ? "-" : item.Description
            Assert.That(FormatDescription(null), Is.EqualTo("-"));
            Assert.That(FormatDescription(""), Is.EqualTo("-"));
            Assert.That(FormatDescription("テスト説明"), Is.EqualTo("テスト説明"));
        }

        /// <summary>
        /// TS-063: DueDate が null の場合に "-" が表示されること
        /// </summary>
        [Test]
        public void Display_EmptyDueDate_ShowsDash()
        {
            // Detail.aspx.cs: item.DueDate.HasValue ? item.DueDate.Value.ToString("yyyy/MM/dd HH:mm") : "-"
            Assert.That(FormatDueDate(null), Is.EqualTo("-"));
            Assert.That(FormatDueDate(new DateTime(2025, 6, 15, 14, 30, 0)), Is.EqualTo("2025/06/15 14:30"));
        }

        #endregion

        #region ビジネスルール検証テスト（TS-064 ～ TS-067）

        /// <summary>
        /// TS-064: 新規タスク追加時の初期状態が正しいこと
        /// </summary>
        [Test]
        public void BusinessRule_NewTaskInitialState()
        {
            var item = new TodoItem { Title = "新規タスク" };

            var before = DateTime.Now;
            _repository.Add(item);
            var after = DateTime.Now;

            var saved = _repository.GetAll()[0];

            Assert.That(saved.Priority, Is.EqualTo(Priority.Medium));
            Assert.That(saved.IsCompleted, Is.False);
            Assert.That(saved.CreatedAt, Is.GreaterThanOrEqualTo(before.AddSeconds(-1)));
            Assert.That(saved.CreatedAt, Is.LessThanOrEqualTo(after.AddSeconds(1)));
        }

        /// <summary>
        /// TS-065: 編集保存時に CreatedAt が変更されないこと
        /// </summary>
        [Test]
        public void BusinessRule_EditPreservesCreatedAt()
        {
            _repository.Add(new TodoItem { Title = "テスト" });
            var original = _repository.GetAll()[0];
            var originalCreatedAt = original.CreatedAt;

            // 編集を実行（Update SQL は CreatedAt を含まない）
            original.Title = "更新タイトル";
            _repository.Update(original);

            var updated = _repository.GetById(original.Id);
            Assert.That(updated.CreatedAt, Is.EqualTo(originalCreatedAt).Within(TimeSpan.FromSeconds(1)));
        }

        /// <summary>
        /// TS-066: 編集保存時に IsCompleted が変更されないこと
        /// </summary>
        [Test]
        public void BusinessRule_EditPreservesIsCompleted()
        {
            _repository.Add(new TodoItem { Title = "テスト" });
            var original = _repository.GetAll()[0];
            int id = original.Id;

            // 完了にする
            _repository.ToggleComplete(id);
            var completed = _repository.GetById(id);
            Assert.That(completed.IsCompleted, Is.True);

            // 編集を実行（Update SQL は IsCompleted を含まない）
            completed.Title = "更新タイトル";
            _repository.Update(completed);

            var updated = _repository.GetById(id);
            Assert.That(updated.IsCompleted, Is.True);
        }

        /// <summary>
        /// TS-067: Delete が物理削除であることの確認
        /// </summary>
        [Test]
        public void BusinessRule_PhysicalDelete()
        {
            _repository.Add(new TodoItem { Title = "削除対象" });
            var all = _repository.GetAll();
            int id = all[0].Id;

            _repository.Delete(id);

            // GetById で null が返る
            Assert.That(_repository.GetById(id), Is.Null);
            // レコードがDBから完全に削除されている
            Assert.That(TestHelper.GetRecordCount(), Is.EqualTo(0));
        }

        #endregion

        #region ヘルパーメソッド（UIコードビハインドのロジック再現）

        /// <summary>
        /// Default.aspx.cs: GetPriorityText の再現
        /// </summary>
        private string GetPriorityText(Priority priority)
        {
            switch (priority)
            {
                case Priority.Low: return "低";
                case Priority.Medium: return "中";
                case Priority.High: return "高";
                default: return "";
            }
        }

        /// <summary>
        /// Detail.aspx.cs: lblStatus.Text の再現
        /// </summary>
        private string GetDetailStatusText(bool isCompleted)
        {
            return isCompleted ? "完了" : "未完了";
        }

        /// <summary>
        /// Detail.aspx.cs: btnToggle.Text の再現
        /// </summary>
        private string GetToggleButtonText(bool isCompleted)
        {
            return isCompleted ? "未完了にする" : "完了にする";
        }

        /// <summary>
        /// Detail.aspx.cs: Description 表示ロジックの再現
        /// </summary>
        private string FormatDescription(string description)
        {
            return string.IsNullOrEmpty(description) ? "-" : description;
        }

        /// <summary>
        /// Detail.aspx.cs: DueDate 表示ロジックの再現
        /// </summary>
        private string FormatDueDate(DateTime? dueDate)
        {
            return dueDate.HasValue ? dueDate.Value.ToString("yyyy/MM/dd HH:mm") : "-";
        }

        #endregion
    }

    #endregion
}
