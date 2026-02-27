# テストシナリオ - データベース初期化

## 概要

DatabaseHelper クラスによるデータベース初期化処理（テーブル作成・シードデータ投入）に関するテストシナリオ。
アプリケーション起動時の初期化処理の正確性と冪等性を検証する。

### 対象ソースコード
- `src/TodoApp/Data/DatabaseHelper.cs`

### 対象要件ドキュメント
- `docs/analyze/system-requirements-data.md` - セクション 1（データモデル定義）、セクション 3（データベース接続・初期化方式）、セクション 4（シードデータの仕様）
- `docs/analyze/business-requirements-features.md` - BR-12, BR-13
- `docs/analyze/system-requirements-overview.md` - セクション 5（デプロイ・実行環境）

---

## テストカテゴリ構造

```mermaid
graph TB
    subgraph "データベース初期化テスト"
        direction TB
        subgraph "テーブル作成"
            TS068["TS-068: テーブル正常作成"]
            TS069["TS-069: テーブル重複作成防止"]
            TS070["TS-070: テーブルカラム構造検証"]
        end
        subgraph "シードデータ投入"
            TS071["TS-071: 5件の投入"]
            TS072["TS-072: 内容の正確性"]
            TS073["TS-073: 空テーブル時のみ投入"]
            TS074["TS-074: 既存データ時は投入しない"]
            TS075["TS-075: DueDateの相対日数"]
            TS076["TS-076: CreatedAtの設定"]
        end
        subgraph "接続・設定"
            TS077["TS-077: 接続文字列の取得"]
        end
    end
```

---

## テーブル作成テスト

### 初期化フロー

```mermaid
sequenceDiagram
    participant Test as テスト
    participant DH as DatabaseHelper
    participant DB as SQLite DB

    Test->>DH: InitializeDatabase()
    DH->>DB: Open Connection
    DH->>DB: CREATE TABLE IF NOT EXISTS TodoItems
    DH->>DB: SELECT COUNT(*) FROM TodoItems
    alt count == 0
        DH->>DB: INSERT シードデータ（5件）
    else count > 0
        DH-->>DH: スキップ
    end
    DH->>DB: Close Connection
    Test->>DB: テーブル・データの検証
```

---

### TS-068: InitializeDatabase でテーブルが正常に作成されること

- **カテゴリ**: データベース / テーブル作成
- **対象要件**: system-requirements-data セクション1.2（テーブル作成DDL）/ セクション3.3（データベース初期化）
- **前提条件**: データベースファイルが空の状態（テーブルが存在しない）
- **テスト手順**:
  1. 新しい空の SQLite データベースを作成する
  2. `DatabaseHelper.InitializeDatabase()` を実行する
  3. `TodoItems` テーブルの存在を確認する
- **期待結果**: `TodoItems` テーブルが正常に作成されていること
- **優先度**: 高

---

### TS-069: InitializeDatabase を複数回実行してもエラーが発生しないこと（冪等性）

- **カテゴリ**: データベース / テーブル作成
- **対象要件**: system-requirements-data セクション3.3（CREATE TABLE IF NOT EXISTS）
- **前提条件**: なし
- **テスト手順**:
  1. `DatabaseHelper.InitializeDatabase()` を1回目実行する
  2. `DatabaseHelper.InitializeDatabase()` を2回目実行する
  3. `DatabaseHelper.InitializeDatabase()` を3回目実行する
- **期待結果**: 3回とも例外がスローされないこと。テーブル構造が維持されていること
- **優先度**: 高

---

### TS-070: TodoItems テーブルのカラム構造が仕様通りであること

- **カテゴリ**: データベース / テーブル作成
- **対象要件**: system-requirements-data セクション1.1（テーブル構造）
- **前提条件**: `DatabaseHelper.InitializeDatabase()` 実行後
- **テスト手順**:
  1. `DatabaseHelper.InitializeDatabase()` を実行する
  2. `PRAGMA table_info(TodoItems)` でテーブル構造を取得する
  3. 各カラムの名前、型、NOT NULL 制約、デフォルト値を検証する
- **期待結果**: 以下のカラム構造が確認されること:
  | カラム名 | 型 | NOT NULL | デフォルト |
  |----------|-----|---------|-----------|
  | Id | INTEGER | ✅（PK） | AUTOINCREMENT |
  | Title | TEXT | ✅ | なし |
  | Description | TEXT | ❌ | なし |
  | CreatedAt | TEXT | ✅ | なし |
  | DueDate | TEXT | ❌ | なし |
  | Priority | INTEGER | ✅ | 1 |
  | IsCompleted | INTEGER | ✅ | 0 |
- **優先度**: 高

---

## シードデータ投入テスト

---

### TS-071: 空のテーブルに5件のシードデータが投入されること

- **カテゴリ**: データベース / シードデータ
- **対象要件**: BR-12（アプリケーション初回起動時にシードデータ（5件）が投入される）
- **前提条件**: データベースが空の状態
- **テスト手順**:
  1. 空のデータベースで `DatabaseHelper.InitializeDatabase()` を実行する
  2. `TodoItems` テーブルのレコード数を取得する
- **期待結果**: レコード数が 5 件であること
- **優先度**: 高

---

### TS-072: シードデータの内容が仕様通りであること

- **カテゴリ**: データベース / シードデータ
- **対象要件**: system-requirements-data セクション4.2（シードデータ一覧）
- **前提条件**: `DatabaseHelper.InitializeDatabase()` 実行後
- **テスト手順**:
  1. 空のデータベースで `DatabaseHelper.InitializeDatabase()` を実行する
  2. 全レコードを取得する
  3. 各レコードのタイトル、説明、優先度、完了状態を検証する
- **期待結果**: 以下のデータが確認されること:
  | タイトル | 説明 | 優先度 | 完了状態 |
  |---------|------|--------|---------|
  | 買い物リストを作成する | 今週の食材を整理してリストにまとめる | Medium(1) | 未完了(0) |
  | プレゼン資料の準備 | 来週の会議に向けてスライドを作成する | High(2) | 未完了(0) |
  | メールの返信 | 取引先からの問い合わせに回答する | High(2) | 未完了(0) |
  | ドキュメントの更新 | プロジェクトの仕様書を最新版に更新する | Medium(1) | 未完了(0) |
  | 環境構築手順の確認 | 開発環境のセットアップ手順を検証済み | Low(0) | 完了(1) |
- **優先度**: 高

---

### TS-073: テーブルが空の場合のみシードデータが投入されること

- **カテゴリ**: データベース / シードデータ
- **対象要件**: BR-13（シードデータはテーブルが空の場合のみ投入される）
- **前提条件**: データベースが空の状態
- **テスト手順**:
  1. 空のデータベースで `DatabaseHelper.InitializeDatabase()` を1回目実行する
  2. レコード数を確認する（5件であること）
  3. `DatabaseHelper.InitializeDatabase()` を2回目実行する
  4. レコード数を再度確認する
- **期待結果**: 2回目実行後もレコード数が 5 件のままであること（重複投入されていない）
- **優先度**: 高

---

### TS-074: 既にデータが存在する場合にシードデータが投入されないこと

- **カテゴリ**: データベース / シードデータ
- **対象要件**: BR-13 / system-requirements-data セクション4.1（COUNT チェック）
- **前提条件**: テーブルが存在し、1件以上のデータが登録済み
- **テスト手順**:
  1. テーブルを手動で作成し、独自のデータを1件挿入する
  2. `DatabaseHelper.InitializeDatabase()` を実行する
  3. 全レコードを取得する
- **期待結果**: 手動挿入した1件のみが存在し、シードデータ5件は追加されていないこと
- **優先度**: 高

---

### TS-075: シードデータの DueDate が起動日からの相対日数で設定されること

- **カテゴリ**: データベース / シードデータ
- **対象要件**: system-requirements-data セクション4.2, 4.3（DueDate は起動日時を基準とした相対日数）
- **前提条件**: データベースが空の状態
- **テスト手順**:
  1. テスト実行直前の `DateTime.Now` を記録する
  2. `DatabaseHelper.InitializeDatabase()` を実行する
  3. 各シードデータの DueDate を取得する
  4. 各 DueDate が `DateTime.Now.AddDays(相対日数)` に近い値であることを検証する
- **期待結果**: 以下の相対日数に基づく DueDate が設定されていること:
  - レコード1: +2日
  - レコード2: +5日
  - レコード3: +1日
  - レコード4: +7日
  - レコード5: -1日（過去の日時）
- **優先度**: 中

---

### TS-076: シードデータの CreatedAt が全レコード同一の DateTime.Now であること

- **カテゴリ**: データベース / シードデータ
- **対象要件**: system-requirements-data セクション4.3（CreatedAt は全レコードともアプリケーション起動時の DateTime.Now が設定される）
- **前提条件**: データベースが空の状態
- **テスト手順**:
  1. `DatabaseHelper.InitializeDatabase()` を実行する
  2. 全5件のシードデータの CreatedAt を取得する
  3. 全レコードの CreatedAt が同一の値であることを検証する
- **期待結果**: 5件全ての CreatedAt が同じ値であること（同一の `DateTime.Now.ToString(DateFormat)` から生成されるため）
- **優先度**: 中

---

## 接続・設定テスト

---

### TS-077: 接続文字列が正しく取得されること

- **カテゴリ**: データベース / 接続・設定
- **対象要件**: system-requirements-data セクション3.1, 3.2（接続文字列）/ system-requirements-overview セクション5
- **前提条件**: web.config に接続文字列 "TodoDb" が設定されていること
- **テスト手順**:
  1. `ConfigurationManager.ConnectionStrings["TodoDb"]` が null でないことを確認する
  2. 接続文字列の値を検証する
- **期待結果**: 接続文字列名 `"TodoDb"` で接続文字列が取得でき、`"Data Source=|DataDirectory|\TodoApp.db;Version=3;"` に合致すること
- **優先度**: 中
