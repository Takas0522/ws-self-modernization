# システム要件 - UI

## 1. 画面一覧

| # | 画面名 | ファイル | ページタイトル | URL | 概要 |
|---|--------|---------|-------------|-----|------|
| 1 | ToDo一覧 | `Default.aspx` | `ToDo一覧` | `/Default.aspx` | タスク一覧の表示・フィルタ・ソート・削除・完了切替 |
| 2 | ToDo詳細 | `Detail.aspx` | `ToDo詳細` | `/Detail.aspx?id={id}` | タスクの詳細情報の表示 |
| 3 | タスク追加 | `Edit.aspx` | `タスク追加` | `/Edit.aspx` | 新規タスクの作成 |
| 4 | タスク編集 | `Edit.aspx` | `タスク編集` | `/Edit.aspx?id={id}` | 既存タスクの編集 |

> **注記**: タスク追加とタスク編集は同一の物理ファイル（`Edit.aspx`）であり、クエリ文字列 `id` の有無で動作が切り替わる。

---

## 2. 画面遷移図

```mermaid
stateDiagram-v2
    [*] --> ToDo一覧

    ToDo一覧 --> タスク追加 : 「新規タスク追加」リンク
    ToDo一覧 --> ToDo詳細 : タイトルリンク押下
    
    タスク追加 --> ToDo一覧 : 保存完了 / キャンセル
    
    ToDo詳細 --> タスク編集 : 「編集」ボタン
    ToDo詳細 --> ToDo一覧 : 「一覧に戻る」リンク / 削除完了
    
    タスク編集 --> ToDo一覧 : 保存完了
    タスク編集 --> ToDo詳細 : キャンセル（編集時）

    note right of ToDo一覧
        ・完了/未完了トグル（画面内操作）
        ・タスク削除（確認ダイアログ後）
        ・フィルタ/ソート変更（PostBack）
    end note

    note right of ToDo詳細
        ・完了/未完了トグル（画面内操作）
        ・タスク削除（確認ダイアログ後→一覧へ）
    end note
```

---

## 3. マスターページ構成

### `Site.Master`

マスターページは全画面で共通のレイアウトを提供する。

```mermaid
graph TB
    subgraph "Site.Master レイアウト"
        direction TB
        HTML["&lt;html lang='ja'&gt;"]
        HEAD["&lt;head&gt;<br/>meta charset=utf-8<br/>meta viewport<br/>title: ToDoアプリ<br/>Site.css<br/>HeadContent プレースホルダ"]
        BODY["&lt;body&gt;"]
        FORM["&lt;form id='form1' runat='server'&gt;"]
        HEADER["&lt;header&gt;<br/>h1: ToDoアプリ（Default.aspxへのリンク）"]
        MAIN["&lt;main&gt;<br/>MainContent プレースホルダ"]
        FOOTER["&lt;footer&gt;<br/>© {年} ToDoアプリ"]
    end
    HTML --> HEAD
    HTML --> BODY
    BODY --> FORM
    FORM --> HEADER
    FORM --> MAIN
    FORM --> FOOTER
```

#### ContentPlaceHolder

| プレースホルダID | 配置場所 | 用途 |
|----------------|---------|------|
| `HeadContent` | `<head>` 内 | ページ固有のヘッダーコンテンツ（未使用） |
| `MainContent` | `<main>` 内 | ページ固有のメインコンテンツ |

---

## 4. 各画面のレイアウト構成

### 4.1 ToDo一覧（Default.aspx）

```
┌──────────────────────────────────────┐
│ [header] ToDoアプリ                  │
├──────────────────────────────────────┤
│ h2: ToDo一覧                        │
│                                      │
│ [新規タスク追加] リンクボタン         │
│                                      │
│ ┌─── フィルタ ──────────────────┐    │
│ │ [状態▼] [優先度▼] [フィルター] │    │
│ └───────────────────────────────┘    │
│ ┌─── ソート ────────────────────┐    │
│ │ [ソート項目▼] [昇順/降順▼]    │    │
│ └───────────────────────────────┘    │
│                                      │
│ ┌──────── テーブル ─────────────┐    │
│ │ タイトル │ 期限 │優先度│状態│操作│ │
│ │─────────┼──────┼────┼────┼────│ │
│ │ リンク   │日付  │ 低  │切替│削除│ │
│ │ ...      │...   │ ... │... │... │ │
│ └──────────────────────────────┘    │
│                                      │
│ （タスク0件時: 「タスクがありません。」│
│  パネル表示、テーブル非表示）         │
├──────────────────────────────────────┤
│ [footer] © 年 ToDoアプリ            │
└──────────────────────────────────────┘
```

### 4.2 ToDo詳細（Detail.aspx）

```
┌──────────────────────────────────────┐
│ [header] ToDoアプリ                  │
├──────────────────────────────────────┤
│ h2: ToDo詳細                        │
│                                      │
│ タイトル:   {値}                     │
│ 説明:       {値}                     │
│ 作成日時:   {値}                     │
│ 期限日時:   {値}                     │
│ 優先度:     {バッジ}                 │
│ 状態:       {値}                     │
│                                      │
│ ┌─── アクションバー ────────────┐    │
│ │ [編集] [完了にする] [削除]     │    │
│ │                  [一覧に戻る]  │    │
│ └───────────────────────────────┘    │
├──────────────────────────────────────┤
│ [footer] © 年 ToDoアプリ            │
└──────────────────────────────────────┘
```

### 4.3 タスク追加/編集（Edit.aspx）

```
┌──────────────────────────────────────┐
│ [header] ToDoアプリ                  │
├──────────────────────────────────────┤
│ h2: タスク追加 / タスク編集          │
│                                      │
│ [バリデーションサマリー]             │
│                                      │
│ タイトル:  [________________]        │
│            ※必須入力                 │
│                                      │
│ 説明:      [________________]        │
│            [                ]        │
│            （複数行テキスト）         │
│                                      │
│ 期限日時:  [____datetime-local____]  │
│                                      │
│ 優先度:    [低 / 中 / 高 ▼]         │
│            （デフォルト: 中）         │
│                                      │
│ [保存] [キャンセル]                  │
├──────────────────────────────────────┤
│ [footer] © 年 ToDoアプリ            │
└──────────────────────────────────────┘
```

---

## 5. UIコンポーネント一覧

### 5.1 一覧画面のコンポーネント

| コンポーネント | 型 | ID | 用途 |
|-------------|-----|-----|------|
| ステータスフィルタ | `DropDownList` | `ddlStatusFilter` | 完了状態でフィルタ（AutoPostBack） |
| 優先度フィルタ | `DropDownList` | `ddlPriorityFilter` | 優先度でフィルタ（AutoPostBack） |
| フィルターボタン | `Button` | `btnFilter` | フィルタ実行ボタン |
| ソートフィールド | `DropDownList` | `ddlSortField` | ソート項目の選択（AutoPostBack） |
| ソート方向 | `DropDownList` | `ddlSortDirection` | 昇順/降順の切替（AutoPostBack） |
| 空表示パネル | `Panel` | `pnlEmpty` | タスク0件時のメッセージ表示 |
| タスク一覧 | `Repeater` | `rptTodos` | タスクのテーブル表示 |
| 完了切替リンク | `LinkButton` | `lnkToggle`（テンプレート内） | 完了/未完了の切替 |
| 削除リンク | `LinkButton` | `lnkDelete`（テンプレート内） | タスクの削除（確認ダイアログ付き） |

### 5.2 詳細画面のコンポーネント

| コンポーネント | 型 | ID | 用途 |
|-------------|-----|-----|------|
| タイトル | `Label` | `lblTitle` | タスクタイトルの表示 |
| 説明 | `Label` | `lblDescription` | タスク説明の表示 |
| 作成日時 | `Label` | `lblCreatedAt` | 作成日時の表示 |
| 期限日時 | `Label` | `lblDueDate` | 期限日時の表示 |
| 優先度 | `Label` | `lblPriority` | 優先度の表示（バッジスタイル） |
| 状態 | `Label` | `lblStatus` | 完了/未完了の表示 |
| 編集ボタン | `Button` | `btnEdit` | 編集画面への遷移 |
| 完了切替ボタン | `Button` | `btnToggle` | 完了/未完了の切替 |
| 削除ボタン | `Button` | `btnDelete` | タスクの削除（確認ダイアログ付き） |

### 5.3 編集画面のコンポーネント

| コンポーネント | 型 | ID | 用途 |
|-------------|-----|-----|------|
| ページタイトル | `Literal` | `PageTitle` | 動的タイトル表示 |
| バリデーションサマリー | `ValidationSummary` | `ValidationSummary1` | バリデーションエラー一覧 |
| タイトル入力 | `TextBox` | `txtTitle` | タスクタイトル入力 |
| タイトル必須検証 | `RequiredFieldValidator` | `rfvTitle` | タイトルの必須チェック |
| 説明入力 | `TextBox` | `txtDescription` | タスク説明入力（MultiLine, Rows=5） |
| 期限日時入力 | `TextBox` | `txtDueDate` | 期限日時入力（`type="datetime-local"`） |
| 優先度選択 | `DropDownList` | `ddlPriority` | 優先度の選択 |
| 保存ボタン | `Button` | `btnSave` | タスクの保存 |
| キャンセルボタン | `Button` | `btnCancel` | 操作のキャンセル（`CausesValidation="false"`） |

---

## 6. ルーティング/ナビゲーション構造

### 6.1 URL構造

```mermaid
graph LR
    A["Default.aspx"] -->|"?id={id}"| B["Detail.aspx?id={id}"]
    A -->|"クエリなし"| C["Edit.aspx"]
    B -->|"?id={id}"| D["Edit.aspx?id={id}"]
    C -->|"リダイレクト"| A
    D -->|"リダイレクト"| A
    B -->|"削除後リダイレクト"| A
```

### 6.2 ナビゲーションリンク

| 遷移元 | 遷移先 | トリガー | 方式 |
|--------|--------|---------|------|
| ヘッダー（全画面共通） | `Default.aspx` | ヘッダーのアプリ名リンク | HTMLアンカー |
| 一覧 | `Edit.aspx` | 「新規タスク追加」リンク | HTMLアンカー |
| 一覧 | `Detail.aspx?id={id}` | タイトルのリンク | HTMLアンカー（Eval） |
| 詳細 | `Edit.aspx?id={id}` | 「編集」ボタン | `Response.Redirect` |
| 詳細 | `Default.aspx` | 「一覧に戻る」リンク | HTMLアンカー |
| 詳細 | `Default.aspx` | 削除完了後 | `Response.Redirect` |
| 編集 | `Default.aspx` | 保存完了後 | `Response.Redirect` |
| 編集 | `Detail.aspx?id={id}` | キャンセル（編集時） | `Response.Redirect` |
| 編集 | `Default.aspx` | キャンセル（新規時） | `Response.Redirect` |

### 6.3 クエリ文字列パラメータ

| パラメータ | 使用画面 | 型 | 必須 | 説明 |
|-----------|---------|-----|------|------|
| `id` | `Detail.aspx` | int | 必須（未指定時は一覧にリダイレクト） | 表示対象のタスクID |
| `id` | `Edit.aspx` | int | 任意（未指定時は新規作成モード） | 編集対象のタスクID |
