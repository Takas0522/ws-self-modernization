# テストシナリオ - データアクセス層

## 概要

TodoRepository クラスの全6メソッド（GetAll, GetById, Add, Update, Delete, ToggleComplete）に関するテストシナリオ。
CRUD操作、完了状態トグル、フィルタリング、ソートを網羅的に検証する。

### 対象ソースコード
- `src/TodoApp/Data/TodoRepository.cs`

### 対象要件ドキュメント
- `docs/analyze/system-requirements-data.md` - セクション 2（データアクセスパターン）、セクション 5（フィルタリング・ソート）
- `docs/analyze/system-requirements-api.md` - セクション 2（データアクセス層メソッド詳細）
- `docs/analyze/business-requirements-features.md` - UC-01〜UC-08、BR-01〜BR-16
- `docs/analyze/business-requirements-data-lifecycle.md` - セクション 1（CRUD操作の詳細）

---

## テストカテゴリ構造

```mermaid
graph TB
    subgraph "データアクセス層テスト"
        direction TB
        subgraph "Add テスト"
            TS011["TS-011: 全フィールド指定で正常追加"]
            TS012["TS-012: 任意フィールド省略"]
            TS013["TS-013: CreatedAt自動設定"]
            TS014["TS-014: IsCompleted初期値false"]
        end
        subgraph "GetById テスト"
            TS015["TS-015: 存在するID"]
            TS016["TS-016: 存在しないID"]
            TS017["TS-017: 全フィールドマッピング"]
        end
        subgraph "GetAll テスト"
            TS018["TS-018: デフォルト全件取得"]
            TS019["TS-019: 空テーブル"]
            TS020["TS-020: 複数件取得"]
        end
        subgraph "Update テスト"
            TS021["TS-021: 正常更新"]
            TS022["TS-022: CreatedAt非更新"]
            TS023["TS-023: IsCompleted非更新"]
            TS024["TS-024: Description null更新"]
            TS025["TS-025: DueDate null更新"]
            TS026["TS-026: 存在しないID"]
        end
        subgraph "Delete テスト"
            TS027["TS-027: 正常削除"]
            TS028["TS-028: 削除後取得不可"]
            TS029["TS-029: 存在しないID"]
        end
        subgraph "ToggleComplete テスト"
            TS030["TS-030: 未完了→完了"]
            TS031["TS-031: 完了→未完了"]
            TS032["TS-032: 他フィールド不変"]
            TS033["TS-033: 存在しないID"]
        end
        subgraph "フィルタ テスト"
            TS034["TS-034: completed"]
            TS035["TS-035: incomplete"]
            TS036["TS-036: low"]
            TS037["TS-037: medium"]
            TS038["TS-038: high"]
            TS039["TS-039: 空文字列"]
            TS040["TS-040: null"]
            TS041["TS-041: 該当なし"]
        end
        subgraph "ソート テスト"
            TS042["TS-042: priority ASC"]
            TS043["TS-043: priority DESC"]
            TS044["TS-044: duedate ASC"]
            TS045["TS-045: duedate DESC"]
            TS046["TS-046: createdAt 常にDESC"]
            TS047["TS-047: デフォルトソート"]
            TS048["TS-048: 不明なsortField"]
        end
    end
```

---

## CRUD操作テスト

### Add（タスク追加）

---

### TS-011: Add - 全フィールド指定で正常にタスクが追加されること

- **カテゴリ**: データアクセス / Add
- **対象要件**: UC-01（タスクを追加する）/ system-requirements-api セクション2.1 Add
- **前提条件**: 空のデータベースが初期化済み
- **テスト手順**:
  1. `TodoItem` を全フィールド設定して生成する（Title="テストタスク", Description="テスト説明", DueDate=明日, Priority=High）
  2. `repository.Add(item)` を実行する
  3. `repository.GetAll()` で取得し、追加したタスクが存在することを確認する
- **期待結果**: タスクが正常にデータベースに保存され、GetAll で取得できること。Title, Description, DueDate, Priority が入力値と一致すること
- **優先度**: 高

---

### TS-012: Add - 任意フィールド（Description, DueDate）を省略して正常に追加できること

- **カテゴリ**: データアクセス / Add
- **対象要件**: UC-01 / BR-02, BR-03
- **前提条件**: 空のデータベースが初期化済み
- **テスト手順**:
  1. `TodoItem` を Title と Priority のみ設定して生成する（Description=null, DueDate=null）
  2. `repository.Add(item)` を実行する
  3. `repository.GetAll()` で取得し、追加したタスクを確認する
- **期待結果**: タスクが正常に保存される。Description が `null`、DueDate が `null` で取得されること
- **優先度**: 高

---

### TS-013: Add - CreatedAt が Add メソッド内で DateTime.Now に上書きされること

- **カテゴリ**: データアクセス / Add
- **対象要件**: BR-06（タスクの作成日時はタスク追加時に自動設定される）
- **前提条件**: 空のデータベースが初期化済み
- **テスト手順**:
  1. `TodoItem` を生成し、`CreatedAt` に過去の日時（例: 2020-01-01）を明示的に設定する
  2. テスト実行前の `DateTime.Now` を記録する
  3. `repository.Add(item)` を実行する
  4. `repository.GetAll()` で取得し、`CreatedAt` を確認する
- **期待結果**: `CreatedAt` が明示的に設定した過去の日時ではなく、Add 実行時点の `DateTime.Now` に近い値であること
- **優先度**: 高

---

### TS-014: Add - IsCompleted がデフォルト値 false で保存されること

- **カテゴリ**: データアクセス / Add
- **対象要件**: BR-05（タスクの完了状態のデフォルトは「未完了」）
- **前提条件**: 空のデータベースが初期化済み
- **テスト手順**:
  1. `TodoItem` を生成する（IsCompleted はコンストラクタで false）
  2. `repository.Add(item)` を実行する
  3. 追加したタスクを `GetById` で取得する
- **期待結果**: `IsCompleted` が `false` であること
- **優先度**: 高

---

### GetById（ID指定取得）

---

### TS-015: GetById - 存在するIDを指定して正常にタスクが取得できること

- **カテゴリ**: データアクセス / GetById
- **対象要件**: UC-03（タスクの詳細を表示する）/ system-requirements-api セクション2.1 GetById
- **前提条件**: タスクが1件以上登録済み
- **テスト手順**:
  1. `repository.Add(item)` でタスクを追加する
  2. `repository.GetAll()` で追加したタスクのIDを取得する
  3. `repository.GetById(id)` を実行する
- **期待結果**: `null` でないこと。取得したタスクのプロパティが追加時の値と一致すること
- **優先度**: 高

---

### TS-016: GetById - 存在しないIDを指定した場合 null が返却されること

- **カテゴリ**: データアクセス / GetById
- **対象要件**: system-requirements-api セクション2.1 GetById（見つからない場合は null）
- **前提条件**: 空のデータベースが初期化済み
- **テスト手順**:
  1. 存在しないID（例: 99999）を指定して `repository.GetById(99999)` を実行する
- **期待結果**: 戻り値が `null` であること
- **優先度**: 高

---

### TS-017: GetById - 全フィールドが正確にマッピングされること

- **カテゴリ**: データアクセス / GetById
- **対象要件**: system-requirements-data セクション2.1 / business-requirements-data-lifecycle セクション1.3
- **前提条件**: 空のデータベースが初期化済み
- **テスト手順**:
  1. 全フィールドを明示的に設定した `TodoItem` を追加する（Title="マッピングテスト", Description="説明テスト", DueDate=2025-06-15, Priority=High, IsCompleted=false）
  2. `GetAll()` でIDを取得し、`GetById(id)` を実行する
  3. 各フィールドの値を検証する
- **期待結果**: Id, Title, Description, CreatedAt, DueDate, Priority, IsCompleted の全フィールドが正確に取得されること
- **優先度**: 高

---

### GetAll（全件取得）

---

### TS-018: GetAll - デフォルトパラメータで全件取得できること

- **カテゴリ**: データアクセス / GetAll
- **対象要件**: UC-02（タスク一覧を表示する）/ system-requirements-api セクション2.1 GetAll
- **前提条件**: タスクが複数件登録済み
- **テスト手順**:
  1. 3件のタスクを追加する
  2. `repository.GetAll()` をデフォルトパラメータで実行する
- **期待結果**: 3件のタスクが取得されること。デフォルトソート（CreatedAt DESC）で並んでいること
- **優先度**: 高

---

### TS-019: GetAll - 空テーブルの場合に空のリストが返却されること

- **カテゴリ**: データアクセス / GetAll
- **対象要件**: UC-02（代替フロー：タスクが0件）
- **前提条件**: 空のデータベースが初期化済み（テーブルは存在するがレコードなし）
- **テスト手順**:
  1. `repository.GetAll()` を実行する
- **期待結果**: 空の `List<TodoItem>`（Count == 0）が返却されること。`null` ではないこと
- **優先度**: 高

---

### TS-020: GetAll - 複数件のデータが全て正しく取得されること

- **カテゴリ**: データアクセス / GetAll
- **対象要件**: UC-02
- **前提条件**: 空のデータベースが初期化済み
- **テスト手順**:
  1. 異なるプロパティを持つ5件のタスクを追加する
  2. `repository.GetAll()` を実行する
  3. 取得件数と各タスクの内容を検証する
- **期待結果**: 5件のタスクが取得され、各タスクのプロパティが追加時の値と一致すること
- **優先度**: 中

---

### Update（タスク更新）

---

### TS-021: Update - Title, Description, DueDate, Priority が正常に更新されること

- **カテゴリ**: データアクセス / Update
- **対象要件**: UC-04（タスクを編集する）/ system-requirements-api セクション2.1 Update
- **前提条件**: タスクが1件登録済み
- **テスト手順**:
  1. タスクを1件追加する
  2. 追加したタスクを取得し、Title="更新後タイトル", Description="更新後説明", DueDate=来月, Priority=Low に変更する
  3. `repository.Update(item)` を実行する
  4. `repository.GetById(id)` で更新後のタスクを取得する
- **期待結果**: Title, Description, DueDate, Priority が更新後の値と一致すること
- **優先度**: 高

---

### TS-022: Update - CreatedAt が更新されないこと

- **カテゴリ**: データアクセス / Update
- **対象要件**: BR-07（タスクの作成日時は編集時に変更されない）
- **前提条件**: タスクが1件登録済み
- **テスト手順**:
  1. タスクを1件追加する
  2. 追加したタスクを取得し、元の `CreatedAt` を記録する
  3. Title を変更して `repository.Update(item)` を実行する
  4. `repository.GetById(id)` で更新後のタスクを取得する
- **期待結果**: `CreatedAt` が更新前と同じ値であること
- **優先度**: 高

---

### TS-023: Update - IsCompleted が更新されないこと

- **カテゴリ**: データアクセス / Update
- **対象要件**: BR-08（タスクの完了状態は編集画面から変更できない）
- **前提条件**: タスクが1件登録済み
- **テスト手順**:
  1. タスクを1件追加する（IsCompleted=false）
  2. タスクを取得し、IsCompleted=true に変更して `repository.Update(item)` を実行する
  3. `repository.GetById(id)` で更新後のタスクを取得する
- **期待結果**: `IsCompleted` が `false` のままであること（Update の SQL に IsCompleted が含まれないため）
- **優先度**: 高

---

### TS-024: Update - Description を null に更新できること

- **カテゴリ**: データアクセス / Update
- **対象要件**: system-requirements-api セクション2.1 Update（NULL処理）
- **前提条件**: Description が設定されたタスクが1件登録済み
- **テスト手順**:
  1. Description="初期説明" でタスクを1件追加する
  2. タスクを取得し、Description=null に設定して `repository.Update(item)` を実行する
  3. `repository.GetById(id)` で更新後のタスクを取得する
- **期待結果**: `Description` が `null` で取得されること
- **優先度**: 中

---

### TS-025: Update - DueDate を null に更新できること

- **カテゴリ**: データアクセス / Update
- **対象要件**: system-requirements-api セクション2.1 Update（NULL処理）
- **前提条件**: DueDate が設定されたタスクが1件登録済み
- **テスト手順**:
  1. DueDate=明日 でタスクを1件追加する
  2. タスクを取得し、DueDate=null に設定して `repository.Update(item)` を実行する
  3. `repository.GetById(id)` で更新後のタスクを取得する
- **期待結果**: `DueDate` が `null` で取得されること
- **優先度**: 中

---

### TS-026: Update - 存在しないIDを指定した場合にエラーが発生しないこと

- **カテゴリ**: データアクセス / Update
- **対象要件**: system-requirements-api セクション5.2（未実装のエラーハンドリング）
- **前提条件**: 空のデータベースが初期化済み
- **テスト手順**:
  1. 存在しないID（例: 99999）を持つ `TodoItem` を作成する
  2. `repository.Update(item)` を実行する
- **期待結果**: 例外がスローされないこと（SQL UPDATE は WHERE 条件に合致するレコードがなくても正常終了する）
- **優先度**: 中

---

### Delete（タスク削除）

---

### TS-027: Delete - 指定IDのタスクが正常に削除されること

- **カテゴリ**: データアクセス / Delete
- **対象要件**: UC-05（タスクを削除する）/ BR-09（物理削除）
- **前提条件**: タスクが1件以上登録済み
- **テスト手順**:
  1. タスクを1件追加する
  2. 追加したタスクのIDを取得する
  3. `repository.Delete(id)` を実行する
  4. `repository.GetAll()` で全件取得する
- **期待結果**: 削除したタスクが取得結果に含まれないこと
- **優先度**: 高

---

### TS-028: Delete - 削除後に GetById で null が返却されること

- **カテゴリ**: データアクセス / Delete
- **対象要件**: UC-05 / BR-09
- **前提条件**: タスクが1件登録済み
- **テスト手順**:
  1. タスクを1件追加する
  2. 追加したタスクのIDを取得する
  3. `repository.Delete(id)` を実行する
  4. `repository.GetById(id)` を実行する
- **期待結果**: `GetById` の戻り値が `null` であること（物理削除されている）
- **優先度**: 高

---

### TS-029: Delete - 存在しないIDを指定した場合にエラーが発生しないこと

- **カテゴリ**: データアクセス / Delete
- **対象要件**: system-requirements-api セクション5.2（未実装のエラーハンドリング）
- **前提条件**: 空のデータベースが初期化済み
- **テスト手順**:
  1. 存在しないID（例: 99999）を指定して `repository.Delete(99999)` を実行する
- **期待結果**: 例外がスローされないこと
- **優先度**: 中

---

## 完了状態トグルテスト

---

### TS-030: ToggleComplete - 未完了のタスクが完了に切り替わること

- **カテゴリ**: データアクセス / ToggleComplete
- **対象要件**: UC-06（タスクの完了状態を切り替える）/ BR-11
- **前提条件**: 未完了のタスク（IsCompleted=false）が1件登録済み
- **テスト手順**:
  1. 未完了のタスクを1件追加する
  2. `repository.ToggleComplete(id)` を実行する
  3. `repository.GetById(id)` で取得する
- **期待結果**: `IsCompleted` が `true` であること
- **優先度**: 高

---

### TS-031: ToggleComplete - 完了のタスクが未完了に切り替わること

- **カテゴリ**: データアクセス / ToggleComplete
- **対象要件**: UC-06
- **前提条件**: 完了のタスク（IsCompleted=true）が1件登録済み
- **テスト手順**:
  1. 未完了のタスクを1件追加する
  2. `repository.ToggleComplete(id)` を1回実行して完了にする
  3. `repository.ToggleComplete(id)` をもう1回実行する
  4. `repository.GetById(id)` で取得する
- **期待結果**: `IsCompleted` が `false` であること（2回トグルで元に戻る）
- **優先度**: 高

---

### TS-032: ToggleComplete - 完了状態の変更が他のフィールドに影響しないこと

- **カテゴリ**: データアクセス / ToggleComplete
- **対象要件**: business-requirements-data-lifecycle セクション1.4（完了状態のトグル更新 - 他のフィールドには一切影響しない）
- **前提条件**: 全フィールドが設定されたタスクが1件登録済み
- **テスト手順**:
  1. 全フィールド設定済みのタスクを追加する
  2. トグル前のタスクを取得し、全フィールドの値を記録する
  3. `repository.ToggleComplete(id)` を実行する
  4. `repository.GetById(id)` でトグル後のタスクを取得する
  5. IsCompleted 以外の全フィールドを比較する
- **期待結果**: Title, Description, CreatedAt, DueDate, Priority がトグル前と同一であること。IsCompleted のみ反転していること
- **優先度**: 高

---

### TS-033: ToggleComplete - 存在しないIDを指定した場合にエラーが発生しないこと

- **カテゴリ**: データアクセス / ToggleComplete
- **対象要件**: system-requirements-api セクション5.2
- **前提条件**: 空のデータベースが初期化済み
- **テスト手順**:
  1. 存在しないID（例: 99999）を指定して `repository.ToggleComplete(99999)` を実行する
- **期待結果**: 例外がスローされないこと
- **優先度**: 中

---

## フィルタリングテスト

### フィルタテストのデータフロー

```mermaid
flowchart LR
    subgraph "テストデータ準備"
        D1["タスク1: Low, 未完了"]
        D2["タスク2: Medium, 完了"]
        D3["タスク3: High, 未完了"]
        D4["タスク4: High, 完了"]
        D5["タスク5: Medium, 未完了"]
    end

    subgraph "フィルタ適用"
        F1["completed → D2, D4"]
        F2["incomplete → D1, D3, D5"]
        F3["low → D1"]
        F4["medium → D2, D5"]
        F5["high → D3, D4"]
        F6["空/null → D1〜D5"]
    end

    D1 & D2 & D3 & D4 & D5 --> F1 & F2 & F3 & F4 & F5 & F6
```

---

### TS-034: GetAll フィルタ - "completed" で完了タスクのみ取得されること

- **カテゴリ**: データアクセス / フィルタ
- **対象要件**: UC-07（タスクをフィルタリングする）/ system-requirements-data セクション5.1
- **前提条件**: 未完了タスク3件、完了タスク2件が登録済み
- **テスト手順**:
  1. テストデータを投入する（未完了3件、完了2件）
  2. `repository.GetAll(filter: "completed")` を実行する
- **期待結果**: 完了タスク2件のみが取得されること。全件の `IsCompleted` が `true` であること
- **優先度**: 高

---

### TS-035: GetAll フィルタ - "incomplete" で未完了タスクのみ取得されること

- **カテゴリ**: データアクセス / フィルタ
- **対象要件**: UC-07 / system-requirements-data セクション5.1
- **前提条件**: 未完了タスク3件、完了タスク2件が登録済み
- **テスト手順**:
  1. テストデータを投入する（未完了3件、完了2件）
  2. `repository.GetAll(filter: "incomplete")` を実行する
- **期待結果**: 未完了タスク3件のみが取得されること。全件の `IsCompleted` が `false` であること
- **優先度**: 高

---

### TS-036: GetAll フィルタ - "low" で優先度 Low のタスクのみ取得されること

- **カテゴリ**: データアクセス / フィルタ
- **対象要件**: UC-07 / system-requirements-data セクション5.1
- **前提条件**: Low:1件、Medium:2件、High:2件のタスクが登録済み
- **テスト手順**:
  1. テストデータを投入する
  2. `repository.GetAll(filter: "low")` を実行する
- **期待結果**: Low のタスク1件のみが取得されること。`Priority` が `Priority.Low` であること
- **優先度**: 高

---

### TS-037: GetAll フィルタ - "medium" で優先度 Medium のタスクのみ取得されること

- **カテゴリ**: データアクセス / フィルタ
- **対象要件**: UC-07 / system-requirements-data セクション5.1
- **前提条件**: Low:1件、Medium:2件、High:2件のタスクが登録済み
- **テスト手順**:
  1. テストデータを投入する
  2. `repository.GetAll(filter: "medium")` を実行する
- **期待結果**: Medium のタスク2件のみが取得されること
- **優先度**: 高

---

### TS-038: GetAll フィルタ - "high" で優先度 High のタスクのみ取得されること

- **カテゴリ**: データアクセス / フィルタ
- **対象要件**: UC-07 / system-requirements-data セクション5.1
- **前提条件**: Low:1件、Medium:2件、High:2件のタスクが登録済み
- **テスト手順**:
  1. テストデータを投入する
  2. `repository.GetAll(filter: "high")` を実行する
- **期待結果**: High のタスク2件のみが取得されること
- **優先度**: 高

---

### TS-039: GetAll フィルタ - 空文字列でフィルタなし（全件取得）

- **カテゴリ**: データアクセス / フィルタ
- **対象要件**: UC-07 / system-requirements-data セクション5.1
- **前提条件**: タスクが5件登録済み
- **テスト手順**:
  1. テストデータ5件を投入する
  2. `repository.GetAll(filter: "")` を実行する
- **期待結果**: 5件全てが取得されること
- **優先度**: 中

---

### TS-040: GetAll フィルタ - null でフィルタなし（全件取得）

- **カテゴリ**: データアクセス / フィルタ
- **対象要件**: UC-07 / system-requirements-data セクション5.1
- **前提条件**: タスクが5件登録済み
- **テスト手順**:
  1. テストデータ5件を投入する
  2. `repository.GetAll(filter: null)` を実行する
- **期待結果**: 5件全てが取得されること
- **優先度**: 中

---

### TS-041: GetAll フィルタ - フィルタ条件に該当するレコードがない場合に空リストが返却されること

- **カテゴリ**: データアクセス / フィルタ
- **対象要件**: UC-07 / UC-02（代替フロー）
- **前提条件**: 全て未完了のタスクが3件登録済み
- **テスト手順**:
  1. 未完了タスクのみ3件を投入する
  2. `repository.GetAll(filter: "completed")` を実行する
- **期待結果**: 空リスト（Count == 0）が返却されること
- **優先度**: 中

---

## ソートテスト

### ソートテストのフロー

```mermaid
flowchart TD
    subgraph "テストデータ"
        T1["タスク1: Priority=Low, DueDate=1/3, CreatedAt=T1"]
        T2["タスク2: Priority=High, DueDate=1/1, CreatedAt=T2"]
        T3["タスク3: Priority=Medium, DueDate=1/2, CreatedAt=T3"]
    end

    subgraph "ソート結果"
        S1["priority ASC → T1, T3, T2"]
        S2["priority DESC → T2, T3, T1"]
        S3["duedate ASC → T2, T3, T1"]
        S4["duedate DESC → T1, T3, T2"]
        S5["createdAt → T3, T2, T1（常にDESC）"]
        S6["デフォルト → T3, T2, T1（CreatedAt DESC）"]
    end

    T1 & T2 & T3 --> S1 & S2 & S3 & S4 & S5 & S6
```

---

### TS-042: GetAll ソート - priority ASC で優先度の昇順にソートされること

- **カテゴリ**: データアクセス / ソート
- **対象要件**: UC-08（タスクをソートする）/ system-requirements-data セクション5.2
- **前提条件**: 異なる優先度（Low, Medium, High）のタスクが各1件以上登録済み
- **テスト手順**:
  1. Priority=High, Priority=Low, Priority=Medium の順でタスクを追加する
  2. `repository.GetAll(sortField: "priority", sortDirection: "ASC")` を実行する
- **期待結果**: 取得結果が Low(0) → Medium(1) → High(2) の順で並んでいること
- **優先度**: 高

---

### TS-043: GetAll ソート - priority DESC で優先度の降順にソートされること

- **カテゴリ**: データアクセス / ソート
- **対象要件**: UC-08 / system-requirements-data セクション5.2
- **前提条件**: 異なる優先度のタスクが各1件以上登録済み
- **テスト手順**:
  1. Priority=Low, Priority=Medium, Priority=High の順でタスクを追加する
  2. `repository.GetAll(sortField: "priority", sortDirection: "DESC")` を実行する
- **期待結果**: 取得結果が High(2) → Medium(1) → Low(0) の順で並んでいること
- **優先度**: 高

---

### TS-044: GetAll ソート - duedate ASC で期限日の昇順にソートされること

- **カテゴリ**: データアクセス / ソート
- **対象要件**: UC-08 / system-requirements-data セクション5.2
- **前提条件**: 異なる期限日のタスクが各1件以上登録済み
- **テスト手順**:
  1. DueDate=3日後, DueDate=1日後, DueDate=2日後 の順でタスクを追加する
  2. `repository.GetAll(sortField: "duedate", sortDirection: "ASC")` を実行する
- **期待結果**: 取得結果が期限日の早い順（1日後→2日後→3日後）で並んでいること
- **優先度**: 高

---

### TS-045: GetAll ソート - duedate DESC で期限日の降順にソートされること

- **カテゴリ**: データアクセス / ソート
- **対象要件**: UC-08 / system-requirements-data セクション5.2
- **前提条件**: 異なる期限日のタスクが各1件以上登録済み
- **テスト手順**:
  1. DueDate=1日後, DueDate=3日後, DueDate=2日後 の順でタスクを追加する
  2. `repository.GetAll(sortField: "duedate", sortDirection: "DESC")` を実行する
- **期待結果**: 取得結果が期限日の遅い順（3日後→2日後→1日後）で並んでいること
- **優先度**: 高

---

### TS-046: GetAll ソート - createdAt 指定時はソート方向指定が無視され常に DESC になること

- **カテゴリ**: データアクセス / ソート
- **対象要件**: UC-08 / system-requirements-data セクション5.2（注記）/ BR-16
- **前提条件**: 時間差をつけて追加したタスクが3件登録済み
- **テスト手順**:
  1. タスクを3件、時間差をつけて（または異なる CreatedAt で）追加する
  2. `repository.GetAll(sortField: "createdAt", sortDirection: "ASC")` を実行する
- **期待結果**: sortDirection に "ASC" を指定しても、取得結果が CreatedAt の降順（新しい順）で並んでいること
- **優先度**: 高

---

### TS-047: GetAll ソート - sortField 未指定時にデフォルトソート（CreatedAt DESC）が適用されること

- **カテゴリ**: データアクセス / ソート
- **対象要件**: UC-08 / system-requirements-data セクション5.2 / BR-16
- **前提条件**: タスクが複数件登録済み
- **テスト手順**:
  1. タスクを3件追加する
  2. `repository.GetAll()` をデフォルトパラメータで実行する
- **期待結果**: 取得結果が CreatedAt の降順（新しい順）で並んでいること
- **優先度**: 高

---

### TS-048: GetAll ソート - 不明な sortField 値を指定した場合にデフォルトソートが適用されること

- **カテゴリ**: データアクセス / ソート
- **対象要件**: system-requirements-data セクション5.2 / system-requirements-api セクション2.1 GetAll
- **前提条件**: タスクが複数件登録済み
- **テスト手順**:
  1. タスクを3件追加する
  2. `repository.GetAll(sortField: "unknown_field", sortDirection: "ASC")` を実行する
- **期待結果**: エラーが発生せず、取得結果が CreatedAt の降順で並んでいること（switch の default ケース）
- **優先度**: 中
