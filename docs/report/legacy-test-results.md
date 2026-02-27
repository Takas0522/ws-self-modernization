# レガシーコード ユニットテスト結果レポート

> **実行日時**: 2026-02-26  
> **対象**: TodoApp (ASP.NET Web Forms / .NET Framework 4.8)  
> **テストフレームワーク**: NUnit 3.13.3  
> **テストプロジェクト**: `src/TodoApp.Tests.csproj`

---

## サマリー

| 項目 | 値 |
|------|-----|
| **総テスト数** | 77 |
| **成功** | 77 ✅ |
| **失敗** | 0 |
| **スキップ** | 0 |
| **合格率** | 100% |
| **実行時間** | 約 10.1 秒 |

```mermaid
pie title テスト結果
    "成功 (77)" : 77
```

---

## カテゴリ別結果

```mermaid
graph LR
    A["全77件 ✅"] --> B["モデル層<br/>10件 ✅"]
    A --> C["データアクセス層<br/>38件 ✅"]
    A --> D["ビジネスロジック<br/>19件 ✅"]
    A --> E["データベース初期化<br/>10件 ✅"]
```

| カテゴリ | テスト数 | 成功 | 失敗 | シナリオID |
|---------|---------|------|------|-----------|
| モデル層 (TodoItemTests) | 10 | 10 ✅ | 0 | TS-001〜TS-010 |
| データアクセス層 (TodoRepositoryTests) | 38 | 38 ✅ | 0 | TS-011〜TS-048 |
| ビジネスロジック (BusinessLogicTests) | 19 | 19 ✅ | 0 | TS-049〜TS-067 |
| データベース初期化 (DatabaseHelperTests) | 10 | 10 ✅ | 0 | TS-068〜TS-077 |

---

## テスト詳細

### モデル層テスト (10件)

| # | テストメソッド | 結果 | 検証内容 |
|---|--------------|------|---------|
| 1 | Constructor_CreatedAt_IsNearCurrentTime | ✅ | 生成時のCreatedAtが現在時刻付近 |
| 2 | Constructor_Priority_DefaultIsMedium | ✅ | デフォルト優先度がMedium |
| 3 | Constructor_IsCompleted_DefaultIsFalse | ✅ | デフォルト完了状態がfalse |
| 4 | Constructor_DueDate_DefaultIsNull | ✅ | デフォルト期限がnull |
| 5 | Constructor_Description_DefaultIsNull | ✅ | デフォルト説明がnull |
| 6 | Constructor_Id_DefaultIsZero | ✅ | デフォルトIDが0 |
| 7 | Constructor_Title_DefaultIsNull | ✅ | デフォルトタイトルがnull |
| 8 | Priority_Low_EqualsZero | ✅ | Priority.Low = 0 |
| 9 | Priority_Medium_EqualsOne | ✅ | Priority.Medium = 1 |
| 10 | Priority_High_EqualsTwo | ✅ | Priority.High = 2 |

### データアクセス層テスト (38件)

#### CRUD基本操作

| # | テストメソッド | 結果 | 検証内容 |
|---|--------------|------|---------|
| 1 | Add_AllFieldsSet_SavedCorrectly | ✅ | 全フィールド保存 |
| 2 | Add_OptionalFieldsNull_SavedCorrectly | ✅ | NULL許容フィールド省略 |
| 3 | Add_CreatedAt_AutoSetToNow | ✅ | CreatedAt自動設定 |
| 4 | Add_IsCompleted_DefaultFalse | ✅ | IsCompletedデフォルト |
| 5 | GetById_ExistingId_ReturnsItem | ✅ | 正常取得 |
| 6 | GetById_NonExistingId_ReturnsNull | ✅ | 存在しないID→null |
| 7 | GetById_AllFieldsMapped_Correctly | ✅ | 全フィールドマッピング |
| 8 | GetAll_Default_ReturnsAllItems | ✅ | デフォルト全件取得 |
| 9 | GetAll_EmptyTable_ReturnsEmptyList | ✅ | 空テーブル→空リスト |
| 10 | GetAll_MultipleItems_ReturnsAll | ✅ | 複数件取得 |
| 11 | Update_AllEditableFields_Updated | ✅ | 正常更新 |
| 12 | Update_CreatedAt_NotChanged | ✅ | CreatedAt非更新 (BR-07) |
| 13 | Update_IsCompleted_NotChanged | ✅ | IsCompleted非更新 (BR-08) |
| 14 | Update_DescriptionToNull_Updated | ✅ | Description→null |
| 15 | Update_DueDateToNull_Updated | ✅ | DueDate→null |
| 16 | Update_NonExistingId_NoError | ✅ | 存在しないID |
| 17 | Delete_ExistingId_Removed | ✅ | 正常削除 |
| 18 | Delete_AfterDelete_GetByIdReturnsNull | ✅ | 削除後GetById→null |
| 19 | Delete_NonExistingId_NoError | ✅ | 存在しないID |
| 20 | ToggleComplete_IncompleteToComplete | ✅ | 未完了→完了 |
| 21 | ToggleComplete_CompleteToIncomplete | ✅ | 完了→未完了 |
| 22 | ToggleComplete_OtherFieldsUnchanged | ✅ | 他フィールド不変 |
| 23 | ToggleComplete_NonExistingId_NoError | ✅ | 存在しないID |

#### フィルタテスト

| # | テストメソッド | 結果 | 検証内容 |
|---|--------------|------|---------|
| 24 | GetAll_FilterCompleted_ReturnsCompleted | ✅ | 完了フィルタ |
| 25 | GetAll_FilterIncomplete_ReturnsIncomplete | ✅ | 未完了フィルタ |
| 26 | GetAll_FilterLow_ReturnsLowPriority | ✅ | 低優先度フィルタ |
| 27 | GetAll_FilterMedium_ReturnsMediumPriority | ✅ | 中優先度フィルタ |
| 28 | GetAll_FilterHigh_ReturnsHighPriority | ✅ | 高優先度フィルタ |
| 29 | GetAll_FilterEmptyString_ReturnsAll | ✅ | 空文字→全件 |
| 30 | GetAll_FilterNull_ReturnsAll | ✅ | null→全件 |
| 31 | GetAll_FilterNoMatch_ReturnsEmptyList | ✅ | 該当なし→空 |

#### ソートテスト

| # | テストメソッド | 結果 | 検証内容 |
|---|--------------|------|---------|
| 32 | GetAll_SortPriorityAsc_OrderedLowToHigh | ✅ | 優先度昇順 |
| 33 | GetAll_SortPriorityDesc_OrderedHighToLow | ✅ | 優先度降順 |
| 34 | GetAll_SortDueDateAsc_OrderedEarlyToLate | ✅ | 期限昇順 |
| 35 | GetAll_SortDueDateDesc_OrderedLateToEarly | ✅ | 期限降順 |
| 36 | GetAll_SortCreatedAtAsc_AlwaysDesc | ✅ | 作成日時は常にDESC |
| 37 | GetAll_SortDefault_CreatedAtDesc | ✅ | デフォルトソート |
| 38 | GetAll_SortUnknownField_FallbackToDefault | ✅ | 不明フィールド→デフォルト |

### ビジネスロジックテスト (19件)

| # | テストメソッド | 結果 | 検証内容 |
|---|--------------|------|---------|
| 1 | FilterAndSort_SimultaneousApply | ✅ | フィルタ・ソート同時適用 |
| 2 | StatusAndPriorityFilter_MemoryFilter | ✅ | ステータス+優先度メモリフィルタ |
| 3 | DualFilter_StatusSqlPriorityMemory | ✅ | 二段階フィルタ処理方式 |
| 4 | NoFilter_ReturnsAll | ✅ | フィルタなし→全件 |
| 5 | DateFormat_StoredAsExpected | ✅ | DB格納フォーマット |
| 6 | DateFormat_MultipleFormatsReadable | ✅ | 複数フォーマット読取 |
| 7 | Validation_EmptyTitle_Invalid | ✅ | タイトル必須 |
| 8 | Validation_TitleTrim | ✅ | タイトルTrim |
| 9 | Validation_DescriptionTrim | ✅ | 説明Trim |
| 10 | Validation_InvalidDueDate_Null | ✅ | 不正日付→null |
| 11 | Validation_PriorityConversion | ✅ | 優先度型変換 |
| 12 | Display_PriorityText | ✅ | 優先度表示テキスト |
| 13 | Display_CompletionStatusText | ✅ | 完了状態テキスト |
| 14 | Display_EmptyDescription_ShowsDash | ✅ | 空説明→"-" |
| 15 | Display_EmptyDueDate_ShowsDash | ✅ | 空期限→"-" |
| 16 | BusinessRule_NewTaskInitialState | ✅ | 新規タスク初期状態 |
| 17 | BusinessRule_EditPreservesCreatedAt | ✅ | 編集時CreatedAt不変 |
| 18 | BusinessRule_EditPreservesIsCompleted | ✅ | 編集時IsCompleted不変 |
| 19 | BusinessRule_PhysicalDelete | ✅ | 物理削除確認 |

### データベース初期化テスト (10件)

| # | テストメソッド | 結果 | 検証内容 |
|---|--------------|------|---------|
| 1 | InitializeDatabase_CreatesTable | ✅ | テーブル作成 |
| 2 | InitializeDatabase_Idempotent_NoError | ✅ | 冪等性 |
| 3 | InitializeDatabase_ColumnStructure_Correct | ✅ | カラム構造(7カラム) |
| 4 | SeedData_InsertsFiveRecords | ✅ | 5件投入 |
| 5 | SeedData_ContentCorrect | ✅ | 内容検証 |
| 6 | SeedData_OnlyWhenEmpty | ✅ | 空テーブル時のみ |
| 7 | SeedData_SkippedWhenDataExists | ✅ | 既存データ時スキップ |
| 8 | SeedData_DueDateRelativeDays | ✅ | DueDate相対日数 |
| 9 | SeedData_CreatedAtSameForAll | ✅ | CreatedAt同一値 |
| 10 | ConnectionString_Retrieved | ✅ | 接続文字列取得 |

---

## 要件カバレッジ

```mermaid
graph TB
    subgraph ユースケースカバレッジ
        UC01["UC-01: タスク追加"] --> T1["TS-011〜014, TS-055〜059"]
        UC02["UC-02: 一覧表示"] --> T2["TS-018〜020"]
        UC03["UC-03: 詳細表示"] --> T3["TS-015〜017"]
        UC04["UC-04: 編集"] --> T4["TS-021〜026, TS-060〜063"]
        UC05["UC-05: 削除"] --> T5["TS-027〜029"]
        UC06["UC-06: 完了切替"] --> T6["TS-030〜033"]
        UC07["UC-07: フィルタ"] --> T7["TS-034〜041, TS-049〜052"]
        UC08["UC-08: ソート"] --> T8["TS-042〜048"]
    end
```

| ユースケース | カバー状況 |
|-------------|-----------|
| UC-01: タスク追加 | ✅ カバー済 |
| UC-02: 一覧表示 | ✅ カバー済 |
| UC-03: 詳細表示 | ✅ カバー済 |
| UC-04: 編集 | ✅ カバー済 |
| UC-05: 削除 | ✅ カバー済 |
| UC-06: 完了切替 | ✅ カバー済 |
| UC-07: フィルタ | ✅ カバー済 |
| UC-08: ソート | ✅ カバー済 |

---

## テスト種別分布

```mermaid
pie title テスト種別
    "正常系 (55件)" : 55
    "異常系 (10件)" : 10
    "境界値 (12件)" : 12
```

---

## 備考

- **UI層テスト**: ASP.NET Web Forms の `RequiredFieldValidator` 等は純粋なユニットテストでは検証困難なため、ビジネスロジックとしてパターン再現による概念検証を実施
- **データベース分離**: テスト専用SQLiteファイル（`TodoAppTest.db`）を使用し、本番DBへの影響なし
- **テスト独立性**: 各テストの SetUp で DROP TABLE → CREATE TABLE を実行し完全な分離を実現
- **TRX結果ファイル**: `src/TestResults/TestResults.trx` に詳細なXML形式の結果を保存済み
