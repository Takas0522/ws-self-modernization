# システム要件 - API / メソッド

## 1. 内部API / メソッド一覧

本アプリケーションは外部APIを公開しておらず、すべてのデータ操作はASP.NET Web Formsのサーバーサイドイベントとコードビハインドを通じて行われる。

---

## 2. データアクセス層メソッド詳細

### 2.1 `TodoRepository` クラス

#### `GetAll(string sortField, string sortDirection, string filter)`

| 項目 | 内容 |
|------|------|
| **目的** | タスクの一覧取得（フィルタ・ソート付き） |
| **戻り値** | `List<TodoItem>` |
| **パラメータ** | `sortField`: ソート項目（`"createdAt"`, `"priority"`, `"duedate"`）<br/>`sortDirection`: ソート方向（`"ASC"`, `"DESC"`）<br/>`filter`: フィルタ条件（`"completed"`, `"incomplete"`, `"low"`, `"medium"`, `"high"`, `null`/`""`） |
| **デフォルト動作** | ソート未指定時は `CreatedAt DESC` |
| **SQL** | `SELECT Id, Title, Description, CreatedAt, DueDate, Priority, IsCompleted FROM TodoItems [WHERE...] [ORDER BY...]` |

#### `GetById(int id)`

| 項目 | 内容 |
|------|------|
| **目的** | IDによるタスク1件取得 |
| **戻り値** | `TodoItem`（見つからない場合は `null`） |
| **パラメータ** | `id`: タスクID |
| **SQL** | `SELECT ... FROM TodoItems WHERE Id = @Id` |

#### `Add(TodoItem item)`

| 項目 | 内容 |
|------|------|
| **目的** | 新規タスクの追加 |
| **戻り値** | `void` |
| **パラメータ** | `item`: 追加するタスク |
| **副作用** | `item.CreatedAt` を `DateTime.Now` で上書きする |
| **NULL処理** | `Description`: null時は `DBNull.Value`<br/>`DueDate`: null時は `DBNull.Value` |
| **SQL** | `INSERT INTO TodoItems (Title, Description, CreatedAt, DueDate, Priority, IsCompleted) VALUES (...)` |

#### `Update(TodoItem item)`

| 項目 | 内容 |
|------|------|
| **目的** | 既存タスクの更新 |
| **戻り値** | `void` |
| **パラメータ** | `item`: 更新するタスク（`Id`, `Title`, `Description`, `DueDate`, `Priority`） |
| **更新対象カラム** | `Title`, `Description`, `DueDate`, `Priority` のみ |
| **更新対象外** | `CreatedAt`, `IsCompleted` は更新されない |
| **NULL処理** | `Description`: null時は `DBNull.Value`<br/>`DueDate`: null時は `DBNull.Value` |
| **SQL** | `UPDATE TodoItems SET Title=@Title, Description=@Description, DueDate=@DueDate, Priority=@Priority WHERE Id=@Id` |

#### `Delete(int id)`

| 項目 | 内容 |
|------|------|
| **目的** | タスクの削除 |
| **戻り値** | `void` |
| **パラメータ** | `id`: 削除対象のタスクID |
| **SQL** | `DELETE FROM TodoItems WHERE Id = @Id` |

#### `ToggleComplete(int id)`

| 項目 | 内容 |
|------|------|
| **目的** | タスクの完了状態を反転 |
| **戻り値** | `void` |
| **パラメータ** | `id`: 対象のタスクID |
| **ロジック** | SQL内で `CASE WHEN IsCompleted = 1 THEN 0 ELSE 1 END` により反転 |
| **SQL** | `UPDATE TodoItems SET IsCompleted = CASE WHEN IsCompleted = 1 THEN 0 ELSE 1 END WHERE Id = @Id` |

---

## 3. UI層イベントハンドラ一覧

### 3.1 一覧画面（Default.aspx.cs）

| イベントハンドラ | トリガー | 処理内容 |
|----------------|---------|---------|
| `Page_Load` | ページロード | 初回ロード時のみ `BindData()` を呼び出し |
| `Filter_Changed` | フィルタ/ソートのDropDownList変更、フィルターボタン押下 | `BindData()` を呼び出し |
| `rptTodos_ItemCommand` | Repeater内のLinkButton押下 | `ToggleComplete` または `Delete` コマンドを実行後、`BindData()` を呼び出し |

#### `BindData()` のロジック

```mermaid
flowchart TD
    A[BindData開始] --> B[フィルタ値取得]
    B --> C{ステータスフィルタが設定?}
    C -->|はい| D[repoFilter = statusFilter]
    C -->|いいえ| E[repoFilter = priorityFilter]
    D --> F["repository.GetAll(sortField, sortDirection, repoFilter)"]
    E --> F
    F --> G{両方のフィルタが設定?}
    G -->|はい| H[メモリ上で優先度フィルタを追加適用]
    G -->|いいえ| I[Repeaterにデータバインド]
    H --> I
    I --> J{件数 == 0?}
    J -->|はい| K[空パネル表示、テーブル非表示]
    J -->|いいえ| L[テーブル表示、空パネル非表示]
```

> **注記**: ステータスフィルタと優先度フィルタの同時適用時、ステータスはSQL側、優先度はC#のLINQ（メモリ上）でフィルタリングされる。

### 3.2 詳細画面（Detail.aspx.cs）

| イベントハンドラ | トリガー | 処理内容 |
|----------------|---------|---------|
| `Page_Load` | ページロード | クエリ文字列 `id` の検証、初回ロード時に `LoadItem()` を呼び出し |
| `btnEdit_Click` | 「編集」ボタン | `Edit.aspx?id={id}` にリダイレクト |
| `btnToggle_Click` | 「完了にする/未完了にする」ボタン | `ToggleComplete` 実行後、`LoadItem()` で画面再表示 |
| `btnDelete_Click` | 「削除」ボタン | `Delete` 実行後、`Default.aspx` にリダイレクト |

### 3.3 編集画面（Edit.aspx.cs）

| イベントハンドラ | トリガー | 処理内容 |
|----------------|---------|---------|
| `Page_Load` | ページロード | 初回ロード時、`id` パラメータに応じて編集モードまたは新規作成モードの設定 |
| `btnSave_Click` | 「保存」ボタン | バリデーション通過後、`Add` または `Update` を実行し一覧にリダイレクト |
| `btnCancel_Click` | 「キャンセル」ボタン | 編集時は詳細画面、新規時は一覧画面にリダイレクト |

---

## 4. バリデーションルール

### 4.1 サーバーサイドバリデーション

| 画面 | 対象フィールド | バリデーション種別 | エラーメッセージ | 表示方式 |
|------|-------------|-----------------|----------------|---------|
| 編集 | タイトル（`txtTitle`） | `RequiredFieldValidator` | `タイトルは必須です。` | `Dynamic`（エラー時のみ表示） |

### 4.2 バリデーションサマリー

- 編集画面に `ValidationSummary` コントロールが配置されている
- CSSクラス: `validation-summary`
- キャンセルボタンは `CausesValidation="false"` でバリデーションをスキップ

### 4.3 入力値の処理

| フィールド | 処理 |
|-----------|------|
| タイトル | `Trim()` で前後の空白を除去 |
| 説明 | `Trim()` で前後の空白を除去 |
| 期限日時 | `DateTime.TryParse` でパース、失敗時はnull |
| 優先度 | `int.Parse` で数値に変換し `Priority` 列挙型にキャスト |

### 4.4 暗黙のバリデーション

| 項目 | 内容 |
|------|------|
| `Page.IsValid` チェック | `btnSave_Click` で `Page.IsValid` が `false` の場合、処理を中断 |
| IDパラメータ検証（詳細画面） | `id` が空・数値変換不可の場合、一覧にリダイレクト |
| IDパラメータ検証（編集画面） | `id` 指定時にレコードが見つからない場合、一覧にリダイレクト |

---

## 5. エラーハンドリング仕様

### 5.1 エラー処理方式

本アプリケーションのエラーハンドリングは最小限であり、以下の方式を採用している。

| シナリオ | 処理 |
|---------|------|
| 詳細画面で `id` パラメータが未指定/不正 | `Default.aspx` にリダイレクト |
| 詳細画面で該当レコードが存在しない | `Default.aspx` にリダイレクト |
| 編集画面で `id` 指定だが該当レコードが存在しない | `Default.aspx` にリダイレクト |
| タイトル未入力での保存 | `RequiredFieldValidator` によるエラー表示（PostBack中断） |
| 期限日時のパース失敗 | エラーなし（`DueDate` が `null` のまま保存） |

### 5.2 未実装のエラーハンドリング

以下のエラーケースに対する明示的なハンドリングはソースコード上確認されない。

- データベース接続エラー
- SQL実行エラー
- 同時アクセスによる競合
- タイトルの文字数上限チェック
- XSS対策（出力時の `Server.HtmlEncode` は一覧と詳細で実施済み）
- カスタムエラーページの設定（`web.config` に `customErrors` セクションなし）

### 5.3 XSSサニタイズの実装状況

| 画面 | フィールド | サニタイズ方式 |
|------|-----------|-------------|
| 一覧 | タイトル | `Server.HtmlEncode(Eval("Title").ToString())` |
| 詳細 | タイトル | `Server.HtmlEncode(item.Title)` |
| 詳細 | 説明 | `Server.HtmlEncode(item.Description)` |
| 一覧 | その他フィールド | 型変換による暗黙的なサニタイズ（日付、bool等） |

### 5.4 クライアントサイド確認ダイアログ

| 画面 | ボタン | 確認メッセージ |
|------|--------|-------------|
| 一覧 | 削除リンク | `このタスクを削除してもよろしいですか？` |
| 詳細 | 削除ボタン | `本当に削除しますか？` |
