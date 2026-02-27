# モダンコード ユニットテスト結果レポート

> **実行日時**: 2026-02-26  
> **対象**: TodoApp.Api (ASP.NET Core Web API / .NET 8) + React Frontend  
> **テストフレームワーク**: xUnit 2.6.6  
> **テストプロジェクト**: `src/TodoApp.Api.Tests.csproj`  
> **テストDB**: SQLite InMemory（各テスト独立）

---

## サマリー

| 項目 | 値 |
|------|-----|
| **総テスト数** | 77 |
| **成功** | 77 ✅ |
| **失敗** | 0 |
| **スキップ** | 0 |
| **合格率** | 100% |
| **実行時間** | 約 1.4 秒 |

```mermaid
pie title テスト結果
    "成功 (77)" : 77
```

---

## カテゴリ別結果

```mermaid
graph LR
    A["全77件 ✅"] --> B["モデル層<br/>10件 ✅"]
    A --> C["サービス層 CRUD<br/>23件 ✅"]
    A --> D["フィルタ・ソート<br/>15件 ✅"]
    A --> E["ビジネスロジック<br/>19件 ✅"]
    A --> F["DB初期化<br/>10件 ✅"]
```

| カテゴリ | テスト数 | 成功 | 失敗 | シナリオID |
|---------|---------|------|------|-----------|
| モデル層 (ModelTests) | 10 | 10 ✅ | 0 | TS-001〜TS-010 |
| サービス層 CRUD (ServiceCrudTests) | 23 | 23 ✅ | 0 | TS-011〜TS-033 |
| フィルタ・ソート (ServiceFilterSortTests) | 15 | 15 ✅ | 0 | TS-034〜TS-048 |
| ビジネスロジック (BusinessLogicTests) | 19 | 19 ✅ | 0 | TS-049〜TS-067 |
| DB初期化 (DatabaseSeederTests) | 10 | 10 ✅ | 0 | TS-068〜TS-077 |

---

## テスト詳細

### モデル層テスト (10件)

| # | テストメソッド | 結果 | 検証内容 |
|---|--------------|------|---------|
| 1 | TS001_TodoItem_CreatedAt_DefaultIsCloseToNow | ✅ | 生成時のCreatedAtが現在時刻付近 |
| 2 | TS002_TodoItem_Priority_DefaultIsMedium | ✅ | デフォルト優先度がMedium |
| 3 | TS003_TodoItem_IsCompleted_DefaultIsFalse | ✅ | デフォルト完了状態がfalse |
| 4 | TS004_TodoItem_DueDate_DefaultIsNull | ✅ | デフォルト期限がnull |
| 5 | TS005_TodoItem_Description_DefaultIsNull | ✅ | デフォルト説明がnull |
| 6 | TS006_TodoItem_Id_DefaultIsZero | ✅ | デフォルトIDが0 |
| 7 | TS007_TodoItem_Title_DefaultIsEmpty | ✅ | デフォルトタイトルが空文字列 |
| 8 | TS008_Priority_Low_Equals0 | ✅ | Priority.Low = 0 |
| 9 | TS009_Priority_Medium_Equals1 | ✅ | Priority.Medium = 1 |
| 10 | TS010_Priority_High_Equals2 | ✅ | Priority.High = 2 |

### サービス層 CRUD テスト (23件)

| # | テストメソッド | 結果 | 検証内容 |
|---|--------------|------|---------|
| 1 | TS011_Create_AllFields_SuccessfullyAdded | ✅ | 全フィールド保存 |
| 2 | TS012_Create_OptionalFieldsNull_SuccessfullyAdded | ✅ | NULL許容フィールド省略 |
| 3 | TS013_Create_CreatedAt_AutoSetToNow | ✅ | CreatedAt自動設定 |
| 4 | TS014_Create_IsCompleted_DefaultFalse | ✅ | IsCompletedデフォルト |
| 5 | TS015_GetById_ExistingId_ReturnsItem | ✅ | 正常取得 |
| 6 | TS016_GetById_NonExistingId_ReturnsNull | ✅ | 存在しないID→null |
| 7 | TS017_GetById_AllFieldsMapped | ✅ | 全フィールドマッピング |
| 8 | TS018_GetAll_DefaultReturnsAll | ✅ | デフォルト全件取得 |
| 9 | TS019_GetAll_EmptyTable_ReturnsEmptyList | ✅ | 空テーブル→空リスト |
| 10 | TS020_GetAll_MultipleItems_AllReturned | ✅ | 複数件取得 |
| 11 | TS021_Update_NormalUpdate_FieldsChanged | ✅ | 正常更新 |
| 12 | TS022_Update_CreatedAt_NotChanged | ✅ | CreatedAt非更新 (BR-07) |
| 13 | TS023_Update_IsCompleted_NotChanged | ✅ | IsCompleted非更新 (BR-08) |
| 14 | TS024_Update_Description_ToNull | ✅ | Description→null |
| 15 | TS025_Update_DueDate_ToNull | ✅ | DueDate→null |
| 16 | TS026_Update_NonExistingId_ReturnsNull | ✅ | 存在しないID→null返却 |
| 17 | TS027_Delete_ExistingId_Removed | ✅ | 正常削除 |
| 18 | TS028_Delete_ThenGetById_ReturnsNull | ✅ | 削除後GetById→null |
| 19 | TS029_Delete_NonExistingId_NoException | ✅ | 存在しないID |
| 20 | TS030_ToggleComplete_IncompleteToComplete | ✅ | 未完了→完了 |
| 21 | TS031_ToggleComplete_CompleteToIncomplete | ✅ | 完了→未完了 |
| 22 | TS032_ToggleComplete_OtherFields_Unchanged | ✅ | 他フィールド不変 |
| 23 | TS033_ToggleComplete_NonExistingId_NoException | ✅ | 存在しないID |

### フィルタ・ソートテスト (15件)

| # | テストメソッド | 結果 | 検証内容 |
|---|--------------|------|---------|
| 1 | TS034_Filter_Completed_ReturnsOnlyCompleted | ✅ | 完了フィルタ |
| 2 | TS035_Filter_Incomplete_ReturnsOnlyIncomplete | ✅ | 未完了フィルタ |
| 3 | TS036_Filter_Low_ReturnsOnlyLow | ✅ | 低優先度フィルタ |
| 4 | TS037_Filter_Medium_ReturnsOnlyMedium | ✅ | 中優先度フィルタ |
| 5 | TS038_Filter_High_ReturnsOnlyHigh | ✅ | 高優先度フィルタ |
| 6 | TS039_Filter_EmptyString_ReturnsAll | ✅ | 空文字→全件 |
| 7 | TS040_Filter_Null_ReturnsAll | ✅ | null→全件 |
| 8 | TS041_Filter_NoMatch_ReturnsEmptyList | ✅ | 該当なし→空 |
| 9 | TS042_Sort_Priority_ASC | ✅ | 優先度昇順 |
| 10 | TS043_Sort_Priority_DESC | ✅ | 優先度降順 |
| 11 | TS044_Sort_DueDate_ASC | ✅ | 期限昇順 |
| 12 | TS045_Sort_DueDate_DESC | ✅ | 期限降順 |
| 13 | TS046_Sort_CreatedAt_AlwaysDESC | ✅ | 作成日時は常にDESC |
| 14 | TS047_Sort_Default_CreatedAtDESC | ✅ | デフォルトソート |
| 15 | TS048_Sort_UnknownField_FallbackToDefault | ✅ | 不明フィールド→デフォルト |

### ビジネスロジックテスト (19件)

| # | テストメソッド | 結果 | 検証内容 |
|---|--------------|------|---------|
| 1 | TS049_FilterAndSort_CombinedApplication | ✅ | フィルタ・ソート同時適用 |
| 2 | TS050_StatusAndPriority_CombinedFilter | ✅ | ステータス+優先度複合フィルタ |
| 3 | TS051_CombinedFilter_CompletedAndMedium | ✅ | 完了+中優先度フィルタ |
| 4 | TS052_NoFilter_AllItemsReturned | ✅ | フィルタなし→全件 |
| 5 | TS053_DateFormat_StoredInCorrectFormat | ✅ | DB格納フォーマット |
| 6 | TS054_DateFormat_RoundTripThroughConverter | ✅ | ValueConverter往復 |
| 7 | TS055_Validation_TitleRequired | ✅ | タイトル必須 |
| 8 | TS056_TitleTrim | ✅ | タイトルTrim |
| 9 | TS057_DescriptionTrim | ✅ | 説明Trim |
| 10 | TS058_DueDate_NullWhenNotProvided | ✅ | 未指定→null |
| 11 | TS059_PriorityTypeConversion | ✅ | 優先度型変換 |
| 12 | TS060_PriorityText_CorrectJapanese | ✅ | 優先度日本語テキスト |
| 13 | TS061_CompletionStatus_BooleanCorrect | ✅ | 完了状態boolean |
| 14 | TS062_EmptyDescription_DisplaysDash | ✅ | 空説明→"-" |
| 15 | TS063_EmptyDueDate_DisplaysDash | ✅ | 空期限→"-" |
| 16 | TS064_NewTask_InitialState | ✅ | 新規タスク初期状態 |
| 17 | TS065_Edit_CreatedAtUnchanged | ✅ | 編集時CreatedAt不変 |
| 18 | TS066_Edit_IsCompletedUnchanged | ✅ | 編集時IsCompleted不変 |
| 19 | TS067_PhysicalDelete_Confirmed | ✅ | 物理削除確認 |

### DB初期化テスト (10件)

| # | テストメソッド | 結果 | 検証内容 |
|---|--------------|------|---------|
| 1 | TS068_EnsureCreated_TableExists | ✅ | テーブル作成 |
| 2 | TS069_EnsureCreated_MultipleCallsIdempotent | ✅ | 冪等性 |
| 3 | TS070_TableStructure_CorrectColumns | ✅ | カラム構造 |
| 4 | TS071_Seed_InsertsExactly5Items | ✅ | 5件投入 |
| 5 | TS072_Seed_CorrectContent | ✅ | 内容検証 |
| 6 | TS073_Seed_EmptyTableOnly | ✅ | 空テーブル時のみ |
| 7 | TS074_Seed_ExistingData_NoSeed | ✅ | 既存データ時スキップ |
| 8 | TS075_Seed_DueDateRelativeDays | ✅ | DueDate相対日数 |
| 9 | TS076_Seed_CreatedAt_AllSame | ✅ | CreatedAt同一値 |
| 10 | TS077_ConnectionString_CanCreateContext | ✅ | コンテキスト生成 |

---

## レガシー vs モダン テスト比較

```mermaid
graph TB
    subgraph レガシーテスト
        L1["NUnit 3.13.3"]
        L2[".NET Framework 4.8"]
        L3["SQLite ファイルDB"]
        L4["TodoRepository 直接テスト"]
        L5["実行時間: 10.1秒"]
    end
    subgraph モダンテスト
        M1["xUnit 2.6.6"]
        M2[".NET 8"]
        M3["SQLite InMemory"]
        M4["TodoService 経由テスト"]
        M5["実行時間: 1.4秒"]
    end
    L1 -.->|移行| M1
    L2 -.->|移行| M2
    L3 -.->|改善| M3
    L4 -.->|リファクタ| M4
    L5 -.->|7倍高速化| M5
```

| 項目 | レガシー | モダン |
|------|---------|--------|
| フレームワーク | NUnit 3.13.3 | xUnit 2.6.6 |
| ランタイム | .NET Framework 4.8 | .NET 8 |
| テストDB | SQLiteファイル | SQLite InMemory |
| テスト対象 | TodoRepository直接 | TodoService経由 |
| テスト数 | 77件 | 77件 |
| 合格率 | 100% | 100% |
| 実行時間 | 10.1秒 | 1.4秒 |

---

## 備考

- **EF Core HasDefaultValue修正**: `TodoDbContext` の `Priority` カラムから `HasDefaultValue(Priority.Medium)` を削除し `.IsRequired()` に変更。EF CoreがCLRデフォルト値(0=Low)をsentinelとして扱い、Priority.Lowが正しくINSERTされない問題を解消
- **テスト独立性**: 各テストメソッドで `TestFixture` を生成し、SQLite InMemoryで完全分離
- **TRX結果ファイル**: `src/TestResults/ModernTestResults.trx` に保存済み
