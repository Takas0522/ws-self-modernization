# ステップ 6 レビューレポート

## レビュー概要
- **レビュー対象**: ソースコード退避とモダン実装（バックエンド + フロントエンド）
- **レビュー日時**: 2025-01-20
- **判定結果**: 【合格】
- **リビジョン**: 初回

## 評価サマリー

| # | 観点 | 評価 | 重大度 |
|---|------|------|--------|
| 1 | アーキテクチャ設計準拠 | ✅ 合格 | - |
| 2 | 全8ユースケース実装 | ✅ 合格 | - |
| 3 | 16ビジネスルール（BR-01〜BR-16） | ✅ 合格 | - |
| 4 | REST API 6エンドポイント | ✅ 合格 | - |
| 5 | 日付フォーマットValueConverter | ✅ 合格 | - |
| 6 | Priority [Range(0,2)] バリデーション | ✅ 合格 | - |
| 7 | Trim処理 | ✅ 合格 | - |
| 8 | LINQ統一フィルタリング | ✅ 合格 | - |
| 9 | ソース退避（legacy-src/） | ✅ 合格 | - |
| 10 | コード構造・ビルド可能性 | ✅ 合格 | - |
| 11 | 日本語対応 | ✅ 合格 | - |
| 12 | セキュリティ考慮 | ✅ 合格 | - |
| 13 | レガシーとのUI表示差異 | ❌ 不合格 | 低 |

## 検出事項

### 🔴 重大（不合格要因）

なし

### 🟡 注意（改善推奨）

#### 1. **一覧画面の「状態」列が現在の状態ではなく操作アクションを表示している**
- **問題**: レガシーの一覧画面では「状態」列に現在の状態テキスト（`✔ 完了` / `未完了`）を表示し、クリックでトグルしていた。モダン版の `StatusToggle` コンポーネントは操作アクション（`完了にする` / `未完了にする`）を表示しており、ユーザーが一覧上で各タスクの完了状態を一目で確認しにくい。
- **箇所**: `src/todo-app-client/src/components/StatusToggle.tsx` 9行目
  ```tsx
  {isCompleted ? '未完了にする' : '完了にする'}
  ```
  レガシー `Default.aspx` 61行目:
  ```aspx
  <%# (bool)Eval("IsCompleted") ? "✔ 完了" : "未完了" %>
  ```
- **改善案**: 完了タスクの行背景グレー化（`bg-gray-50`）とタイトルの取り消し線（`line-through`）で視覚的には補完されているため、機能的な問題は小さい。ただし、完全なレガシーパリティを求める場合は、「状態」列に現在の状態を表示するテキストと、トグルボタンを並列配置するか、ボタンテキストに現在の状態を括弧で併記する（例: `完了にする (未完了)`）方法が考えられる。

#### 2. **Description の空値の扱いがレガシーと異なる（空文字列 vs null）**
- **問題**: レガシーでは説明欄が空のとき `txtDescription.Text.Trim()` → `""` （空文字列）としてDBに格納されるが、モダン版では `TodoForm.tsx` の `description.trim() || undefined` により `undefined` → JSON非送信 → `null` としてDBに格納される。同一DBを共有する場合にデータ形式の不一致が生じうる。
- **箇所**:
  - フロントエンド: `src/todo-app-client/src/components/TodoForm.tsx` 50行目
    ```typescript
    description: description.trim() || undefined,
    ```
  - バックエンド: `src/TodoApp.Api/Services/TodoService.cs` 78行目
    ```csharp
    Description = dto.Description?.Trim(),
    ```
- **改善案**: 実運用上は `null` と空文字列はどちらも「説明なし」として同一に扱われるため機能的影響は軽微。厳密なデータ互換性が必要な場合は、TodoForm.tsx で空文字列も送信するか、サービス層で `null` → `""` に変換する処理を追加する。

#### 3. **説明が空の場合の表示テキストがレガシーと異なる**
- **問題**: レガシーの詳細画面では説明が空の場合 `-` を表示するが、モダン版の `DetailCard.tsx` では `（なし）` を表示している。
- **箇所**:
  - レガシー: `legacy-src/TodoApp/Detail.aspx.cs` 38行目
    ```csharp
    lblDescription.Text = string.IsNullOrEmpty(item.Description) ? "-" : ...
    ```
  - モダン: `src/todo-app-client/src/components/DetailCard.tsx` 32行目
    ```tsx
    <dd className="mt-1 whitespace-pre-wrap">{todo.description || '（なし）'}</dd>
    ```
- **改善案**: レガシーと同一表示にするなら `'-'` に変更。ただし `（なし）` はモダンUIとしてより明確な表現であり、意図的な改善と見なせる。

#### 4. **説明欄の textarea 行数がレガシーと異なる（5行 → 4行）**
- **問題**: レガシーの `Edit.aspx` では説明欄が `Rows="5"` だが、モダンの `TodoForm.tsx` では `rows={4}` となっている。
- **箇所**: `src/todo-app-client/src/components/TodoForm.tsx` 100行目
  ```tsx
  rows={4}
  ```
- **改善案**: レガシーパリティを求める場合は `rows={5}` に変更。影響は純粋に見た目のみ。

#### 5. **空文字列/空白のみのタイトルに対するバリデーション不完全**
- **問題**: フロントエンドでは `title.trim()` でチェックしているが、バックエンドの `[Required]` 属性は空白のみの文字列（`"   "`）を有効と判定する。直接APIを叩いた場合、空白のみのタイトルがTrimされて空文字列としてDBに格納される可能性がある。なお、これはレガシーの `RequiredFieldValidator` でも同様の動作であり、新規の問題ではない。
- **箇所**: `src/TodoApp.Api/Models/Dto/CreateTodoDto.cs` 10行目、`UpdateTodoDto.cs` 10行目
  ```csharp
  [Required(ErrorMessage = "タイトルは必須です。")]
  public string Title { get; set; } = string.Empty;
  ```
- **改善案**: `[Required]` に加えて `[MinLength(1)]` を追加するか、サービス層でTrim後の空チェックを入れる。ただし、レガシー互換の観点では現状でも問題なし。

#### 6. **EmptyState に追加メッセージが存在する**
- **問題**: レガシーでは「タスクがありません。」のみだが、モダン版ではさらに「新しいタスクを追加してください。」が追加されている。
- **箇所**: `src/todo-app-client/src/components/EmptyState.tsx` 4行目
  ```tsx
  <p className="text-sm mt-2">新しいタスクを追加してください。</p>
  ```
- **改善案**: UXの改善として許容範囲。厳密なレガシーパリティが必要な場合は2行目を削除。

### 🟢 良好点

#### アーキテクチャ・設計準拠
- **4層アーキテクチャ完全準拠**: Presentation(React) → API(Controller) → Service(TodoService) → DataAccess(TodoDbContext) のレイヤー分割がアーキテクチャ設計書通りに実装されている
- **DIパターン**: `ITodoService` のインターフェース依存と `AddScoped` 登録がProgram.csで正しく構成されている
- **コンポーネントツリー**: 設計書に記載の16コンポーネントすべてが実装・存在し、責務分担が適切

#### ビジネスルール完全実装
- **BR-01〜BR-16**: 全16ルールがコードレベルで確認済み。特に以下が正確:
  - BR-06: `CreateAsync` で `CreatedAt = DateTime.Now` を明示設定（`TodoService.cs` 79行目）
  - BR-07/BR-08: `UpdateAsync` で `CreatedAt`・`IsCompleted` を更新しない（`TodoService.cs` 91-104行目）
  - BR-10: `DeleteButton` で `window.confirm()` 使用、一覧は「このタスクを削除してもよろしいですか？」、詳細は「本当に削除しますか？」とレガシーの確認メッセージ完全一致
  - BR-11: `StatusToggle` は確認なしで即時切替
  - BR-15: ステータス+優先度の同時フィルタがLINQ Where チェーンで統一実装（レガシーのメモリフィルタ問題を解消）
  - BR-16: デフォルトソートは `OrderByDescending(t => t.CreatedAt)` で、createdAtソート時は常にDESC

#### REST API 6エンドポイント
- 全6エンドポイントが設計書通りのHTTPメソッド・パス・レスポンスコードで実装
- `[ApiController]` 属性による自動ModelState検証
- `CreatedAtAction` で POST時に 201 Created + Location ヘッダー返却
- 404時のメッセージ `{ "message": "タスクが見つかりません。" }` が全エンドポイントで統一

#### データ互換性
- **ValueConverter**: `TodoDbContext.cs` で `yyyy-MM-dd HH:mm:ss` フォーマットの `ValueConverter` が正確に実装。`CultureInfo.InvariantCulture` 使用、nullable対応あり
- **テーブル名**: `entity.ToTable("TodoItems")` でレガシーと同一テーブル名
- **列挙型**: `Priority` が `Low=0, Medium=1, High=2` でレガシー完全互換
- **シードデータ**: 5件のデータが内容・優先度・完了状態・相対日数すべてレガシーの `DatabaseHelper.SeedData` と一致

#### Trim処理
- バックエンド: `CreateAsync`・`UpdateAsync` で `Title.Trim()` と `Description?.Trim()` を実施
- フロントエンド: `TodoForm.tsx` の `handleSubmit` で `title.trim()` と `description.trim()` を実施
- 二重のTrim（クライアント+サーバー）でレガシーのコードビハインドTrim処理と同等以上の保護

#### Priority バリデーション
- `CreateTodoDto` と `UpdateTodoDto` の両方に `[Range(0, 2)]` が適用済み
- エラーメッセージも日本語で明確

#### フロントエンド品質
- React Router によるルーティングが設計書通り4パス定義
- `useSearchParams` でフィルタ/ソート状態をURLに保持（ブラウザ履歴対応）
- `useCallback` + `useEffect` でデータ取得の最適化
- TypeScript型定義がバックエンドDTOと正確に対応
- API通信モジュール（`todoApi.ts`）が適切なエラーハンドリング付き
- `index.html` に `lang="ja"` 設定済み
- Tailwind CSS クラスがCSS→Tailwindマッピング表に準拠

#### セキュリティ
- XSS: React JSXの自動エスケープ。`dangerouslySetInnerHTML` の使用なし
- SQLインジェクション: EF Coreパラメータ化クエリで保護
- CORS: `localhost:5173` のみ許可（開発用）、本番はSPA配信でCORS不要

#### ソース退避
- レガシーソース一式が `legacy-src/` に完全保存（.sln, .csproj, 全.aspx/.cs, web.config, packages.config, Models/, Data/ 含む）
- `src/` 配下はモダンプロジェクトのみ（`TodoApp.Api/`, `todo-app-client/`）
- レガシーのテストファイル（`TodoApp.Tests.cs`, `TodoApp.Tests.csproj`）も `legacy-src/` に保持

## 詳細検証結果

### ユースケース別検証

| UC | ユースケース | バックエンド | フロントエンド | 判定 |
|----|------------|------------|-------------|------|
| UC-01 | タスク追加 | `POST /api/todos` → `CreateAsync` | `TodoFormPage` (新規モード) → `TodoForm` | ✅ |
| UC-02 | タスク一覧 | `GET /api/todos` → `GetAllAsync` | `TodoListPage` → `TodoTable` → `TodoRow` | ✅ |
| UC-03 | タスク詳細 | `GET /api/todos/{id}` → `GetByIdAsync` | `TodoDetailPage` → `DetailCard` | ✅ |
| UC-04 | タスク編集 | `PUT /api/todos/{id}` → `UpdateAsync` | `TodoFormPage` (編集モード) → `TodoForm` | ✅ |
| UC-05 | タスク削除 | `DELETE /api/todos/{id}` → `DeleteAsync` | `DeleteButton` (一覧) / `handleDelete` (詳細) | ✅ |
| UC-06 | 完了切替 | `PATCH /api/todos/{id}/toggle` → `ToggleCompleteAsync` | `StatusToggle` (一覧) / `handleToggle` (詳細) | ✅ |
| UC-07 | フィルタ | `GetAllAsync` の status/priority パラメータ | `FilterBar` → `useSearchParams` | ✅ |
| UC-08 | ソート | `GetAllAsync` の sortField/sortDirection パラメータ | `FilterBar` → `useSearchParams` | ✅ |

### ビジネスルール別検証

| BR | ルール | 実装箇所 | 検証結果 |
|----|--------|---------|---------|
| BR-01 | タイトル必須 | `[Required]` (DTO) + `title.trim()` チェック (TodoForm) | ✅ |
| BR-02 | 説明任意 | `string?` (DTO/Entity) | ✅ |
| BR-03 | 期限任意 | `DateTime?` (DTO/Entity) | ✅ |
| BR-04 | 優先度デフォルト中 | `Priority = 1` (DTO), `Priority.Medium` (Entity), `useState(1)` (Form) | ✅ |
| BR-05 | 完了デフォルトfalse | `IsCompleted = false` (Entity, CreateAsync) | ✅ |
| BR-06 | CreatedAt自動設定 | `CreatedAt = DateTime.Now` (CreateAsync L79) | ✅ |
| BR-07 | CreatedAt編集不変 | UpdateAsyncでCreatedAt更新なし (L96-99) | ✅ |
| BR-08 | IsCompleted編集不変 | UpdateTodoDtoにIsCompletedなし | ✅ |
| BR-09 | 物理削除 | `_context.TodoItems.Remove()` (DeleteAsync L111) | ✅ |
| BR-10 | 削除確認ダイアログ | `window.confirm()` (DeleteButton, DetailPage) | ✅ |
| BR-11 | トグル確認なし | StatusToggle: 直接onClick呼出 | ✅ |
| BR-12 | シードデータ5件 | DatabaseSeeder: 5個のTodoItem | ✅ |
| BR-13 | テーブル空時のみシード | `AnyAsync()` チェック (DatabaseSeeder L13) | ✅ |
| BR-14 | フィルタ+ソート同時適用 | LINQ Where + OrderBy チェーン | ✅ |
| BR-15 | ステータス+優先度同時フィルタ | 2つのWhereをIQueryableに連鎖適用 | ✅ |
| BR-16 | createdAtデフォルトDESC | default case → `OrderByDescending(t => t.CreatedAt)` | ✅ |

### ファイル存在確認

| カテゴリ | 期待ファイル数 | 実在ファイル数 | 判定 |
|---------|-------------|-------------|------|
| バックエンド（.cs + .csproj + .json） | 14 | 14 | ✅ |
| フロントエンド（コンポーネント + ページ + API + 型） | 16 | 16 | ✅ |
| フロントエンド（設定ファイル） | 7（package.json, tsconfig系3, vite, tailwind, postcss） | 7 | ✅ |
| レガシー退避（legacy-src/TodoApp/） | 全.aspx/.cs + Models + Data + 設定 | 完全保存確認済 | ✅ |

## 合否判定理由

🔴 重大事項が **0件** のため **合格** と判定する。

全8ユースケース・全16ビジネスルール・全6 APIエンドポイントが設計書に忠実に実装されており、レガシーコードとの機能パリティが確保されている。ValueConverterによる日付フォーマット互換性、[Range(0,2)]バリデーション、Trim処理、LINQ統一フィルタリング、ソース退避のすべてが正しく実装されている。

🟡 注意事項6件はいずれもレガシーとのUI表示テキストの微差またはデータ格納形式の軽微な差異であり、機能的な影響は最小限。いくつかはモダンUIとしてのUX改善と見なせる。

## 次のアクション

- **合格**: 次ステップ（ステップ7: モダンテスト）へ進行可能
- **改善推奨**: 🟡 注意事項のうち、特に以下は対応を検討するとより良い:
  1. 注意事項1（StatusToggle表示）: ユーザーが一覧で状態を一目で判別できるようにする
  2. 注意事項5（空白タイトルバリデーション）: `[MinLength(1)]` 追加でAPI直接呼び出し時の堅牢性向上
