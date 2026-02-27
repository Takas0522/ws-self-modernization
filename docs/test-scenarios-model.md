# テストシナリオ - モデル層

## 概要

TodoItem モデルクラスおよび Priority 列挙型に関するテストシナリオ。
モデルの初期値、プロパティの型、Null許容性を検証する。

### 対象ソースコード
- `src/TodoApp/Models/TodoItem.cs`

### 対象要件ドキュメント
- `docs/analyze/system-requirements-data.md` - セクション 1.3（C# モデルクラス）
- `docs/analyze/business-requirements-data-lifecycle.md` - セクション 3.1（デフォルト値一覧）

---

## テストシナリオ一覧

```mermaid
graph TB
    subgraph "モデル層テスト"
        direction TB
        subgraph "TodoItem コンストラクタ"
            TS001["TS-001: CreatedAt 初期値"]
            TS002["TS-002: Priority 初期値"]
            TS003["TS-003: IsCompleted 初期値"]
            TS004["TS-004: DueDate 初期値"]
            TS005["TS-005: Description 初期値"]
            TS006["TS-006: Id 初期値"]
            TS007["TS-007: Title 初期値"]
        end
        subgraph "Priority 列挙型"
            TS008["TS-008: Low = 0"]
            TS009["TS-009: Medium = 1"]
            TS010["TS-010: High = 2"]
        end
    end
```

---

### TS-001: TodoItem コンストラクタ - CreatedAt の初期値が DateTime.Now に近い値であること

- **カテゴリ**: モデル
- **対象要件**: system-requirements-data セクション1.3 / BR-06
- **前提条件**: なし
- **テスト手順**:
  1. テスト実行直前の `DateTime.Now` を記録する
  2. `new TodoItem()` でインスタンスを生成する
  3. テスト実行直後の `DateTime.Now` を記録する
  4. `CreatedAt` が記録した前後の時刻の範囲内であることを検証する
- **期待結果**: `CreatedAt` がインスタンス生成時点の `DateTime.Now` に近い値（前後1秒以内）であること
- **優先度**: 高

---

### TS-002: TodoItem コンストラクタ - Priority の初期値が Medium であること

- **カテゴリ**: モデル
- **対象要件**: system-requirements-data セクション1.3 / BR-04
- **前提条件**: なし
- **テスト手順**:
  1. `new TodoItem()` でインスタンスを生成する
  2. `Priority` プロパティの値を検証する
- **期待結果**: `Priority` が `Priority.Medium` であること
- **優先度**: 高

---

### TS-003: TodoItem コンストラクタ - IsCompleted の初期値が false であること

- **カテゴリ**: モデル
- **対象要件**: system-requirements-data セクション1.3 / BR-05
- **前提条件**: なし
- **テスト手順**:
  1. `new TodoItem()` でインスタンスを生成する
  2. `IsCompleted` プロパティの値を検証する
- **期待結果**: `IsCompleted` が `false` であること
- **優先度**: 高

---

### TS-004: TodoItem コンストラクタ - DueDate の初期値が null であること

- **カテゴリ**: モデル
- **対象要件**: system-requirements-data セクション1.3 / business-requirements-data-lifecycle セクション3.1
- **前提条件**: なし
- **テスト手順**:
  1. `new TodoItem()` でインスタンスを生成する
  2. `DueDate` プロパティの値を検証する
- **期待結果**: `DueDate` が `null` であること（`DateTime?` 型のデフォルト）
- **優先度**: 中

---

### TS-005: TodoItem コンストラクタ - Description の初期値が null であること

- **カテゴリ**: モデル
- **対象要件**: system-requirements-data セクション1.3
- **前提条件**: なし
- **テスト手順**:
  1. `new TodoItem()` でインスタンスを生成する
  2. `Description` プロパティの値を検証する
- **期待結果**: `Description` が `null` であること
- **優先度**: 中

---

### TS-006: TodoItem コンストラクタ - Id の初期値が 0 であること

- **カテゴリ**: モデル
- **対象要件**: system-requirements-data セクション1.3
- **前提条件**: なし
- **テスト手順**:
  1. `new TodoItem()` でインスタンスを生成する
  2. `Id` プロパティの値を検証する
- **期待結果**: `Id` が `0` であること（C# int のデフォルト値）
- **優先度**: 中

---

### TS-007: TodoItem コンストラクタ - Title の初期値が null であること

- **カテゴリ**: モデル
- **対象要件**: system-requirements-data セクション1.3
- **前提条件**: なし
- **テスト手順**:
  1. `new TodoItem()` でインスタンスを生成する
  2. `Title` プロパティの値を検証する
- **期待結果**: `Title` が `null` であること（C# string のデフォルト値）
- **優先度**: 中

---

### TS-008: Priority 列挙型 - Low の値が 0 であること

- **カテゴリ**: モデル
- **対象要件**: system-requirements-data セクション1.3
- **前提条件**: なし
- **テスト手順**:
  1. `Priority.Low` の整数値を検証する
- **期待結果**: `(int)Priority.Low == 0`
- **優先度**: 高

---

### TS-009: Priority 列挙型 - Medium の値が 1 であること

- **カテゴリ**: モデル
- **対象要件**: system-requirements-data セクション1.3
- **前提条件**: なし
- **テスト手順**:
  1. `Priority.Medium` の整数値を検証する
- **期待結果**: `(int)Priority.Medium == 1`
- **優先度**: 高

---

### TS-010: Priority 列挙型 - High の値が 2 であること

- **カテゴリ**: モデル
- **対象要件**: system-requirements-data セクション1.3
- **前提条件**: なし
- **テスト手順**:
  1. `Priority.High` の整数値を検証する
- **期待結果**: `(int)Priority.High == 2`
- **優先度**: 高
