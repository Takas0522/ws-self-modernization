# アーキテクチャ設計書

## 1. ターゲットアーキテクチャ概要

### 1.1 選択された技術スタックの概要

| カテゴリ | レガシー（現行） | モダン（ターゲット） |
|---------|----------------|-------------------|
| フレームワーク | .NET Framework 4.8 | .NET 8 (ASP.NET Core) |
| Webフレームワーク | ASP.NET Web Forms | ASP.NET Core Web API |
| フロントエンド | サーバーサイドレンダリング（.aspx） | React 18 + TypeScript |
| スタイリング | プレーンCSS（Site.css） | Tailwind CSS |
| データベース | SQLite | SQLite（そのまま維持） |
| DB接続 | System.Data.SQLite + 生SQL | Entity Framework Core（SQLite プロバイダ） |
| 設定管理 | web.config / ConfigurationManager | appsettings.json / IConfiguration |
| DI | なし（直接インスタンス化） | ASP.NET Core 組み込み DI |
| ビルドツール | MSBuild | dotnet CLI + Vite |
| API通信 | PostBack（サーバーサイドイベント） | REST API（JSON） |

### 1.2 アーキテクチャ全体図

```mermaid
graph TB
    subgraph "クライアント（ブラウザ）"
        subgraph "React SPA"
            Router["React Router"]
            TodoList["TodoListPage"]
            TodoDetail["TodoDetailPage"]
            TodoForm["TodoFormPage"]
            Components["共通コンポーネント<br/>Header / Footer / Badge / etc."]
        end
    end

    subgraph "ASP.NET Core Web API"
        subgraph "API層"
            Controller["TodosController<br/>/api/todos"]
        end

        subgraph "サービス層"
            Service["ITodoService<br/>TodoService"]
        end

        subgraph "データアクセス層"
            Context["TodoDbContext<br/>Entity Framework Core"]
            Seed["DatabaseSeeder<br/>シードデータ"]
        end

        subgraph "モデル層"
            Model["TodoItem<br/>エンティティ"]
            DTO["TodoItemDto / CreateTodoDto<br/>UpdateTodoDto"]
            Enum["Priority<br/>列挙型"]
        end

        subgraph "基盤"
            Config["appsettings.json<br/>設定"]
            Program["Program.cs<br/>DI / ミドルウェア"]
            SPA["SPA静的ファイル配信"]
        end
    end

    subgraph "データストア"
        SQLite["SQLite<br/>TodoApp.db"]
    end

    Router --> TodoList
    Router --> TodoDetail
    Router --> TodoForm
    TodoList -->|"HTTP GET /api/todos"| Controller
    TodoDetail -->|"HTTP GET /api/todos/:id"| Controller
    TodoForm -->|"HTTP POST/PUT /api/todos"| Controller
    Controller --> Service
    Service --> Context
    Context --> SQLite
    Seed --> Context
    Config --> Program
    Program --> Controller
    Program --> SPA
```

### 1.3 レイヤー構成

```mermaid
graph LR
    subgraph "4層アーキテクチャ"
        direction TB
        A["プレゼンテーション層<br/>React SPA（TypeScript）"]
        B["API層<br/>ASP.NET Core Controllers"]
        C["サービス層（ビジネスロジック）<br/>ITodoService / TodoService"]
        D["データアクセス層<br/>TodoDbContext（EF Core）"]
    end
    A -->|"REST API<br/>JSON"| B --> C --> D
```

| レイヤー | 責務 | 主要ファイル/クラス |
|---------|------|-------------------|
| プレゼンテーション層 | UI表示、ユーザー操作、ルーティング | React コンポーネント群、React Router |
| API層 | HTTPリクエストのルーティング、入力バリデーション、レスポンス変換 | `TodosController` |
| サービス層 | ビジネスロジックの実行 | `ITodoService` / `TodoService` |
| データアクセス層 | データベースとのCRUD操作 | `TodoDbContext` / EF Core |
| モデル層 | データ構造の定義（全レイヤーで共有） | `TodoItem`, `Priority`, DTO群 |

> **改善点**: レガシーではビジネスロジックがUI層のコードビハインドとデータアクセス層に分散していたが、モダン版では独立したサービス層を導入し、関心の分離を徹底する。

---

## 2. コンポーネント設計

### 2.1 バックエンドコンポーネント

#### 2.1.1 TodosController

```
クラス名: TodosController
名前空間: TodoApp.Api.Controllers
ルート: /api/todos
```

| 責務 | 内容 |
|------|------|
| HTTPリクエストの受付 | REST APIエンドポイントの提供 |
| 入力バリデーション | ModelStateによる自動バリデーション |
| レスポンス変換 | DTO → JSON レスポンス |
| エラーハンドリング | 適切なHTTPステータスコードの返却 |

**エンドポイント一覧**:

| HTTPメソッド | パス | 説明 | リクエスト | レスポンス |
|-------------|------|------|-----------|-----------|
| `GET` | `/api/todos` | タスク一覧取得 | クエリ: `status`, `priority`, `sortField`, `sortDirection` | `200 OK` + `TodoItemDto[]` |
| `GET` | `/api/todos/{id}` | タスク詳細取得 | パス: `id` | `200 OK` + `TodoItemDto` / `404 Not Found` |
| `POST` | `/api/todos` | タスク新規作成 | Body: `CreateTodoDto` | `201 Created` + `TodoItemDto` |
| `PUT` | `/api/todos/{id}` | タスク更新 | パス: `id`, Body: `UpdateTodoDto` | `200 OK` + `TodoItemDto` / `404 Not Found` |
| `DELETE` | `/api/todos/{id}` | タスク削除 | パス: `id` | `204 No Content` / `404 Not Found` |
| `PATCH` | `/api/todos/{id}/toggle` | 完了状態切替 | パス: `id` | `200 OK` + `TodoItemDto` / `404 Not Found` |

#### 2.1.2 ITodoService / TodoService

```
インターフェース: ITodoService
実装クラス: TodoService
名前空間: TodoApp.Api.Services
```

| 責務 | 内容 |
|------|------|
| ビジネスロジック | フィルタリング・ソートロジックの実行 |
| データ変換 | Entity ↔ DTO の変換 |
| ビジネスルール適用 | CreatedAt自動設定、IsCompleted初期値設定 |

**メソッド定義**:

```csharp
public interface ITodoService
{
    Task<IEnumerable<TodoItemDto>> GetAllAsync(string? status, string? priority, string? sortField, string? sortDirection);
    Task<TodoItemDto?> GetByIdAsync(int id);
    Task<TodoItemDto> CreateAsync(CreateTodoDto dto);
    Task<TodoItemDto?> UpdateAsync(int id, UpdateTodoDto dto);
    Task<bool> DeleteAsync(int id);
    Task<TodoItemDto?> ToggleCompleteAsync(int id);
}
```

#### 2.1.3 TodoDbContext

```
クラス名: TodoDbContext
名前空間: TodoApp.Api.Data
```

| 責務 | 内容 |
|------|------|
| DBマッピング | `TodoItem` エンティティの構成 |
| マイグレーション | EF Core マイグレーション対応 |
| シードデータ | `HasData()` による初期データ投入 |

#### 2.1.4 DTO（Data Transfer Objects）

```mermaid
classDiagram
    class TodoItemDto {
        +int Id
        +string Title
        +string? Description
        +DateTime CreatedAt
        +DateTime? DueDate
        +int Priority
        +string PriorityText
        +bool IsCompleted
    }

    class CreateTodoDto {
        +string Title
        +string? Description
        +DateTime? DueDate
        +int Priority
    }

    class UpdateTodoDto {
        +string Title
        +string? Description
        +DateTime? DueDate
        +int Priority
    }

    class TodoItem {
        +int Id
        +string Title
        +string? Description
        +DateTime CreatedAt
        +DateTime? DueDate
        +Priority Priority
        +bool IsCompleted
    }

    TodoItem --> TodoItemDto : マッピング
    CreateTodoDto --> TodoItem : 変換
    UpdateTodoDto --> TodoItem : 部分更新
```

### 2.2 フロントエンドコンポーネント

#### 2.2.1 コンポーネントツリー

```mermaid
graph TB
    App["App<br/>ルートコンポーネント"]
    Layout["Layout<br/>共通レイアウト"]
    Header["Header<br/>ヘッダー"]
    Footer["Footer<br/>フッター"]
    TodoListPage["TodoListPage<br/>一覧ページ"]
    TodoDetailPage["TodoDetailPage<br/>詳細ページ"]
    TodoFormPage["TodoFormPage<br/>新規・編集ページ"]
    FilterBar["FilterBar<br/>フィルタ・ソートUI"]
    TodoTable["TodoTable<br/>タスクテーブル"]
    TodoRow["TodoRow<br/>テーブル行"]
    PriorityBadge["PriorityBadge<br/>優先度バッジ"]
    StatusToggle["StatusToggle<br/>完了切替"]
    DeleteButton["DeleteButton<br/>削除ボタン"]
    EmptyState["EmptyState<br/>空状態表示"]
    DetailCard["DetailCard<br/>詳細カード"]
    TodoForm["TodoForm<br/>入力フォーム"]

    App --> Layout
    Layout --> Header
    Layout --> Footer
    Layout -->|"React Router Outlet"| TodoListPage
    Layout -->|"React Router Outlet"| TodoDetailPage
    Layout -->|"React Router Outlet"| TodoFormPage
    TodoListPage --> FilterBar
    TodoListPage --> TodoTable
    TodoListPage --> EmptyState
    TodoTable --> TodoRow
    TodoRow --> PriorityBadge
    TodoRow --> StatusToggle
    TodoRow --> DeleteButton
    TodoDetailPage --> DetailCard
    DetailCard --> PriorityBadge
    TodoFormPage --> TodoForm
```

#### 2.2.2 各コンポーネントの責務

| コンポーネント | ファイル | 責務 |
|-------------|---------|------|
| `App` | `App.tsx` | React Router設定、ルートコンポーネント |
| `Layout` | `components/Layout.tsx` | Header/Footer を含む共通レイアウト |
| `Header` | `components/Header.tsx` | アプリ名表示、一覧へのリンク |
| `Footer` | `components/Footer.tsx` | コピーライト表示 |
| `TodoListPage` | `pages/TodoListPage.tsx` | 一覧データ取得・表示、フィルタ・ソート管理 |
| `TodoDetailPage` | `pages/TodoDetailPage.tsx` | 詳細データ取得・表示、操作ボタン |
| `TodoFormPage` | `pages/TodoFormPage.tsx` | 新規/編集フォーム、バリデーション、送信 |
| `FilterBar` | `components/FilterBar.tsx` | ステータス・優先度フィルタ、ソート制御 |
| `TodoTable` | `components/TodoTable.tsx` | テーブルレンダリング |
| `TodoRow` | `components/TodoRow.tsx` | 1行分のタスク表示 |
| `PriorityBadge` | `components/PriorityBadge.tsx` | 優先度のバッジ/テキスト表示 |
| `StatusToggle` | `components/StatusToggle.tsx` | 完了/未完了の切替リンク |
| `DeleteButton` | `components/DeleteButton.tsx` | 削除ボタン（確認ダイアログ付き） |
| `EmptyState` | `components/EmptyState.tsx` | タスク0件時のメッセージ |
| `DetailCard` | `components/DetailCard.tsx` | 詳細情報のカード表示 |
| `TodoForm` | `components/TodoForm.tsx` | フォームUI（タイトル・説明・期限・優先度） |

#### 2.2.3 画面遷移（React Router）

```mermaid
stateDiagram-v2
    [*] --> TodoList : /

    TodoList --> TodoForm_New : /todos/new
    TodoList --> TodoDetail : /todos/:id

    TodoForm_New --> TodoList : 保存完了 / キャンセル

    TodoDetail --> TodoForm_Edit : /todos/:id/edit
    TodoDetail --> TodoList : 「一覧に戻る」 / 削除完了

    TodoForm_Edit --> TodoList : 保存完了
    TodoForm_Edit --> TodoDetail : キャンセル（編集時）

    note right of TodoList
        ・完了/未完了トグル（API PATCH）
        ・タスク削除（API DELETE）
        ・フィルタ/ソート変更（クエリパラメータ）
    end note
```

**ルーティング定義**:

| パス | コンポーネント | 説明 |
|------|-------------|------|
| `/` | `TodoListPage` | タスク一覧（デフォルトページ） |
| `/todos/new` | `TodoFormPage` | タスク新規作成 |
| `/todos/:id` | `TodoDetailPage` | タスク詳細表示 |
| `/todos/:id/edit` | `TodoFormPage` | タスク編集 |

### 2.3 依存関係図（DI構成）

```mermaid
graph TB
    subgraph "ASP.NET Core DI コンテナ"
        Controller["TodosController"]
        Service["TodoService"]
        IService["ITodoService"]
        Context["TodoDbContext"]
    end

    Controller -->|"依存注入"| IService
    IService -.->|"実装"| Service
    Service -->|"依存注入"| Context
    Context -->|"接続"| SQLite["SQLite DB"]

    subgraph "Program.cs での登録"
        R1["builder.Services.AddDbContext&lt;TodoDbContext&gt;()"]
        R2["builder.Services.AddScoped&lt;ITodoService, TodoService&gt;()"]
        R3["builder.Services.AddControllers()"]
    end
```

**DI登録コード（Program.cs）**:

```csharp
// データベースコンテキスト
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("TodoDb")));

// サービス層
builder.Services.AddScoped<ITodoService, TodoService>();

// コントローラー
builder.Services.AddControllers();
```

---

## 3. データアクセス戦略

### 3.1 ORM選択: Entity Framework Core（SQLite プロバイダ）

| 項目 | レガシー | モダン |
|------|---------|--------|
| ORM | なし（生SQL） | Entity Framework Core 8 |
| プロバイダ | System.Data.SQLite | Microsoft.EntityFrameworkCore.Sqlite |
| クエリ方式 | SQLiteCommand + パラメータ化クエリ | LINQ to Entities |
| マッピング | 手動（MapToTodoItem メソッド） | 自動（EF Core の規約ベース） |
| マイグレーション | 手動（CREATE TABLE IF NOT EXISTS） | EF Core Migrations |

### 3.2 TodoDbContext 設定

レガシーの SQLite データベースでは日付を `yyyy-MM-dd HH:mm:ss` 形式の TEXT として格納しているが、EF Core SQLite プロバイダのデフォルトは `yyyy-MM-dd HH:mm:ss.fffffff` 形式を使用する。既存データとの互換性を保つため、`ValueConverter` を使用して日付フォーマットを明示的に制御する。

```csharp
public class TodoDbContext : DbContext
{
    // レガシーと同一の日付フォーマット定数
    private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options) { }

    public DbSet<TodoItem> TodoItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // レガシーの日付フォーマット（yyyy-MM-dd HH:mm:ss）を
        // EF Core で読み書きするための ValueConverter
        var dateTimeConverter = new ValueConverter<DateTime, string>(
            v => v.ToString(DateFormat, System.Globalization.CultureInfo.InvariantCulture),
            v => DateTime.ParseExact(v, DateFormat,
                System.Globalization.CultureInfo.InvariantCulture));

        var nullableDateTimeConverter = new ValueConverter<DateTime?, string?>(
            v => v.HasValue
                ? v.Value.ToString(DateFormat, System.Globalization.CultureInfo.InvariantCulture)
                : null,
            v => !string.IsNullOrEmpty(v)
                ? DateTime.ParseExact(v, DateFormat,
                    System.Globalization.CultureInfo.InvariantCulture)
                : (DateTime?)null);

        modelBuilder.Entity<TodoItem>(entity =>
        {
            entity.ToTable("TodoItems");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired();
            entity.Property(e => e.Priority).HasDefaultValue(Priority.Medium);
            entity.Property(e => e.IsCompleted).HasDefaultValue(false);

            // 日付カラムに ValueConverter を適用し、
            // レガシーの TEXT フォーマットとの互換性を確保
            entity.Property(e => e.CreatedAt)
                .HasColumnType("TEXT")
                .HasConversion(dateTimeConverter);

            entity.Property(e => e.DueDate)
                .HasColumnType("TEXT")
                .HasConversion(nullableDateTimeConverter);
        });
    }
}
```

> **重要**: `ValueConverter` を適用することで以下が保証される：
> - **読み取り**: 既存データの `yyyy-MM-dd HH:mm:ss` 形式を正しく `DateTime` にパースできる
> - **書き込み**: 新規・更新データもレガシーと同じ `yyyy-MM-dd HH:mm:ss` 形式で TEXT カラムに格納される
> - **既存データへの影響なし**: データ移行スクリプトやカラム型の変更は不要。既存の `TodoApp.db` をそのまま使用できる

### 3.3 マイグレーション戦略

既存の SQLite データベース（`TodoApp.db`）を引き続き使用するため：

1. **EnsureCreated 方式**: `Program.cs` でアプリケーション起動時に `context.Database.EnsureCreated()` を呼び出し
2. **テーブル互換性**: 既存の `TodoItems` テーブル構造を維持する（カラム追加・削除なし）
3. **シードデータ**: `DatabaseSeeder` クラスでレガシーと同等のシードデータを投入（テーブルが空の場合のみ）
4. **日付フォーマット互換性**: レガシーの SQLite では日付を `yyyy-MM-dd HH:mm:ss` 形式の TEXT で格納しているが、EF Core SQLite プロバイダのデフォルトは `yyyy-MM-dd HH:mm:ss.fffffff` 形式を使用する。この差異を `ValueConverter` で吸収し、既存フォーマットでの読み書きを維持する（詳細はセクション 3.2 の `TodoDbContext` 設定を参照）

### 3.4 接続管理

| 項目 | レガシー | モダン |
|------|---------|--------|
| 接続文字列の取得 | `ConfigurationManager.ConnectionStrings["TodoDb"]` | `IConfiguration.GetConnectionString("TodoDb")` |
| 接続のライフサイクル | 各メソッドで `using` ブロックで個別管理 | DbContext のスコープライフサイクルで DI コンテナが管理 |
| 設定ファイル | `web.config` `<connectionStrings>` | `appsettings.json` `"ConnectionStrings"` |

### 3.5 appsettings.json の接続文字列

```json
{
  "ConnectionStrings": {
    "TodoDb": "Data Source=TodoApp.db"
  }
}
```

> **注記**: EF Core SQLite プロバイダでは `Version=3;` の指定は不要。`|DataDirectory|` マクロも使用せず、`Data Source=TodoApp.db` でプロジェクトルート相対のパスとなる。

---

## 4. API設計詳細

### 4.1 RESTful API エンドポイント

#### GET /api/todos - タスク一覧取得

```
GET /api/todos?status=incomplete&priority=high&sortField=duedate&sortDirection=ASC
```

**クエリパラメータ**:

| パラメータ | 型 | 必須 | デフォルト | 値 |
|-----------|-----|------|----------|-----|
| `status` | string | いいえ | なし | `completed`, `incomplete` |
| `priority` | string | いいえ | なし | `low`, `medium`, `high` |
| `sortField` | string | いいえ | `createdAt` | `createdAt`, `priority`, `duedate` |
| `sortDirection` | string | いいえ | `DESC` | `ASC`, `DESC` |

**レスポンス（200 OK）**:

```json
[
  {
    "id": 1,
    "title": "買い物リストを作成する",
    "description": "今週の食材を整理してリストにまとめる",
    "createdAt": "2025-01-10T14:30:00",
    "dueDate": "2025-01-12T14:30:00",
    "priority": 1,
    "priorityText": "中",
    "isCompleted": false
  }
]
```

#### GET /api/todos/{id} - タスク詳細取得

```
GET /api/todos/1
```

**レスポンス（200 OK）**: 上記と同じ `TodoItemDto` 形式

**レスポンス（404 Not Found）**: `{ "message": "タスクが見つかりません。" }`

#### POST /api/todos - タスク新規作成

```json
POST /api/todos
Content-Type: application/json

{
  "title": "新しいタスク",
  "description": "説明文",
  "dueDate": "2025-01-20T09:00:00",
  "priority": 2
}
```

**バリデーション**:
- `title`: 必須、空文字不可

**レスポンス（201 Created）**: 作成された `TodoItemDto`
**レスポンス（400 Bad Request）**: バリデーションエラー

#### PUT /api/todos/{id} - タスク更新

```json
PUT /api/todos/1
Content-Type: application/json

{
  "title": "更新されたタスク",
  "description": "更新された説明",
  "dueDate": "2025-01-25T10:00:00",
  "priority": 0
}
```

**更新対象**: `Title`, `Description`, `DueDate`, `Priority` のみ（`CreatedAt`, `IsCompleted` は変更しない）

**レスポンス（200 OK）**: 更新された `TodoItemDto`
**レスポンス（404 Not Found）**: `{ "message": "タスクが見つかりません。" }`

#### DELETE /api/todos/{id} - タスク削除

```
DELETE /api/todos/1
```

**レスポンス（204 No Content）**: 削除成功
**レスポンス（404 Not Found）**: `{ "message": "タスクが見つかりません。" }`

#### PATCH /api/todos/{id}/toggle - 完了状態切替

```
PATCH /api/todos/1/toggle
```

**レスポンス（200 OK）**: 切替後の `TodoItemDto`
**レスポンス（404 Not Found）**: `{ "message": "タスクが見つかりません。" }`

### 4.2 エラーレスポンス形式

```json
{
  "message": "エラーメッセージ",
  "errors": {
    "Title": ["タイトルは必須です。"]
  }
}
```

### 4.3 CORS 設定

開発時は React 開発サーバー（Vite: `http://localhost:5173`）からのアクセスを許可：

```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
```

本番環境では ASP.NET Core から React のビルド成果物を静的ファイルとして配信し、CORS は不要とする。

---

## 5. フロントエンド技術設計

### 5.1 プロジェクト構成

```
todo-app-client/
├── index.html
├── package.json
├── tsconfig.json
├── tailwind.config.js
├── postcss.config.js
├── vite.config.ts
├── public/
└── src/
    ├── main.tsx                 # エントリーポイント
    ├── App.tsx                  # ルーティング定義
    ├── api/
    │   └── todoApi.ts           # API通信関数
    ├── types/
    │   └── todo.ts              # 型定義（TodoItem, Priority等）
    ├── pages/
    │   ├── TodoListPage.tsx     # 一覧ページ
    │   ├── TodoDetailPage.tsx   # 詳細ページ
    │   └── TodoFormPage.tsx     # 新規/編集ページ
    ├── components/
    │   ├── Layout.tsx           # 共通レイアウト
    │   ├── Header.tsx           # ヘッダー
    │   ├── Footer.tsx           # フッター
    │   ├── FilterBar.tsx        # フィルタ・ソートバー
    │   ├── TodoTable.tsx        # タスクテーブル
    │   ├── TodoRow.tsx          # テーブル行
    │   ├── PriorityBadge.tsx    # 優先度バッジ
    │   ├── StatusToggle.tsx     # 完了切替
    │   ├── DeleteButton.tsx     # 削除ボタン
    │   ├── EmptyState.tsx       # 空状態
    │   ├── DetailCard.tsx       # 詳細カード
    │   └── TodoForm.tsx         # 入力フォーム
    └── index.css                # Tailwind CSS ディレクティブ
```

### 5.2 状態管理

- **サーバー状態**: 各ページコンポーネントで `useEffect` + `fetch` でAPI呼び出し（シンプルなfetchパターン）
- **フォーム状態**: `useState` による管理
- **フィルタ/ソート状態**: URLクエリパラメータ（`useSearchParams`）で管理し、ブラウザの戻る/進むに対応
- **ライブラリ**: 外部の状態管理ライブラリは使用せず、React 組み込みの hooks で管理

### 5.3 主要パッケージ

| パッケージ | バージョン | 用途 |
|-----------|----------|------|
| `react` | ^18 | UIライブラリ |
| `react-dom` | ^18 | DOM レンダリング |
| `react-router-dom` | ^6 | クライアントサイドルーティング |
| `typescript` | ^5 | 型安全なJavaScript |
| `tailwindcss` | ^3 | ユーティリティファーストCSS |
| `vite` | ^5 | ビルドツール・開発サーバー |
| `postcss` | ^8 | CSSプリプロセッサ |
| `autoprefixer` | ^10 | ベンダープレフィックス自動付与 |

### 5.4 API通信設計

```typescript
// api/todoApi.ts
const API_BASE = '/api/todos';

export const todoApi = {
  getAll: (params?: FilterParams): Promise<TodoItem[]> => { ... },
  getById: (id: number): Promise<TodoItem> => { ... },
  create: (data: CreateTodoDto): Promise<TodoItem> => { ... },
  update: (id: number, data: UpdateTodoDto): Promise<TodoItem> => { ... },
  delete: (id: number): Promise<void> => { ... },
  toggleComplete: (id: number): Promise<TodoItem> => { ... },
};
```
