# テストシナリオ - ビジネスロジック

## 概要

フィルタ・ソートの複合処理、日付フォーマット、バリデーション、表示テキスト変換など、
UIコードビハインドとデータアクセス層にまたがるビジネスロジックに関するテストシナリオ。

### 対象ソースコード
- `src/TodoApp/Data/TodoRepository.cs`
- `src/TodoApp/Default.aspx.cs`（BindData / GetPriorityText）
- `src/TodoApp/Detail.aspx.cs`（LoadItem）
- `src/TodoApp/Edit.aspx.cs`（btnSave_Click）

### 対象要件ドキュメント
- `docs/analyze/business-requirements-features.md` - BR-01〜BR-16
- `docs/analyze/business-requirements-ui-ux.md` - セクション 2（表示フォーマット）、セクション 3（ソート/フィルタリング仕様）
- `docs/analyze/business-requirements-data-lifecycle.md` - セクション 3（デフォルト値とバリデーション）
- `docs/analyze/system-requirements-api.md` - セクション 4（バリデーションルール）
- `docs/analyze/system-requirements-data.md` - セクション 3.4（日付フォーマット）

---

## テストカテゴリ構造

```mermaid
graph TB
    subgraph "ビジネスロジックテスト"
        direction TB
        subgraph "フィルタ・ソート複合テスト"
            TS049["TS-049: フィルタとソートの同時適用"]
            TS050["TS-050: ステータス+優先度の同時フィルタ"]
            TS051["TS-051: 同時フィルタのメモリフィルタ動作"]
            TS052["TS-052: 全フィルタ未指定時の全件表示"]
        end
        subgraph "日付フォーマットテスト"
            TS053["TS-053: DB格納フォーマット"]
            TS054["TS-054: 複数フォーマット読み取り互換"]
        end
        subgraph "バリデーション・入力処理テスト"
            TS055["TS-055: タイトル必須チェック"]
            TS056["TS-056: タイトルTrim処理"]
            TS057["TS-057: 説明Trim処理"]
            TS058["TS-058: 期限日時パース失敗時null"]
            TS059["TS-059: 優先度の型変換"]
        end
        subgraph "表示テキスト変換テスト"
            TS060["TS-060: 優先度テキスト変換"]
            TS061["TS-061: 完了状態表示テキスト"]
            TS062["TS-062: 空Description表示"]
            TS063["TS-063: 空DueDate表示"]
        end
        subgraph "ビジネスルール検証テスト"
            TS064["TS-064: 新規タスクの初期状態"]
            TS065["TS-065: 編集時のCreatedAt不変"]
            TS066["TS-066: 編集時のIsCompleted不変"]
            TS067["TS-067: 物理削除の確認"]
        end
    end
```

---

## フィルタとソートの複合テスト

### TS-049: フィルタとソートの同時適用が正しく動作すること

- **カテゴリ**: ビジネスロジック / フィルタ・ソート複合
- **対象要件**: BR-14（フィルタとソートは同時に適用できる）/ UC-07, UC-08
- **前提条件**: 異なる優先度・完了状態のタスクが5件登録済み
- **テスト手順**:
  1. 以下のテストデータを投入する:
     - タスクA: Priority=High, IsCompleted=false
     - タスクB: Priority=Low, IsCompleted=false
     - タスクC: Priority=Medium, IsCompleted=true
     - タスクD: Priority=High, IsCompleted=true
     - タスクE: Priority=Low, IsCompleted=false
  2. `repository.GetAll(sortField: "priority", sortDirection: "ASC", filter: "incomplete")` を実行する
- **期待結果**: 未完了タスクのみ（タスクB, E, A）が取得され、Priority の昇順（Low→High）で並んでいること
- **優先度**: 高

---

### TS-050: ステータスフィルタと優先度フィルタの同時適用（メモリフィルタ）が正しく動作すること

- **カテゴリ**: ビジネスロジック / フィルタ・ソート複合
- **対象要件**: BR-15（ステータスフィルタと優先度フィルタは同時に適用できる）
- **前提条件**: 異なる優先度・完了状態のタスクが5件登録済み
- **テスト手順**:
  1. テストデータ:
     - タスクA: Priority=High, IsCompleted=false
     - タスクB: Priority=Low, IsCompleted=false
     - タスクC: Priority=High, IsCompleted=true
     - タスクD: Priority=Medium, IsCompleted=false
     - タスクE: Priority=High, IsCompleted=false
  2. BindData ロジックを再現する:
     - ステータスフィルタ="incomplete" を SQL パラメータとして `GetAll` に渡す
     - 取得結果に対して、メモリ上で Priority=High のフィルタを LINQ で適用する
- **期待結果**: 未完了かつ高優先度のタスク（タスクA, E）のみが取得されること
- **優先度**: 高

---

### TS-051: 同時フィルタ適用時にステータスはSQL側、優先度はメモリ側で処理されること

- **カテゴリ**: ビジネスロジック / フィルタ・ソート複合
- **対象要件**: BR-15 / business-requirements-ui-ux セクション3.1（フィルタの組み合わせ動作）
- **前提条件**: テストデータが投入済み
- **テスト手順**:
  1. ステータスフィルタ="completed"、優先度フィルタ="medium" の組み合わせで処理する
  2. `GetAll(filter: "completed")` を実行し、結果をメモリ上で `Priority == Medium` でフィルタする
- **期待結果**: 完了済みかつ優先度 Medium のタスクのみが取得されること
- **優先度**: 中

---

### TS-052: フィルタが全て未指定の場合に全タスクが表示されること

- **カテゴリ**: ビジネスロジック / フィルタ・ソート複合
- **対象要件**: UC-02（タスク一覧を表示する）/ business-requirements-ui-ux セクション3.1
- **前提条件**: タスクが5件登録済み
- **テスト手順**:
  1. ステータスフィルタ=""、優先度フィルタ="" で `GetAll(filter: "")` を実行する
- **期待結果**: 全5件のタスクが取得されること
- **優先度**: 中

---

## 日付フォーマットテスト

---

### TS-053: データベース格納時に日付が "yyyy-MM-dd HH:mm:ss" フォーマットで保存されること

- **カテゴリ**: ビジネスロジック / 日付フォーマット
- **対象要件**: system-requirements-data セクション3.4（日付フォーマット）
- **前提条件**: 空のデータベースが初期化済み
- **テスト手順**:
  1. DueDate を `2025-06-15 14:30:00` に設定したタスクを追加する
  2. SQLite データベースから直接 DueDate カラムの値を読み取る
- **期待結果**: DueDate の格納値が `"2025-06-15 14:30:00"` 形式（yyyy-MM-dd HH:mm:ss）であること
- **優先度**: 中

---

### TS-054: 複数の日付フォーマットでの読み取りが正常に動作すること

- **カテゴリ**: ビジネスロジック / 日付フォーマット
- **対象要件**: system-requirements-data セクション3.4（DateFormats 配列）
- **前提条件**: 空のデータベースが初期化済み
- **テスト手順**:
  1. `"yyyy-MM-dd HH:mm:ss"` 形式の日付文字列を含むレコードを直接DBに挿入する
  2. `GetById` で読み取り、`DateTime` に正しくパースされることを確認する
  3. 同様に ISO 8601 形式のバリエーションでも確認する
- **期待結果**: `DateFormats` 配列に定義された各フォーマット（`"yyyy-MM-dd HH:mm:ss"`, `"o"`, ISO 8601 バリエーション）で格納された日付が正しく `DateTime` に変換されること
- **優先度**: 中

---

## バリデーション・入力処理テスト

---

### TS-055: タイトルが空の場合にバリデーションエラーが発生すること

- **カテゴリ**: ビジネスロジック / バリデーション
- **対象要件**: BR-01（タスクのタイトルは必須入力）/ system-requirements-api セクション4.1
- **前提条件**: 編集画面が表示されていること
- **テスト手順**:
  1. タイトルを空のまま保存操作をシミュレートする
  2. `Page.IsValid` が `false` になることを確認する
- **期待結果**: バリデーションエラー「タイトルは必須です。」が発生し、保存処理が実行されないこと
- **優先度**: 高

---

### TS-056: タイトルの前後空白が Trim されること

- **カテゴリ**: ビジネスロジック / バリデーション
- **対象要件**: business-requirements-data-lifecycle セクション3.2（バリデーション一覧 - タイトルのTrim処理）
- **前提条件**: 空のデータベースが初期化済み
- **テスト手順**:
  1. `Title = "  テストタスク  "` （前後に空白）で TodoItem を生成する
  2. Edit.aspx.cs の btnSave_Click ロジックを再現し、`txtTitle.Text.Trim()` を適用する
  3. タスクを保存し、取得して確認する
- **期待結果**: 保存された Title が `"テストタスク"` であること（前後の空白が除去されている）
- **優先度**: 中

---

### TS-057: 説明の前後空白が Trim されること

- **カテゴリ**: ビジネスロジック / バリデーション
- **対象要件**: business-requirements-data-lifecycle セクション3.2
- **前提条件**: 空のデータベースが初期化済み
- **テスト手順**:
  1. `Description = "  テスト説明  "` で TodoItem を生成する
  2. `Trim()` を適用して保存する
- **期待結果**: 保存された Description が `"テスト説明"` であること
- **優先度**: 低

---

### TS-058: 期限日時のパースに失敗した場合に DueDate が null になること

- **カテゴリ**: ビジネスロジック / バリデーション
- **対象要件**: system-requirements-api セクション4.3（期限日時: DateTime.TryParse でパース、失敗時はnull）/ system-requirements-api セクション5.1
- **前提条件**: なし
- **テスト手順**:
  1. Edit.aspx.cs の btnSave_Click ロジックを再現する
  2. 期限日時入力欄に不正な値（例: "abc", "2025-13-99"）を設定する
  3. `DateTime.TryParse` の結果を確認する
- **期待結果**: `DateTime.TryParse` が `false` を返し、`DueDate` が `null` のまま保存されること。エラーメッセージは表示されないこと
- **優先度**: 中

---

### TS-059: 優先度の型変換が正しく行われること

- **カテゴリ**: ビジネスロジック / バリデーション
- **対象要件**: business-requirements-data-lifecycle セクション3.2（型変換: int.Parse + キャスト）
- **前提条件**: なし
- **テスト手順**:
  1. DropDownList の Value 値 "0", "1", "2" に対して `(Priority)int.Parse(value)` を実行する
- **期待結果**: `"0"` → `Priority.Low`, `"1"` → `Priority.Medium`, `"2"` → `Priority.High` に正しく変換されること
- **優先度**: 中

---

## 表示テキスト変換テスト

---

### TS-060: GetPriorityText で優先度が正しい日本語テキストに変換されること

- **カテゴリ**: ビジネスロジック / 表示テキスト
- **対象要件**: business-requirements-ui-ux セクション2.2（優先度の表示）
- **前提条件**: なし
- **テスト手順**:
  1. `GetPriorityText(Priority.Low)` を実行し、結果を検証する
  2. `GetPriorityText(Priority.Medium)` を実行し、結果を検証する
  3. `GetPriorityText(Priority.High)` を実行し、結果を検証する
- **期待結果**:
  - `Priority.Low` → `"低"`
  - `Priority.Medium` → `"中"`
  - `Priority.High` → `"高"`
- **優先度**: 中

---

### TS-061: 完了状態の表示テキストが正しく切り替わること

- **カテゴリ**: ビジネスロジック / 表示テキスト
- **対象要件**: business-requirements-ui-ux セクション2.3（完了状態の表示）
- **前提条件**: なし
- **テスト手順**:
  1. 未完了タスク（IsCompleted=false）の表示テキストを検証する
  2. 完了タスク（IsCompleted=true）の表示テキストを検証する
- **期待結果**:
  - **一覧画面**: `false` → `"未完了"`, `true` → `"✔ 完了"`
  - **詳細画面**: `false` → `"未完了"`, `true` → `"完了"`
  - **詳細ボタン**: `false` → `"完了にする"`, `true` → `"未完了にする"`
- **優先度**: 中

---

### TS-062: 説明が空/null の場合に詳細画面で "-" が表示されること

- **カテゴリ**: ビジネスロジック / 表示テキスト
- **対象要件**: business-requirements-ui-ux セクション2.4（説明フィールドの空値表示）
- **前提条件**: Description が null のタスクが存在すること
- **テスト手順**:
  1. Description=null のタスクを追加する
  2. Detail.aspx.cs の LoadItem ロジックを再現する: `string.IsNullOrEmpty(item.Description) ? "-" : item.Description`
- **期待結果**: 表示テキストが `"-"` であること
- **優先度**: 低

---

### TS-063: DueDate が null の場合に一覧・詳細画面で "-" が表示されること

- **カテゴリ**: ビジネスロジック / 表示テキスト
- **対象要件**: business-requirements-ui-ux セクション2.1（期限日時（未設定時）: "-"）
- **前提条件**: DueDate が null のタスクが存在すること
- **テスト手順**:
  1. DueDate=null のタスクを追加する
  2. 表示ロジックを再現する: `item.DueDate.HasValue ? item.DueDate.Value.ToString("yyyy/MM/dd HH:mm") : "-"`
- **期待結果**: 表示テキストが `"-"` であること
- **優先度**: 低

---

## ビジネスルール検証テスト

---

### TS-064: 新規タスク追加時の初期状態が正しいこと

- **カテゴリ**: ビジネスロジック / ビジネスルール
- **対象要件**: BR-04, BR-05, BR-06（優先度デフォルト=中、完了状態デフォルト=false、作成日時自動設定）
- **前提条件**: 空のデータベースが初期化済み
- **テスト手順**:
  1. `new TodoItem()` を生成し、Title のみ設定する
  2. `repository.Add(item)` を実行する
  3. `repository.GetAll()` で取得し、保存されたタスクを検証する
- **期待結果**:
  - `Priority` が `Medium` であること
  - `IsCompleted` が `false` であること
  - `CreatedAt` が Add 実行時点に近い値であること
- **優先度**: 高

---

### TS-065: 編集保存時に CreatedAt が変更されないこと

- **カテゴリ**: ビジネスロジック / ビジネスルール
- **対象要件**: BR-07（タスクの作成日時は編集時に変更されない）
- **前提条件**: タスクが1件登録済み
- **テスト手順**:
  1. タスクを追加し、`CreatedAt` の値を記録する
  2. Edit.aspx.cs の保存ロジックを再現する（Update メソッドの SQL は CreatedAt を含まない）
  3. `repository.Update(item)` を実行する
  4. `GetById` で取得し、`CreatedAt` を検証する
- **期待結果**: `CreatedAt` が追加時の値から変更されていないこと
- **優先度**: 高

---

### TS-066: 編集保存時に IsCompleted が変更されないこと

- **カテゴリ**: ビジネスロジック / ビジネスルール
- **対象要件**: BR-08（タスクの完了状態は編集画面から変更できない）
- **前提条件**: 完了済みタスクが1件登録済み
- **テスト手順**:
  1. タスクを追加し、`ToggleComplete` で完了にする
  2. Edit.aspx.cs の保存ロジックを再現する（Update メソッドの SQL は IsCompleted を含まない）
  3. Title を変更して `repository.Update(item)` を実行する
  4. `GetById` で取得し、`IsCompleted` を検証する
- **期待結果**: `IsCompleted` が `true` のままであること（Update で変更されない）
- **優先度**: 高

---

### TS-067: Delete が物理削除であることの確認

- **カテゴリ**: ビジネスロジック / ビジネスルール
- **対象要件**: BR-09（タスクの削除は物理削除である）
- **前提条件**: タスクが1件登録済み
- **テスト手順**:
  1. タスクを追加する
  2. `repository.Delete(id)` を実行する
  3. `repository.GetById(id)` で取得を試みる
  4. データベースのレコード数を確認する
- **期待結果**: `GetById` が `null` を返すこと。レコードがデータベースから完全に削除されていること（論理削除ではない）
- **優先度**: 中
