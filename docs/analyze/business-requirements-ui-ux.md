# ビジネス要件 - UI/UX

## 1. UI/UX要件

### 1.1 レスポンシブ対応

- `meta viewport` による基本的なレスポンシブ対応（`width=device-width, initial-scale=1`）
- 最大幅: `900px`（`body` の `max-width`）
- 左右パディング: `16px`
- フィルタ領域は `flex-wrap: wrap` で折り返し対応

### 1.2 フォントと配色

| 要素 | スタイル |
|------|---------|
| フォントファミリー | `-apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif` |
| 本文テキスト色 | `#333` |
| 背景色 | `#f9f9f9` |
| 行間 | `1.6` |
| リンク色 | `#007bff` |
| ヘッダー下線色 | `#007bff`（2px solid） |
| フッターテキスト色 | `#888` |

### 1.3 CSSフレームワーク

- CSSフレームワークは使用していない（仕様要件に基づくプレーンCSS）
- `Site.css` に全スタイルを集約

---

## 2. 表示フォーマット

### 2.1 日付フォーマット

| 画面 | フィールド | フォーマット | 例 |
|------|-----------|-------------|-----|
| 一覧 | 期限日時 | `yyyy/MM/dd` | `2025/01/15` |
| 一覧 | 期限日時（未設定時） | `-` | `-` |
| 詳細 | 作成日時 | `yyyy/MM/dd HH:mm` | `2025/01/10 14:30` |
| 詳細 | 期限日時 | `yyyy/MM/dd HH:mm` | `2025/01/15 09:00` |
| 詳細 | 期限日時（未設定時） | `-` | `-` |
| 編集（入力） | 期限日時 | `yyyy-MM-ddTHH:mm` | `2025-01-15T09:00` |

### 2.2 優先度の表示

#### 一覧画面での表示

| 優先度 | 表示テキスト | CSSクラス | テキスト色 |
|--------|------------|----------|-----------|
| Low | 低 | `priority-low` | `#28a745`（緑） |
| Medium | 中 | `priority-medium` | `#fd7e14`（橙） |
| High | 高 | `priority-high` | `#dc3545`（赤） |

- フォントウェイト: `600`（太字）

#### 詳細画面での表示

| 優先度 | 表示テキスト | CSSクラス | 背景色 |
|--------|------------|----------|--------|
| Low | 低 | `badge badge-low` | `#28a745`（緑） |
| Medium | 中 | `badge badge-medium` | `#fd7e14`（橙） |
| High | 高 | `badge badge-high` | `#dc3545`（赤） |

- バッジスタイル: `border-radius: 12px`, `padding: 2px 8px`, テキスト色 `#fff`

#### 編集画面での表示

| 選択肢テキスト | Value属性 |
|-------------|-----------|
| 低 | `0` |
| 中 | `1`（デフォルト選択） |
| 高 | `2` |

### 2.3 完了状態の表示

#### 一覧画面

| 状態 | 表示テキスト | トリガー |
|------|------------|---------|
| 未完了 | `未完了` | LinkButton押下で完了に切替 |
| 完了 | `✔ 完了` | LinkButton押下で未完了に切替 |

#### 詳細画面

| 状態 | 状態表示テキスト | ボタンテキスト |
|------|---------------|-------------|
| 未完了 | `未完了` | `完了にする` |
| 完了 | `完了` | `未完了にする` |

### 2.4 説明フィールドの空値表示

| 画面 | 値が空/null時の表示 |
|------|-------------------|
| 詳細 | `-`（ハイフン） |

---

## 3. ソート/フィルタリング仕様

### 3.1 フィルタリング

#### ステータスフィルタ

| 選択肢テキスト | Value属性 | 動作 |
|-------------|-----------|------|
| すべて | `""`（空文字） | フィルタなし |
| 未完了 | `incomplete` | `IsCompleted = 0` のタスクのみ表示 |
| 完了済み | `completed` | `IsCompleted = 1` のタスクのみ表示 |

#### 優先度フィルタ

| 選択肢テキスト | Value属性 | 動作 |
|-------------|-----------|------|
| すべての優先度 | `""`（空文字） | フィルタなし |
| 低 | `low` | `Priority = Low(0)` のタスクのみ表示 |
| 中 | `medium` | `Priority = Medium(1)` のタスクのみ表示 |
| 高 | `high` | `Priority = High(2)` のタスクのみ表示 |

#### フィルタの組み合わせ動作

| ステータス | 優先度 | リポジトリのfilterパラメータ | メモリフィルタ |
|-----------|--------|-------------------------|-------------|
| 未指定 | 未指定 | `null`/`""` | なし |
| 指定あり | 未指定 | ステータス値 | なし |
| 未指定 | 指定あり | 優先度値 | なし |
| 指定あり | 指定あり | ステータス値 | 優先度でLINQ Where |

#### フィルタ適用方式

- `AutoPostBack="true"` により、DropDownList の選択変更で即時PostBack
- 「フィルター」ボタン（`btnFilter`）も同一のイベントハンドラ `Filter_Changed` を呼び出し

### 3.2 ソート

#### ソート項目

| 選択肢テキスト | Value属性 | ORDER BY |
|-------------|-----------|----------|
| 作成日時 | `createdAt` | `CreatedAt DESC`（方向固定） |
| 優先度 | `priority` | `Priority {ASC\|DESC}` |
| 期限日時 | `duedate` | `DueDate {ASC\|DESC}` |

#### ソート方向

| 選択肢テキスト | Value属性 |
|-------------|-----------|
| 昇順 | `ASC` |
| 降順 | `DESC` |

#### ソート適用方式

- `AutoPostBack="true"` により、DropDownList の選択変更で即時PostBack

---

## 4. ユーザーインタラクションフロー

### 4.1 タスク新規作成フロー

```mermaid
sequenceDiagram
    actor User as ユーザー
    participant List as 一覧画面
    participant Edit as 編集画面(新規)
    participant DB as データベース

    User->>List: 「新規タスク追加」リンクをクリック
    List->>Edit: Edit.aspx にナビゲート
    Edit-->>User: 空のフォームを表示（タイトル:タスク追加、優先度:中）
    User->>Edit: タイトル・説明・期限・優先度を入力
    User->>Edit: 「保存」ボタンをクリック
    Edit->>Edit: バリデーションチェック
    alt タイトル未入力
        Edit-->>User: エラーメッセージ「タイトルは必須です。」
    else バリデーション通過
        Edit->>DB: INSERT（新規タスク）
        Edit->>List: Default.aspx にリダイレクト
        List-->>User: 更新された一覧を表示
    end
```

### 4.2 タスク編集フロー

```mermaid
sequenceDiagram
    actor User as ユーザー
    participant Detail as 詳細画面
    participant Edit as 編集画面(編集)
    participant DB as データベース

    User->>Detail: 「編集」ボタンをクリック
    Detail->>Edit: Edit.aspx?id={id} にリダイレクト
    Edit->>DB: GetById(id) で既存データ取得
    Edit-->>User: 既存値が入力済みのフォームを表示
    User->>Edit: 内容を変更
    User->>Edit: 「保存」ボタンをクリック
    Edit->>DB: UPDATE（タイトル、説明、期限、優先度のみ）
    Edit->>Detail: Default.aspx にリダイレクト
```

### 4.3 タスク削除フロー

```mermaid
sequenceDiagram
    actor User as ユーザー
    participant Page as 一覧/詳細画面
    participant Browser as ブラウザ
    participant DB as データベース

    User->>Page: 「削除」ボタンをクリック
    Page->>Browser: confirm() ダイアログ表示
    alt キャンセル
        Browser-->>Page: 何もしない
    else OK
        Page->>DB: DELETE FROM TodoItems WHERE Id = @Id
        Page->>Page: 一覧画面にリダイレクト/再表示
    end
```

### 4.4 完了状態トグルフロー

```mermaid
sequenceDiagram
    actor User as ユーザー
    participant Page as 一覧/詳細画面
    participant DB as データベース

    User->>Page: 完了切替ボタンをクリック
    Page->>DB: UPDATE IsCompleted = CASE反転
    Page->>Page: 画面を再表示（バインド/ロード）
    Page-->>User: 更新された状態を表示
```

---

## 5. ボタンスタイル仕様

| ボタン種別 | CSSクラス | 背景色 | ホバー色 | テキスト色 |
|-----------|----------|--------|---------|-----------|
| プライマリ | `btn btn-primary` | `#007bff` | `#0056b3` | `#fff` |
| 成功 | `btn btn-success` | `#28a745` | `#1e7e34` | `#fff` |
| 危険 | `btn btn-danger` | `#dc3545` | `#bd2130` | `#fff` |
| セカンダリ | `btn btn-secondary` | `#6c757d` | `#545b62` | `#fff` |

### 各画面でのボタン配置

| 画面 | ボタン | CSSクラス |
|------|--------|----------|
| 一覧 | 新規タスク追加 | `btn`（リンク） |
| 詳細 | 編集 | `btn btn-primary` |
| 詳細 | 完了にする/未完了にする | `btn btn-success` |
| 詳細 | 削除 | `btn btn-danger` |
| 編集 | 保存 | `btn btn-primary` |
| 編集 | キャンセル | `btn btn-secondary` |
