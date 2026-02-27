# ビジネス要件 - データライフサイクル

## 1. データのライフサイクル（CRUD操作の詳細）

### 1.1 ライフサイクル全体図

```mermaid
stateDiagram-v2
    [*] --> 作成: タスク追加（INSERT）
    作成 --> 未完了: 初期状態
    未完了 --> 完了: 完了トグル
    完了 --> 未完了: 未完了トグル
    未完了 --> 編集済み: タスク編集（UPDATE）
    完了 --> 編集済み: タスク編集（UPDATE）
    編集済み --> 未完了: 完了トグル
    編集済み --> 完了: 完了トグル
    未完了 --> [*]: 削除（DELETE）
    完了 --> [*]: 削除（DELETE）
    編集済み --> [*]: 削除（DELETE）
```

### 1.2 Create（作成）

#### 操作概要

| 項目 | 内容 |
|------|------|
| 操作画面 | Edit.aspx（新規モード、`id` パラメータなし） |
| リポジトリメソッド | `TodoRepository.Add(TodoItem item)` |
| SQL | `INSERT INTO TodoItems (Title, Description, CreatedAt, DueDate, Priority, IsCompleted) VALUES (...)` |

#### 作成時の各フィールド設定

| フィールド | 設定値の出所 | 詳細 |
|-----------|------------|------|
| `Id` | 自動（AUTOINCREMENT） | データベースが自動採番 |
| `Title` | ユーザー入力 | `txtTitle.Text.Trim()` |
| `Description` | ユーザー入力 | `txtDescription.Text.Trim()`、空の場合はそのまま空文字列 |
| `CreatedAt` | システム自動設定 | `Add()` メソッド内で `DateTime.Now` を設定 |
| `DueDate` | ユーザー入力（任意） | `DateTime.TryParse` でパース、未入力時は `null` |
| `Priority` | ユーザー選択 | DropDownList の値を `int` にパースし `Priority` 列挙型にキャスト |
| `IsCompleted` | システム自動設定 | `TodoItem` コンストラクタで `false` に設定 |

#### 作成後の遷移
- `Default.aspx`（一覧画面）にリダイレクト

---

### 1.3 Read（読み取り）

#### 一覧取得

| 項目 | 内容 |
|------|------|
| 操作画面 | Default.aspx |
| リポジトリメソッド | `TodoRepository.GetAll(sortField, sortDirection, filter)` |
| SQL | `SELECT Id, Title, Description, CreatedAt, DueDate, Priority, IsCompleted FROM TodoItems [WHERE...] [ORDER BY...]` |

#### 取得時の表示フィールド（一覧）

| 表示カラム | ソースフィールド | 変換 |
|-----------|----------------|------|
| タイトル | `Title` | `HtmlEncode` + Detail.aspxへのリンク |
| 期限 | `DueDate` | `yyyy/MM/dd` 形式、null時は `-` |
| 優先度 | `Priority` | `GetPriorityText()` で日本語変換 |
| 状態 | `IsCompleted` | `true` → `✔ 完了`、`false` → `未完了` |
| 操作 | `Id` | 削除LinkButton |

#### 単一取得

| 項目 | 内容 |
|------|------|
| 操作画面 | Detail.aspx / Edit.aspx（編集モード） |
| リポジトリメソッド | `TodoRepository.GetById(int id)` |
| SQL | `SELECT ... FROM TodoItems WHERE Id = @Id` |

#### 取得時の表示フィールド（詳細）

| 表示フィールド | ソースフィールド | 変換 |
|-------------|----------------|------|
| タイトル | `Title` | `HtmlEncode` |
| 説明 | `Description` | `HtmlEncode`、空時は `-` |
| 作成日時 | `CreatedAt` | `yyyy/MM/dd HH:mm` |
| 期限日時 | `DueDate` | `yyyy/MM/dd HH:mm`、null時は `-` |
| 優先度 | `Priority` | 日本語テキスト + バッジCSSクラス |
| 状態 | `IsCompleted` | `true` → `完了`、`false` → `未完了` |

---

### 1.4 Update（更新）

#### 編集による更新

| 項目 | 内容 |
|------|------|
| 操作画面 | Edit.aspx（編集モード、`id` パラメータあり） |
| リポジトリメソッド | `TodoRepository.Update(TodoItem item)` |
| SQL | `UPDATE TodoItems SET Title=@Title, Description=@Description, DueDate=@DueDate, Priority=@Priority WHERE Id=@Id` |

#### 更新対象フィールドと更新対象外フィールド

| フィールド | 更新対象 | 備考 |
|-----------|---------|------|
| `Title` | ✅ | ユーザー入力（Trim済み） |
| `Description` | ✅ | ユーザー入力（Trim済み） |
| `DueDate` | ✅ | ユーザー入力（DateTime.TryParse） |
| `Priority` | ✅ | DropDownListの選択値 |
| `Id` | ❌ | WHERE条件として使用（変更不可） |
| `CreatedAt` | ❌ | 更新SQLに含まれない（初期値を維持） |
| `IsCompleted` | ❌ | 更新SQLに含まれない（トグル操作のみで変更） |

#### 更新後の遷移
- `Default.aspx`（一覧画面）にリダイレクト

#### 完了状態のトグル更新

| 項目 | 内容 |
|------|------|
| 操作画面 | Default.aspx / Detail.aspx |
| リポジトリメソッド | `TodoRepository.ToggleComplete(int id)` |
| SQL | `UPDATE TodoItems SET IsCompleted = CASE WHEN IsCompleted = 1 THEN 0 ELSE 1 END WHERE Id = @Id` |

- 完了状態のみを変更する専用メソッド
- 他のフィールドには一切影響しない
- SQL内の `CASE` 式で反転するため、現在値の読み取りは不要

---

### 1.5 Delete（削除）

| 項目 | 内容 |
|------|------|
| 操作画面 | Default.aspx（一覧）/ Detail.aspx（詳細） |
| リポジトリメソッド | `TodoRepository.Delete(int id)` |
| SQL | `DELETE FROM TodoItems WHERE Id = @Id` |

#### 削除の特徴

| 特徴 | 内容 |
|------|------|
| 削除方式 | 物理削除（レコード完全削除） |
| 論理削除 | 未実装 |
| カスケード | なし（関連テーブルなし） |
| 確認ダイアログ | クライアントサイドの `confirm()` で実装 |

#### 削除確認メッセージ

| 画面 | メッセージ |
|------|-----------|
| 一覧 | `このタスクを削除してもよろしいですか？` |
| 詳細 | `本当に削除しますか？` |

#### 削除後の遷移

| 画面 | 遷移先 |
|------|--------|
| 一覧 | 一覧画面を再表示（PostBack内でBindData） |
| 詳細 | `Default.aspx` にリダイレクト |

---

## 2. 状態遷移（完了/未完了のトグル）

### 2.1 状態遷移図

```mermaid
stateDiagram-v2
    [*] --> 未完了: 初期状態(IsCompleted=false)
    未完了 --> 完了: ToggleComplete()
    完了 --> 未完了: ToggleComplete()
    
    note right of 未完了
        IsCompleted = 0
        一覧表示: "未完了"
        詳細表示: "未完了"
        詳細ボタン: "完了にする"
    end note

    note right of 完了
        IsCompleted = 1
        一覧表示: "✔ 完了"
        詳細表示: "完了"
        詳細ボタン: "未完了にする"
    end note
```

### 2.2 トグル操作の画面別動作

| 画面 | UIコンポーネント | 操作後の動作 |
|------|----------------|-------------|
| 一覧 | `LinkButton`（`lnkToggle`） | `ToggleComplete` 実行後、`BindData()` で一覧再表示 |
| 詳細 | `Button`（`btnToggle`） | `ToggleComplete` 実行後、`LoadItem()` で詳細再表示 |

### 2.3 完了状態によるフィルタリング

| フィルタ | 表示対象 |
|---------|---------|
| すべて | `IsCompleted = 0` および `IsCompleted = 1` |
| 未完了 | `IsCompleted = 0` のみ |
| 完了済み | `IsCompleted = 1` のみ |

---

## 3. デフォルト値とバリデーション

### 3.1 デフォルト値一覧

| レイヤー | フィールド | デフォルト値 | 設定箇所 |
|---------|-----------|-------------|---------|
| C#モデル | `CreatedAt` | `DateTime.Now` | `TodoItem` コンストラクタ |
| C#モデル | `Priority` | `Priority.Medium` (1) | `TodoItem` コンストラクタ |
| C#モデル | `IsCompleted` | `false` | `TodoItem` コンストラクタ |
| C#モデル | `DueDate` | `null` | C#デフォルト（Nullable） |
| C#モデル | `Description` | `null` | C#デフォルト |
| データベース | `Priority` | `1`（Medium） | DDLの `DEFAULT 1` |
| データベース | `IsCompleted` | `0`（false） | DDLの `DEFAULT 0` |
| UI（編集画面） | 優先度 | 「中」（`Value="1"`, `Selected="True"`） | Edit.aspx の DropDownList |

### 3.2 バリデーション一覧

| フィールド | バリデーション | 種別 | エラーメッセージ |
|-----------|-------------|------|----------------|
| タイトル | 必須入力 | `RequiredFieldValidator`（サーバー＆クライアント） | `タイトルは必須です。` |
| タイトル | トリム処理 | コードビハインド | - |
| 説明 | トリム処理 | コードビハインド | - |
| 期限日時 | 日付パース | `DateTime.TryParse`（失敗時はnull） | なし（エラーにならない） |
| 優先度 | 型変換 | `int.Parse` + キャスト | なし（DropDownListで選択制限） |
| ID（詳細画面） | 数値チェック | `int.TryParse`（失敗時はリダイレクト） | なし（一覧にリダイレクト） |
| ID（編集画面） | 存在チェック | `GetById` がnull時リダイレクト | なし（一覧にリダイレクト） |

### 3.3 入力制約

| フィールド | UI入力コントロール | 制約 |
|-----------|-----------------|------|
| タイトル | `TextBox`（SingleLine） | 文字数制限なし（UI/DB層ともに） |
| 説明 | `TextBox`（MultiLine, Rows=5） | 文字数制限なし |
| 期限日時 | `TextBox`（`type="datetime-local"`） | ブラウザの日時ピッカーによる入力 |
| 優先度 | `DropDownList` | 低(0)/中(1)/高(2)の3択 |
