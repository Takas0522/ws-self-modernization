# 開発プラン

## 概要

本開発プランは、レガシー ASP.NET Web Forms アプリケーションを **React + Tailwind CSS（フロントエンド）** と **ASP.NET Core Web API（バックエンド）** に移行するための段階的な実装計画である。

**フェーズ数**: 6フェーズ
**総タスク数**: 30タスク
**プロジェクト構成**: モノリポ（Backend + Frontend を同一リポジトリで管理）

```mermaid
gantt
    title モダナイゼーション開発プラン
    dateFormat  X
    axisFormat %s

    section Phase 1: 基盤構築
    Backend プロジェクト作成       :p1t1, 0, 1
    NuGet パッケージ追加           :p1t2, 1, 2
    設定ファイル作成               :p1t3, 2, 3
    Frontend プロジェクト作成      :p1t4, 0, 1
    npm パッケージ追加             :p1t5, 1, 2
    Tailwind CSS 設定              :p1t6, 2, 3
    Vite プロキシ設定              :p1t7, 3, 4

    section Phase 2: データ層
    モデル/列挙型 定義             :p2t1, 4, 5
    DTO 定義                       :p2t2, 5, 6
    TodoDbContext 実装             :p2t3, 5, 7
    DatabaseSeeder 実装            :p2t4, 7, 8
    TypeScript 型定義              :p2t5, 4, 5

    section Phase 3: ビジネスロジック層
    ITodoService 定義              :p3t1, 8, 9
    TodoService 実装               :p3t2, 9, 12
    Program.cs DI 構成             :p3t3, 12, 13

    section Phase 4: API/プレゼンテーション層
    TodosController 実装           :p4t1, 13, 16
    API 通信モジュール             :p4t2, 16, 17
    一覧ページ実装                 :p4t3, 17, 20
    詳細ページ実装                 :p4t4, 20, 22
    新規/編集ページ実装            :p4t5, 22, 25

    section Phase 5: 静的リソース/共通
    共通レイアウト実装             :p5t1, 17, 18
    Tailwind スタイリング          :p5t2, 25, 27

    section Phase 6: 統合
    SPA 配信設定                   :p6t1, 27, 28
    統合ビルド確認                 :p6t2, 28, 30
```

---

## Phase 1: プロジェクト基盤構築

### 目標
Backend（ASP.NET Core Web API）と Frontend（React + Vite）のプロジェクトを作成し、ビルド・起動が確認できる状態にする。

### タスク一覧

| # | タスク | 作成ファイル | 内容 | 依存 |
|---|--------|------------|------|------|
| 1-1 | Backend プロジェクト作成 | `TodoApp.Api/TodoApp.Api.csproj` | `dotnet new webapi` でプロジェクト作成。.NET 8 ターゲット | なし |
| 1-2 | NuGet パッケージ追加 | `TodoApp.Api/TodoApp.Api.csproj` (更新) | `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Design` を追加 | 1-1 |
| 1-3 | Backend 設定ファイル作成 | `TodoApp.Api/appsettings.json`<br/>`TodoApp.Api/appsettings.Development.json` | 接続文字列（`TodoDb`）、ログ設定を定義 | 1-1 |
| 1-4 | Frontend プロジェクト作成 | `todo-app-client/` 一式 | `npm create vite@latest -- --template react-ts` でプロジェクト作成 | なし |
| 1-5 | npm パッケージ追加 | `todo-app-client/package.json` (更新) | `react-router-dom`, `tailwindcss`, `postcss`, `autoprefixer` を追加 | 1-4 |
| 1-6 | Tailwind CSS 設定 | `todo-app-client/tailwind.config.js`<br/>`todo-app-client/postcss.config.js`<br/>`todo-app-client/src/index.css` | Tailwind ディレクティブ（`@tailwind base/components/utilities`）の設定 | 1-5 |
| 1-7 | Vite プロキシ設定 | `todo-app-client/vite.config.ts` | 開発時の API プロキシ設定（`/api` → `http://localhost:5000`） | 1-4 |

### 成果物

**`TodoApp.Api/TodoApp.Api.csproj`**:
```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <RootNamespace>TodoApp.Api</RootNamespace>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.*" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.*" />
  </ItemGroup>
</Project>
```

**`appsettings.json`**:
```json
{
  "ConnectionStrings": {
    "TodoDb": "Data Source=TodoApp.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

**`vite.config.ts`**:
```typescript
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': 'http://localhost:5000'
    }
  }
})
```

---

## Phase 2: データ層実装

### 目標
モデル、DbContext、シードデータ、TypeScript型定義を作成し、データベースアクセスの基盤を構築する。

### タスク一覧

| # | タスク | 作成ファイル | 内容 | 依存 |
|---|--------|------------|------|------|
| 2-1 | Priority 列挙型 定義 | `TodoApp.Api/Models/Priority.cs` | `Low=0, Medium=1, High=2` をそのまま移行 | 1-1 |
| 2-2 | TodoItem エンティティ 定義 | `TodoApp.Api/Models/TodoItem.cs` | EF Core エンティティとして定義。プロパティはレガシーと完全互換 | 2-1 |
| 2-3 | DTO 定義 | `TodoApp.Api/Models/Dto/TodoItemDto.cs`<br/>`TodoApp.Api/Models/Dto/CreateTodoDto.cs`<br/>`TodoApp.Api/Models/Dto/UpdateTodoDto.cs` | `TodoItemDto`: レスポンス用（PriorityText含む）<br/>`CreateTodoDto`: Title（Required）, Description, DueDate, Priority<br/>`UpdateTodoDto`: 同上 | 2-2 |
| 2-4 | TodoDbContext 実装 | `TodoApp.Api/Data/TodoDbContext.cs` | `DbSet<TodoItem>`, `OnModelCreating` でテーブル名・制約を設定 | 2-2 |
| 2-5 | DatabaseSeeder 実装 | `TodoApp.Api/Data/DatabaseSeeder.cs` | レガシーの `SeedData` と同等の5件のシードデータ投入。テーブルが空の場合のみ | 2-4 |
| 2-6 | TypeScript 型定義 | `todo-app-client/src/types/todo.ts` | `TodoItem`, `CreateTodoDto`, `UpdateTodoDto`, `Priority`, `FilterParams` 型を定義 | 1-4 |

### 成果物の概要

**`Models/TodoItem.cs`** — レガシーの `TodoItem` クラスを EF Core 対応に変更:
```csharp
namespace TodoApp.Api.Models
{
    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? DueDate { get; set; }
        public Priority Priority { get; set; } = Priority.Medium;
        public bool IsCompleted { get; set; } = false;
    }
}
```

**`Models/Dto/CreateTodoDto.cs`** — バリデーション付きDTO:
```csharp
using System.ComponentModel.DataAnnotations;

namespace TodoApp.Api.Models.Dto
{
    public class CreateTodoDto
    {
        [Required(ErrorMessage = "タイトルは必須です。")]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public int Priority { get; set; } = 1;
    }
}
```

**`types/todo.ts`** — TypeScript型:
```typescript
export interface TodoItem {
  id: number;
  title: string;
  description: string | null;
  createdAt: string;
  dueDate: string | null;
  priority: number;
  priorityText: string;
  isCompleted: boolean;
}

export interface CreateTodoDto {
  title: string;
  description?: string;
  dueDate?: string;
  priority: number;
}

export interface UpdateTodoDto {
  title: string;
  description?: string;
  dueDate?: string;
  priority: number;
}

export interface FilterParams {
  status?: string;
  priority?: string;
  sortField?: string;
  sortDirection?: string;
}
```

---

## Phase 3: ビジネスロジック層実装

### 目標
`ITodoService` / `TodoService` を実装し、レガシーの `TodoRepository` + コードビハインドに分散していたビジネスロジックを集約する。

### タスク一覧

| # | タスク | 作成ファイル | 内容 | 依存 |
|---|--------|------------|------|------|
| 3-1 | ITodoService 定義 | `TodoApp.Api/Services/ITodoService.cs` | 6メソッドのインターフェース定義（GetAllAsync, GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync, ToggleCompleteAsync） | 2-3 |
| 3-2 | TodoService 実装 | `TodoApp.Api/Services/TodoService.cs` | EF Core を使用したCRUD操作の実装。フィルタ/ソートロジックをLINQで実装。Entity ↔ DTO 変換ロジック含む | 3-1, 2-4 |
| 3-3 | Program.cs DI/ミドルウェア構成 | `TodoApp.Api/Program.cs` | DbContext登録、ITodoServiceのDI登録、CORS設定、SPA静的ファイル設定、DB初期化/シード呼び出し | 3-2, 2-5 |

### 成果物の概要

**`Services/TodoService.cs`** — 主要ロジック:

- `GetAllAsync`: EF Core LINQ でフィルタ・ソートを構築。レガシーの「status と priority の同時フィルタ時にメモリフィルタする」問題を解消し、LINQ で統一的にフィルタリング
- `CreateAsync`: `CreatedAt = DateTime.Now` を自動設定（レガシーの `TodoRepository.Add` と同じ動作）
- `UpdateAsync`: `Title`, `Description`, `DueDate`, `Priority` のみ更新（`CreatedAt`, `IsCompleted` は変更しない）
- `ToggleCompleteAsync`: `IsCompleted` をC#側で反転して保存（レガシーのSQL CASE式と同等の結果）
- DTO変換: `PriorityText`（低/中/高）をサービス層で生成

**`Program.cs`** — アプリケーション起動構成:
```csharp
var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("TodoDb")));
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Database initialization
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
    context.Database.EnsureCreated();
    await DatabaseSeeder.SeedAsync(context);
}

// Middleware
app.UseCors();
app.UseStaticFiles();
app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();
```

---

## Phase 4: プレゼンテーション層実装

### 目標
Backend の REST API コントローラーと、Frontend の全ページ・コンポーネントを実装する。

### タスク一覧

| # | タスク | 作成ファイル | 内容 | 依存 |
|---|--------|------------|------|------|
| 4-1 | TodosController 実装 | `TodoApp.Api/Controllers/TodosController.cs` | 6エンドポイント実装。`ITodoService` をDIで注入。入力バリデーション、適切なHTTPステータスコード返却 | 3-2 |
| 4-2 | API 通信モジュール | `todo-app-client/src/api/todoApi.ts` | `fetch` ベースのAPI通信関数群。エラーハンドリング含む | 2-6, 4-1 |
| 4-3 | React Router 設定 | `todo-app-client/src/App.tsx` | ルーティング定義（`/`, `/todos/new`, `/todos/:id`, `/todos/:id/edit`） | 1-5 |
| 4-4 | 一覧ページ実装 | `todo-app-client/src/pages/TodoListPage.tsx`<br/>`todo-app-client/src/components/FilterBar.tsx`<br/>`todo-app-client/src/components/TodoTable.tsx`<br/>`todo-app-client/src/components/TodoRow.tsx`<br/>`todo-app-client/src/components/EmptyState.tsx`<br/>`todo-app-client/src/components/StatusToggle.tsx`<br/>`todo-app-client/src/components/DeleteButton.tsx`<br/>`todo-app-client/src/components/PriorityBadge.tsx` | フィルタ/ソート → URLクエリパラメータで管理。API GET /api/todos でデータ取得。完了切替/削除はAPI呼び出し後にリスト再取得 | 4-2, 4-3 |
| 4-5 | 詳細ページ実装 | `todo-app-client/src/pages/TodoDetailPage.tsx`<br/>`todo-app-client/src/components/DetailCard.tsx` | useParams で ID 取得。API GET /api/todos/:id でデータ取得。編集ボタン → navigate。完了切替/削除 → API呼び出し | 4-2, 4-3 |
| 4-6 | 新規/編集ページ実装 | `todo-app-client/src/pages/TodoFormPage.tsx`<br/>`todo-app-client/src/components/TodoForm.tsx` | id パラメータの有無で新規/編集を判定。フォーム状態をuseStateで管理。バリデーション（タイトル必須）。保存 → POST or PUT | 4-2, 4-3 |

### 成果物の概要

**`Controllers/TodosController.cs`**:
```csharp
[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodosController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItemDto>>> GetAll(
        [FromQuery] string? status,
        [FromQuery] string? priority,
        [FromQuery] string? sortField,
        [FromQuery] string? sortDirection)
    {
        var items = await _todoService.GetAllAsync(status, priority, sortField, sortDirection);
        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoItemDto>> GetById(int id) { ... }

    [HttpPost]
    public async Task<ActionResult<TodoItemDto>> Create(CreateTodoDto dto) { ... }

    [HttpPut("{id}")]
    public async Task<ActionResult<TodoItemDto>> Update(int id, UpdateTodoDto dto) { ... }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) { ... }

    [HttpPatch("{id}/toggle")]
    public async Task<ActionResult<TodoItemDto>> ToggleComplete(int id) { ... }
}
```

**`api/todoApi.ts`**:
```typescript
const API_BASE = '/api/todos';

export const todoApi = {
  getAll: async (params?: FilterParams): Promise<TodoItem[]> => {
    const query = new URLSearchParams(params as Record<string, string>).toString();
    const res = await fetch(`${API_BASE}?${query}`);
    return res.json();
  },
  getById: async (id: number): Promise<TodoItem> => { ... },
  create: async (data: CreateTodoDto): Promise<TodoItem> => { ... },
  update: async (id: number, data: UpdateTodoDto): Promise<TodoItem> => { ... },
  delete: async (id: number): Promise<void> => { ... },
  toggleComplete: async (id: number): Promise<TodoItem> => { ... },
};
```

**`pages/TodoListPage.tsx`** — レガシーの `Default.aspx.cs` に相当:
- `useSearchParams` でフィルタ/ソート状態をURLに保持
- `useEffect` でパラメータ変更時にAPI再取得（レガシーの `BindData()` に相当）
- `FilterBar` に onChange コールバックを渡す
- `TodoTable` にデータとイベントハンドラを渡す

**`pages/TodoFormPage.tsx`** — レガシーの `Edit.aspx.cs` に相当:
- `useParams` で `:id` を取得（レガシーの `Request.QueryString["id"]` に相当）
- id あり → 編集モード（既存データ取得してフォームに反映）
- id なし → 新規作成モード
- 保存時: 編集モードなら `todoApi.update()`、新規なら `todoApi.create()` を呼び出し
- キャンセル: 編集時は詳細画面、新規時は一覧に `navigate()`

---

## Phase 5: 静的リソース・共通UI移行

### 目標
共通レイアウト（Header/Footer）と Tailwind CSS によるスタイリングを完成させる。

### タスク一覧

| # | タスク | 作成ファイル | 内容 | 依存 |
|---|--------|------------|------|------|
| 5-1 | Layout / Header / Footer 実装 | `todo-app-client/src/components/Layout.tsx`<br/>`todo-app-client/src/components/Header.tsx`<br/>`todo-app-client/src/components/Footer.tsx` | レガシー `Site.Master` と同等のレイアウト構造。`<Outlet />` でページコンテンツを表示 | 4-3 |
| 5-2 | index.html 更新 | `todo-app-client/index.html` | `<html lang="ja">`、`<meta charset="utf-8">`、`<meta name="viewport">` 設定 | 1-4 |
| 5-3 | Tailwind CSS スタイリング | 各コンポーネントファイル（更新） | Site.css のスタイルを Tailwind ユーティリティクラスに変換。全コンポーネントにクラス適用 | 5-1, 4-4〜4-6 |

### CSS → Tailwind CSS マッピング

| レガシーCSS | Tailwind CSS クラス |
|-----------|-------------------|
| `body { max-width: 900px; margin: 0 auto; }` | `max-w-4xl mx-auto` |
| `body { padding: 0 16px; }` | `px-4` |
| `body { color: #333; background: #f9f9f9; }` | `text-gray-700 bg-gray-50` |
| `header { border-bottom: 2px solid #007bff; }` | `border-b-2 border-blue-500` |
| `header { padding: 16px 0; margin-bottom: 24px; }` | `py-4 mb-6` |
| `header h1 a { color: #007bff; }` | `text-blue-500 hover:underline` |
| `footer { border-top: 1px solid #ddd; color: #888; }` | `border-t border-gray-300 text-gray-400` |
| `.btn-primary { background: #007bff; }` | `bg-blue-500 hover:bg-blue-700 text-white` |
| `.btn-success { background: #28a745; }` | `bg-green-500 hover:bg-green-700 text-white` |
| `.btn-danger { background: #dc3545; }` | `bg-red-500 hover:bg-red-700 text-white` |
| `.btn-secondary { background: #6c757d; }` | `bg-gray-500 hover:bg-gray-600 text-white` |
| `.badge-low { background: #28a745; }` | `bg-green-500 text-white` |
| `.badge-medium { background: #fd7e14; }` | `bg-orange-500 text-white` |
| `.badge-high { background: #dc3545; }` | `bg-red-500 text-white` |
| `.priority-low { color: #28a745; }` | `text-green-500 font-semibold` |
| `.priority-medium { color: #fd7e14; }` | `text-orange-500 font-semibold` |
| `.priority-high { color: #dc3545; }` | `text-red-500 font-semibold` |
| `table { width: 100%; border-collapse: collapse; }` | `w-full border-collapse` |
| `table th { background: #f0f0f0; font-weight: 600; }` | `bg-gray-100 font-semibold` |
| `table th, td { border: 1px solid #ddd; padding: 10px 12px; }` | `border border-gray-300 px-3 py-2.5` |
| `.form-group { margin-bottom: 16px; }` | `mb-4` |
| `.form-group label { font-weight: 600; }` | `block font-semibold mb-1` |
| `input, textarea, select { width: 100%; padding: 8px 10px; }` | `w-full px-2.5 py-2 border border-gray-300 rounded` |
| `.validation-summary` | `bg-red-100 text-red-700 border border-red-300 p-3 rounded mb-4` |
| `.field-validation-error` | `text-red-500 text-sm` |

---

## Phase 6: 統合とビルド確認

### 目標
Frontend ビルド成果物を Backend から配信する設定を行い、統合環境でのテスト・動作確認を実施する。

### タスク一覧

| # | タスク | 作成/更新ファイル | 内容 | 依存 |
|---|--------|----------------|------|------|
| 6-1 | Frontend ビルド設定 | `todo-app-client/vite.config.ts`（更新） | ビルド出力先を `../TodoApp.Api/wwwroot` に設定 | 5-3 |
| 6-2 | SPA 配信設定 | `TodoApp.Api/Program.cs`（更新） | `UseStaticFiles()`, `MapFallbackToFile("index.html")` の設定確認 | 6-1, 3-3 |
| 6-3 | 統合ビルドスクリプト | プロジェクトルートにビルドスクリプト（任意） | Frontend ビルド → Backend ビルド → 統合実行の手順ドキュメント化 | 6-1, 6-2 |
| 6-4 | 動作確認 | — | 全8ユースケースの動作確認。画面遷移、CRUD操作、フィルタ/ソート、エラーハンドリング | 6-2 |
| 6-5 | レガシーDBの移行確認 | — | 既存の `TodoApp.db` ファイルがモダンアプリで正常に読み込めることを確認 | 6-2 |

### 動作確認チェックリスト

| # | ユースケース | 確認項目 | レガシー対応 |
|---|-----------|---------|------------|
| 1 | UC-01: タスク追加 | フォーム入力→保存→一覧に遷移→新タスク表示 | Edit.aspx(新規) |
| 2 | UC-02: タスク一覧表示 | 初期表示で全タスク表示、空テーブル時メッセージ | Default.aspx |
| 3 | UC-03: タスク詳細表示 | タイトルリンク→詳細画面→全フィールド表示 | Detail.aspx |
| 4 | UC-04: タスク編集 | 詳細→編集→フォームに既存値→保存→一覧 | Edit.aspx(編集) |
| 5 | UC-05: タスク削除 | 確認ダイアログ→OK→削除→一覧更新 | Default/Detail |
| 6 | UC-06: 完了状態切替 | 一覧/詳細で切替→状態反転→画面更新 | Default/Detail |
| 7 | UC-07: フィルタリング | ステータス/優先度フィルタ→該当タスクのみ表示 | Default.aspx |
| 8 | UC-08: ソート | 作成日時/優先度/期限→昇順/降順→正しい順序 | Default.aspx |
| 9 | バリデーション | タイトル未入力で保存→エラーメッセージ表示 | Edit.aspx |
| 10 | ナビゲーション | 全画面遷移パターン（キャンセル含む）が正常 | 全画面 |
| 11 | 日付表示フォーマット | 一覧: yyyy/MM/dd、詳細: yyyy/MM/dd HH:mm | Default/Detail |
| 12 | シードデータ | 初回起動時に5件の初期データが投入される | Global.asax |

---

## フェーズ別サマリー

| フェーズ | タスク数 | 主な成果物 | 依存フェーズ |
|---------|---------|-----------|------------|
| Phase 1: プロジェクト基盤構築 | 7 | プロジェクトスケルトン、設定ファイル | なし |
| Phase 2: データ層実装 | 6 | モデル、DbContext、DTO、TypeScript型 | Phase 1 |
| Phase 3: ビジネスロジック層実装 | 3 | サービス層、DI構成 | Phase 2 |
| Phase 4: プレゼンテーション層実装 | 6 | コントローラー、全ページ、全コンポーネント | Phase 3 |
| Phase 5: 静的リソース・共通UI移行 | 3 | レイアウト、Tailwind スタイリング | Phase 4 |
| Phase 6: 統合とビルド確認 | 5 | 統合ビルド、全UC動作確認 | Phase 5 |
| **合計** | **30** | | |

> **注記**: Phase 4 のタスク 4-4（一覧ページ実装）には8つのコンポーネントファイルの作成が含まれるため、実質的な作業ファイル数は約40ファイルとなる。

---

## ディレクトリ構成（最終形）

```
ws-demo-legacy/
├── src/
│   ├── TodoApp/                    # レガシー（参照用に保持）
│   │   └── ...
│   ├── TodoApp.Api/                # 新規 Backend
│   │   ├── TodoApp.Api.csproj
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json
│   │   ├── Controllers/
│   │   │   └── TodosController.cs
│   │   ├── Services/
│   │   │   ├── ITodoService.cs
│   │   │   └── TodoService.cs
│   │   ├── Data/
│   │   │   ├── TodoDbContext.cs
│   │   │   └── DatabaseSeeder.cs
│   │   ├── Models/
│   │   │   ├── TodoItem.cs
│   │   │   ├── Priority.cs
│   │   │   └── Dto/
│   │   │       ├── TodoItemDto.cs
│   │   │       ├── CreateTodoDto.cs
│   │   │       └── UpdateTodoDto.cs
│   │   └── wwwroot/                # Frontend ビルド出力先
│   │       └── (React ビルド成果物)
│   └── todo-app-client/            # 新規 Frontend
│       ├── package.json
│       ├── tsconfig.json
│       ├── vite.config.ts
│       ├── tailwind.config.js
│       ├── postcss.config.js
│       ├── index.html
│       └── src/
│           ├── main.tsx
│           ├── App.tsx
│           ├── index.css
│           ├── api/
│           │   └── todoApi.ts
│           ├── types/
│           │   └── todo.ts
│           ├── components/
│           │   ├── Layout.tsx
│           │   ├── Header.tsx
│           │   ├── Footer.tsx
│           │   ├── FilterBar.tsx
│           │   ├── TodoTable.tsx
│           │   ├── TodoRow.tsx
│           │   ├── PriorityBadge.tsx
│           │   ├── StatusToggle.tsx
│           │   ├── DeleteButton.tsx
│           │   ├── EmptyState.tsx
│           │   ├── DetailCard.tsx
│           │   └── TodoForm.tsx
│           └── pages/
│               ├── TodoListPage.tsx
│               ├── TodoDetailPage.tsx
│               └── TodoFormPage.tsx
└── docs/
    ├── modern/
    │   ├── architecture-design.md
    │   ├── migration-mapping.md
    │   ├── development-plan.md
    │   └── technical-changes.md
    └── ...
```
