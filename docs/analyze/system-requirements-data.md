# システム要件 - データ

## 1. データモデル定義

### 1.1 テーブル構造

#### `TodoItems` テーブル

| カラム名 | SQLiteデータ型 | C#型 | NULL許容 | デフォルト値 | 説明 |
|----------|--------------|------|---------|-------------|------|
| `Id` | `INTEGER` | `int` | NOT NULL | AUTOINCREMENT | 主キー（自動採番） |
| `Title` | `TEXT` | `string` | NOT NULL | なし | タスクタイトル |
| `Description` | `TEXT` | `string` | NULL許容 | なし | タスク説明 |
| `CreatedAt` | `TEXT` | `DateTime` | NOT NULL | なし | 作成日時（文字列として格納） |
| `DueDate` | `TEXT` | `DateTime?` | NULL許容 | なし | 期限日時（文字列として格納） |
| `Priority` | `INTEGER` | `Priority`（enum） | NOT NULL | `1`（Medium） | 優先度 |
| `IsCompleted` | `INTEGER` | `bool` | NOT NULL | `0`（false） | 完了状態 |

### 1.2 テーブル作成DDL

```sql
CREATE TABLE IF NOT EXISTS TodoItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Title TEXT NOT NULL,
    Description TEXT,
    CreatedAt TEXT NOT NULL,
    DueDate TEXT,
    Priority INTEGER NOT NULL DEFAULT 1,
    IsCompleted INTEGER NOT NULL DEFAULT 0
)
```

### 1.3 C# モデルクラス

#### `TodoItem` クラス（`TodoApp.Models` 名前空間）

| プロパティ | 型 | コンストラクタでのデフォルト値 |
|-----------|-----|--------------------------|
| `Id` | `int` | 0（C#デフォルト） |
| `Title` | `string` | null（C#デフォルト） |
| `Description` | `string` | null（C#デフォルト） |
| `CreatedAt` | `DateTime` | `DateTime.Now` |
| `DueDate` | `DateTime?` | null（C#デフォルト） |
| `Priority` | `Priority` | `Priority.Medium` |
| `IsCompleted` | `bool` | `false` |

#### `Priority` 列挙型（`TodoApp.Models` 名前空間）

| 名前 | 値（int） | 表示テキスト |
|------|----------|-------------|
| `Low` | 0 | 低 |
| `Medium` | 1 | 中 |
| `High` | 2 | 高 |

---

## 2. データアクセスパターン

### 2.1 リポジトリパターン

データアクセスは `TodoRepository` クラス（`TodoApp.Data` 名前空間）に集約されている。

#### メソッド一覧

| メソッド | 戻り値 | パラメータ | SQL操作 |
|---------|--------|-----------|---------|
| `GetAll` | `List<TodoItem>` | `sortField`, `sortDirection`, `filter` | SELECT（全件取得・フィルタ・ソート） |
| `GetById` | `TodoItem` | `int id` | SELECT（ID指定の1件取得） |
| `Add` | `void` | `TodoItem item` | INSERT |
| `Update` | `void` | `TodoItem item` | UPDATE |
| `Delete` | `void` | `int id` | DELETE |
| `ToggleComplete` | `void` | `int id` | UPDATE（IsCompletedの反転） |

### 2.2 SQL直接実行方式

- ORMは使用していない
- `System.Data.SQLite.SQLiteCommand` によるパラメータ化クエリを使用
- パラメータバインドは `AddWithValue` メソッドを使用

### 2.3 接続管理

- 各メソッドで `SQLiteConnection` を `using` ブロックで個別に開閉する
- コネクションプーリングはSQLite ADO.NETプロバイダのデフォルト設定に依存

---

## 3. データベース接続・初期化方式

### 3.1 接続文字列

```xml
<connectionStrings>
    <add name="TodoDb"
         connectionString="Data Source=|DataDirectory|\TodoApp.db;Version=3;"
         providerName="System.Data.SQLite" />
</connectionStrings>
```

- `|DataDirectory|` は ASP.NET の `App_Data` フォルダに解決される
- SQLiteバージョン: 3

### 3.2 接続文字列の取得

```
ConfigurationManager.ConnectionStrings["TodoDb"].ConnectionString
```

- `DatabaseHelper` と `TodoRepository` の両方で同じ接続文字列名 `"TodoDb"` を使用

### 3.3 データベース初期化

```mermaid
sequenceDiagram
    participant App as Application_Start
    participant DH as DatabaseHelper
    participant DB as SQLite DB

    App->>DH: InitializeDatabase()
    DH->>DB: Open Connection
    DH->>DB: CREATE TABLE IF NOT EXISTS TodoItems
    DH->>DB: SELECT COUNT(*) FROM TodoItems
    alt count == 0
        DH->>DB: INSERT シードデータ（5件）
    end
    DH->>DB: Close Connection
```

- アプリケーション起動時（`Global.asax` の `Application_Start`）に `DatabaseHelper.InitializeDatabase()` を呼び出し
- テーブルが存在しない場合のみ作成（`CREATE TABLE IF NOT EXISTS`）
- データが0件の場合のみシードデータを投入

### 3.4 日付フォーマット

データベースへの格納・読み取りで使用される日付フォーマット:

| フォーマット | 用途 |
|-------------|------|
| `yyyy-MM-dd HH:mm:ss` | 主要な格納フォーマット（`DateFormat` 定数） |
| `o` | ISO 8601ラウンドトリップ形式（読み取り互換用） |
| `yyyy-MM-dd'T'HH:mm:ss.fffffffzzz` | タイムゾーン付きISO形式（読み取り互換用） |
| `yyyy-MM-dd'T'HH:mm:ss.fffffff` | マイクロ秒精度ISO形式（読み取り互換用） |

- 読み取り時は `DateTime.ParseExact` に `DateFormats` 配列を渡し、複数フォーマットに対応
- カルチャは `InvariantCulture` を使用

---

## 4. シードデータの仕様

### 4.1 投入条件
- `TodoItems` テーブルのレコード数が0件の場合のみ投入される

### 4.2 シードデータ一覧

| # | タイトル | 説明 | 期限（起動日からの相対日数） | 優先度 | 完了状態 |
|---|---------|------|------------------------|--------|---------|
| 1 | 買い物リストを作成する | 今週の食材を整理してリストにまとめる | +2日 | Medium (1) | 未完了 (0) |
| 2 | プレゼン資料の準備 | 来週の会議に向けてスライドを作成する | +5日 | High (2) | 未完了 (0) |
| 3 | メールの返信 | 取引先からの問い合わせに回答する | +1日 | High (2) | 未完了 (0) |
| 4 | ドキュメントの更新 | プロジェクトの仕様書を最新版に更新する | +7日 | Medium (1) | 未完了 (0) |
| 5 | 環境構築手順の確認 | 開発環境のセットアップ手順を検証済み | -1日（過去） | Low (0) | 完了 (1) |

### 4.3 シードデータの特徴
- `CreatedAt` は全レコードともアプリケーション起動時の `DateTime.Now` が設定される
- `DueDate` は起動日時を基準とした相対日数で算出される
- 5件中4件が未完了、1件が完了済み
- 優先度はLow:1件、Medium:2件、High:2件の分布
- 1件のみ過去の期限（期限切れの完了タスク）

---

## 5. フィルタリング・ソートのSQL構築

### 5.1 フィルタ条件

| フィルタ値 | WHERE句 |
|-----------|---------|
| `completed` | `WHERE IsCompleted = 1` |
| `incomplete` | `WHERE IsCompleted = 0` |
| `low` | `WHERE Priority = 0` |
| `medium` | `WHERE Priority = 1` |
| `high` | `WHERE Priority = 2` |
| 空文字列/null | WHERE句なし（全件） |

### 5.2 ソート条件

| ソートフィールド | ORDER BY句 |
|----------------|-----------|
| `priority` | `ORDER BY Priority {ASC\|DESC}` |
| `duedate` | `ORDER BY DueDate {ASC\|DESC}` |
| `createdAt`（デフォルト） | `ORDER BY CreatedAt DESC`（方向指定無視） |
| 未指定/その他 | `ORDER BY CreatedAt DESC` |

> **注記**: `createdAt` ソート時はUI上の昇順/降順指定が無視され、常に `DESC`（降順）となる。
