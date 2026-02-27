# マイグレーションマッピングドキュメント

## 1. ファイルマッピング表

### 1.1 レガシー → モダン ファイル対応表

```mermaid
graph LR
    subgraph "レガシー（ASP.NET Web Forms）"
        L1["Site.Master<br/>Site.Master.cs"]
        L2["Default.aspx<br/>Default.aspx.cs"]
        L3["Detail.aspx<br/>Detail.aspx.cs"]
        L4["Edit.aspx<br/>Edit.aspx.cs"]
        L5["Site.css"]
        L6["Models/TodoItem.cs"]
        L7["Data/TodoRepository.cs"]
        L8["Data/DatabaseHelper.cs"]
        L9["Global.asax<br/>Global.asax.cs"]
        L10["web.config"]
        L11["packages.config"]
    end

    subgraph "モダン（React + ASP.NET Core）"
        M1["components/Layout.tsx<br/>components/Header.tsx<br/>components/Footer.tsx"]
        M2["pages/TodoListPage.tsx<br/>components/FilterBar.tsx<br/>components/TodoTable.tsx<br/>components/TodoRow.tsx"]
        M3["pages/TodoDetailPage.tsx<br/>components/DetailCard.tsx"]
        M4["pages/TodoFormPage.tsx<br/>components/TodoForm.tsx"]
        M5["index.css（Tailwind）<br/>tailwind.config.js"]
        M6["Models/TodoItem.cs<br/>Models/Priority.cs<br/>Models/Dto/*.cs<br/>types/todo.ts"]
        M7["Services/TodoService.cs<br/>Services/ITodoService.cs<br/>Controllers/TodosController.cs"]
        M8["Data/TodoDbContext.cs<br/>Data/DatabaseSeeder.cs"]
        M9["Program.cs"]
        M10["appsettings.json"]
        M11["TodoApp.Api.csproj（PackageReference）"]
    end

    L1 --> M1
    L2 --> M2
    L3 --> M3
    L4 --> M4
    L5 --> M5
    L6 --> M6
    L7 --> M7
    L8 --> M8
    L9 --> M9
    L10 --> M10
    L11 --> M11
```

### 1.2 詳細ファイルマッピング表

| # | レガシーファイル | モダンファイル（Backend） | モダンファイル（Frontend） | 変更種別 |
|---|----------------|------------------------|-------------------------|---------|
| 1 | `Site.Master` | — | `components/Layout.tsx` | 置換 |
| 2 | `Site.Master.cs` | — | `components/Header.tsx`, `components/Footer.tsx` | 置換 |
| 3 | `Default.aspx` | — | `pages/TodoListPage.tsx` | 置換 |
| 4 | `Default.aspx.cs` | `Controllers/TodosController.cs`（GET /api/todos） | `pages/TodoListPage.tsx`, `components/FilterBar.tsx` | 分割 |
| 5 | `Default.aspx.designer.cs` | — | — | 削除 |
| 6 | `Detail.aspx` | — | `pages/TodoDetailPage.tsx` | 置換 |
| 7 | `Detail.aspx.cs` | `Controllers/TodosController.cs`（GET/PATCH/DELETE） | `pages/TodoDetailPage.tsx` | 分割 |
| 8 | `Detail.aspx.designer.cs` | — | — | 削除 |
| 9 | `Edit.aspx` | — | `pages/TodoFormPage.tsx` | 置換 |
| 10 | `Edit.aspx.cs` | `Controllers/TodosController.cs`（POST/PUT） | `pages/TodoFormPage.tsx`, `components/TodoForm.tsx` | 分割 |
| 11 | `Edit.aspx.designer.cs` | — | — | 削除 |
| 12 | `Site.css` | — | `index.css` + Tailwind CSS ユーティリティクラス | 置換 |
| 13 | `Models/TodoItem.cs` | `Models/TodoItem.cs`, `Models/Priority.cs` | `types/todo.ts` | 分割・拡張 |
| 14 | `Data/TodoRepository.cs` | `Services/TodoService.cs`, `Data/TodoDbContext.cs` | — | 分割 |
| 15 | `Data/DatabaseHelper.cs` | `Data/TodoDbContext.cs`, `Data/DatabaseSeeder.cs` | — | 分割 |
| 16 | `Global.asax` | `Program.cs` | — | 置換 |
| 17 | `Global.asax.cs` | `Program.cs` | — | 置換 |
| 18 | `web.config` | `appsettings.json` | — | 置換 |
| 19 | `packages.config` | `TodoApp.Api.csproj` | `package.json` | 置換 |
| 20 | `TodoApp.csproj` | `TodoApp.Api.csproj` | — | 置換 |

### 1.3 新規追加ファイル一覧

#### Backend（ASP.NET Core Web API）

| # | ファイル | 説明 |
|---|---------|------|
| 1 | `TodoApp.Api/Program.cs` | アプリケーションエントリーポイント、DI/ミドルウェア構成 |
| 2 | `TodoApp.Api/TodoApp.Api.csproj` | プロジェクトファイル（.NET 8） |
| 3 | `TodoApp.Api/appsettings.json` | 設定ファイル（接続文字列等） |
| 4 | `TodoApp.Api/appsettings.Development.json` | 開発環境設定 |
| 5 | `TodoApp.Api/Controllers/TodosController.cs` | REST API コントローラー |
| 6 | `TodoApp.Api/Services/ITodoService.cs` | サービスインターフェース |
| 7 | `TodoApp.Api/Services/TodoService.cs` | サービス実装 |
| 8 | `TodoApp.Api/Data/TodoDbContext.cs` | EF Core DbContext |
| 9 | `TodoApp.Api/Data/DatabaseSeeder.cs` | シードデータ投入 |
| 10 | `TodoApp.Api/Models/TodoItem.cs` | エンティティモデル |
| 11 | `TodoApp.Api/Models/Priority.cs` | 優先度列挙型 |
| 12 | `TodoApp.Api/Models/Dto/TodoItemDto.cs` | レスポンスDTO |
| 13 | `TodoApp.Api/Models/Dto/CreateTodoDto.cs` | 作成リクエストDTO |
| 14 | `TodoApp.Api/Models/Dto/UpdateTodoDto.cs` | 更新リクエストDTO |

#### Frontend（React + TypeScript）

| # | ファイル | 説明 |
|---|---------|------|
| 1 | `todo-app-client/package.json` | パッケージ定義 |
| 2 | `todo-app-client/tsconfig.json` | TypeScript設定 |
| 3 | `todo-app-client/vite.config.ts` | Vite設定（APIプロキシ含む） |
| 4 | `todo-app-client/tailwind.config.js` | Tailwind CSS設定 |
| 5 | `todo-app-client/postcss.config.js` | PostCSS設定 |
| 6 | `todo-app-client/index.html` | HTMLエントリーポイント |
| 7 | `todo-app-client/src/main.tsx` | Reactエントリーポイント |
| 8 | `todo-app-client/src/App.tsx` | ルーティング定義 |
| 9 | `todo-app-client/src/index.css` | Tailwindディレクティブ |
| 10 | `todo-app-client/src/types/todo.ts` | TypeScript型定義 |
| 11 | `todo-app-client/src/api/todoApi.ts` | API通信モジュール |
| 12 | `todo-app-client/src/components/Layout.tsx` | 共通レイアウト |
| 13 | `todo-app-client/src/components/Header.tsx` | ヘッダー |
| 14 | `todo-app-client/src/components/Footer.tsx` | フッター |
| 15 | `todo-app-client/src/components/FilterBar.tsx` | フィルタ・ソートUI |
| 16 | `todo-app-client/src/components/TodoTable.tsx` | タスクテーブル |
| 17 | `todo-app-client/src/components/TodoRow.tsx` | テーブル行 |
| 18 | `todo-app-client/src/components/PriorityBadge.tsx` | 優先度バッジ |
| 19 | `todo-app-client/src/components/StatusToggle.tsx` | 完了切替 |
| 20 | `todo-app-client/src/components/DeleteButton.tsx` | 削除ボタン |
| 21 | `todo-app-client/src/components/EmptyState.tsx` | 空状態表示 |
| 22 | `todo-app-client/src/components/DetailCard.tsx` | 詳細カード |
| 23 | `todo-app-client/src/components/TodoForm.tsx` | 入力フォーム |
| 24 | `todo-app-client/src/pages/TodoListPage.tsx` | 一覧ページ |
| 25 | `todo-app-client/src/pages/TodoDetailPage.tsx` | 詳細ページ |
| 26 | `todo-app-client/src/pages/TodoFormPage.tsx` | 新規/編集ページ |

### 1.4 削除対象ファイル一覧

| # | ファイル | 理由 |
|---|---------|------|
| 1 | `Default.aspx` | React SPA に置換 |
| 2 | `Default.aspx.cs` | React + API に分割 |
| 3 | `Default.aspx.designer.cs` | Web Forms 自動生成 |
| 4 | `Detail.aspx` | React SPA に置換 |
| 5 | `Detail.aspx.cs` | React + API に分割 |
| 6 | `Detail.aspx.designer.cs` | Web Forms 自動生成 |
| 7 | `Edit.aspx` | React SPA に置換 |
| 8 | `Edit.aspx.cs` | React + API に分割 |
| 9 | `Edit.aspx.designer.cs` | Web Forms 自動生成 |
| 10 | `Site.Master` | React Layout に置換 |
| 11 | `Site.Master.cs` | React コンポーネントに置換 |
| 12 | `Site.Master.designer.cs` | Web Forms 自動生成 |
| 13 | `Site.css` | Tailwind CSS に置換 |
| 14 | `Global.asax` | Program.cs に置換 |
| 15 | `Global.asax.cs` | Program.cs に置換 |
| 16 | `web.config` | appsettings.json に置換 |
| 17 | `packages.config` | csproj PackageReference に置換 |
| 18 | `TodoApp.csproj` | 新 csproj 形式に置換 |
| 19 | `TodoApp.csproj.user` | 不要 |
| 20 | `App.config` | appsettings.json に置換 |

---

## 2. クラス / メソッドマッピング

### 2.1 クラスマッピング

| # | レガシークラス | 名前空間 | モダンクラス | 名前空間 | 変更内容 |
|---|-------------|---------|------------|---------|---------|
| 1 | `TodoItem` | `TodoApp.Models` | `TodoItem` | `TodoApp.Api.Models` | EF Core エンティティに変更、データアノテーション追加 |
| 2 | `Priority` (enum) | `TodoApp.Models` | `Priority` (enum) | `TodoApp.Api.Models` | 変更なし（値互換） |
| 3 | `TodoRepository` | `TodoApp.Data` | `TodoService` | `TodoApp.Api.Services` | リポジトリ → サービスに昇格、EF Core 使用、async化 |
| 4 | `DatabaseHelper` | `TodoApp.Data` | `TodoDbContext` + `DatabaseSeeder` | `TodoApp.Api.Data` | EF Core DbContext + シーダーに分割 |
| 5 | `Default` (Page) | `TodoApp` | `TodosController` (部分) | `TodoApp.Api.Controllers` | GetAll, ToggleComplete, Delete の API化 |
| 6 | `Detail` (Page) | `TodoApp` | `TodosController` (部分) | `TodoApp.Api.Controllers` | GetById, ToggleComplete, Delete の API化 |
| 7 | `Edit` (Page) | `TodoApp` | `TodosController` (部分) | `TodoApp.Api.Controllers` | Create, Update の API化 |
| 8 | `Global` (HttpApplication) | `TodoApp` | — | — | `Program.cs` のトップレベルコードに統合 |
| 9 | `SiteMaster` (MasterPage) | `TodoApp` | — | — | React `Layout` コンポーネントに置換 |
| 10 | — | — | `ITodoService` | `TodoApp.Api.Services` | 新規追加（インターフェース） |
| 11 | — | — | `TodoItemDto` | `TodoApp.Api.Models.Dto` | 新規追加（レスポンスDTO） |
| 12 | — | — | `CreateTodoDto` | `TodoApp.Api.Models.Dto` | 新規追加（作成リクエストDTO） |
| 13 | — | — | `UpdateTodoDto` | `TodoApp.Api.Models.Dto` | 新規追加（更新リクエストDTO） |

### 2.2 メソッドマッピング

#### TodoRepository → TodoService + TodosController

| # | レガシーメソッド | レガシーシグネチャ | モダン（サービス層） | モダン（API層） |
|---|---------------|-----------------|-------------------|----------------|
| 1 | `GetAll` | `List<TodoItem> GetAll(string sortField, string sortDirection, string filter)` | `Task<IEnumerable<TodoItemDto>> GetAllAsync(string? status, string? priority, string? sortField, string? sortDirection)` | `GET /api/todos?status=&priority=&sortField=&sortDirection=` |
| 2 | `GetById` | `TodoItem GetById(int id)` | `Task<TodoItemDto?> GetByIdAsync(int id)` | `GET /api/todos/{id}` |
| 3 | `Add` | `void Add(TodoItem item)` | `Task<TodoItemDto> CreateAsync(CreateTodoDto dto)` | `POST /api/todos` |
| 4 | `Update` | `void Update(TodoItem item)` | `Task<TodoItemDto?> UpdateAsync(int id, UpdateTodoDto dto)` | `PUT /api/todos/{id}` |
| 5 | `Delete` | `void Delete(int id)` | `Task<bool> DeleteAsync(int id)` | `DELETE /api/todos/{id}` |
| 6 | `ToggleComplete` | `void ToggleComplete(int id)` | `Task<TodoItemDto?> ToggleCompleteAsync(int id)` | `PATCH /api/todos/{id}/toggle` |

**主な変更点**:
- すべてのメソッドが `async/await` パターンに変更
- `filter` パラメータが `status` と `priority` の2つに分離（レガシーの「メモリフィルタ」問題を解消）
- 戻り値が `TodoItemDto` に変更（エンティティを直接返さない）
- `Add` → `CreateAsync` にリネーム（RESTful 命名規約に合わせる）

#### コードビハインド → React コンポーネント

| # | レガシーメソッド | クラス | モダン対応 |
|---|---------------|--------|----------|
| 1 | `Page_Load` | `Default` | `TodoListPage` の `useEffect` |
| 2 | `Filter_Changed` | `Default` | `FilterBar` の `onChange` ハンドラ |
| 3 | `rptTodos_ItemCommand` | `Default` | `TodoRow` の `onToggle` / `onDelete` コールバック |
| 4 | `BindData` | `Default` | `TodoListPage` の `fetchTodos()` 関数 |
| 5 | `GetPriorityText` | `Default` | `PriorityBadge` コンポーネント / `types/todo.ts` のユーティリティ関数 |
| 6 | `Page_Load` | `Detail` | `TodoDetailPage` の `useEffect` |
| 7 | `LoadItem` | `Detail` | `TodoDetailPage` の `fetchTodo()` 関数 |
| 8 | `btnEdit_Click` | `Detail` | `useNavigate()` による画面遷移 |
| 9 | `btnToggle_Click` | `Detail` | `todoApi.toggleComplete()` 呼び出し |
| 10 | `btnDelete_Click` | `Detail` | `todoApi.delete()` + `useNavigate()` |
| 11 | `Page_Load` | `Edit` | `TodoFormPage` の `useEffect` |
| 12 | `btnSave_Click` | `Edit` | `TodoForm` の `onSubmit` ハンドラ |
| 13 | `btnCancel_Click` | `Edit` | `useNavigate()` による画面遷移 |

#### DatabaseHelper → TodoDbContext + DatabaseSeeder

| # | レガシーメソッド | モダンメソッド | 変更内容 |
|---|---------------|-------------|---------|
| 1 | `InitializeDatabase()` | `TodoDbContext.OnModelCreating()` + `DatabaseSeeder.SeedAsync()` | テーブル作成はEF Coreが管理、シードは別クラスに分離 |
| 2 | `SeedData()` | `DatabaseSeeder.SeedAsync()` | 非同期化、EF Core の `AddRangeAsync` 使用 |

---

## 3. 設定ファイルマッピング

### 3.1 web.config → appsettings.json

#### 接続文字列

**レガシー（web.config）**:
```xml
<connectionStrings>
  <add name="TodoDb"
       connectionString="Data Source=|DataDirectory|\TodoApp.db;Version=3;"
       providerName="System.Data.SQLite" />
</connectionStrings>
```

**モダン（appsettings.json）**:
```json
{
  "ConnectionStrings": {
    "TodoDb": "Data Source=TodoApp.db"
  }
}
```

| 変更点 | 説明 |
|--------|------|
| `\|DataDirectory\|` の削除 | ASP.NET Core ではファイルはプロジェクトルート相対 |
| `Version=3;` の削除 | Microsoft.Data.Sqlite では不要 |
| `providerName` の削除 | EF Core の `UseSqlite()` で指定 |

#### フレームワーク設定

**レガシー（web.config）**:
```xml
<system.web>
  <compilation debug="true" targetFramework="4.8" />
  <httpRuntime targetFramework="4.8" />
  <globalization fileEncoding="utf-8" requestEncoding="utf-8" responseEncoding="utf-8" />
</system.web>
```

**モダン（appsettings.json / Program.cs）**:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

| レガシー設定 | モダン対応 | 備考 |
|-------------|----------|------|
| `compilation debug="true"` | `launchSettings.json` の `ASPNETCORE_ENVIRONMENT=Development` | 環境変数で制御 |
| `targetFramework="4.8"` | `<TargetFramework>net8.0</TargetFramework>`（csproj） | SDK形式のプロジェクトファイル |
| `globalization utf-8` | .NET Core のデフォルト（UTF-8） | 設定不要 |
| `validateIntegratedModeConfiguration` | 不要 | IIS統合モードの概念なし |

### 3.2 packages.config → csproj PackageReference

**レガシー（packages.config）**:
```xml
<packages>
  <package id="System.Data.SQLite" version="1.0.118" targetFramework="net48" />
  <package id="System.Data.SQLite.Core" version="1.0.118" targetFramework="net48" />
  <package id="Stub.System.Data.SQLite.Core.NetFramework" version="1.0.118.0" />
</packages>
```

**モダン（TodoApp.Api.csproj）**:
```xml
<ItemGroup>
  <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.*" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.*" />
</ItemGroup>
```

| レガシーパッケージ | モダンパッケージ | 備考 |
|-----------------|----------------|------|
| `System.Data.SQLite` | `Microsoft.EntityFrameworkCore.Sqlite` | EF Core 経由でSQLiteアクセス |
| `System.Data.SQLite.Core` | （上記に内包） | Microsoft.Data.Sqlite が内包 |
| `Stub.System.Data.SQLite.Core.NetFramework` | 不要 | .NET Core ネイティブサポート |
| — | `Microsoft.EntityFrameworkCore.Design` | マイグレーション用（開発時のみ） |

### 3.3 接続文字列の取得方法

**レガシー**:
```csharp
string connectionString = ConfigurationManager.ConnectionStrings["TodoDb"].ConnectionString;
```

**モダン**:
```csharp
// Program.cs（DI構成時）
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("TodoDb")));

// TodoService ではDbContextがDIされるため、接続文字列の直接取得は不要
```

---

## 4. UI マッピング

### 4.1 Web Forms コントロール → React コンポーネント対応表

| # | Web Forms コントロール | 画面 | React 対応 | 備考 |
|---|---------------------|------|-----------|------|
| 1 | `Repeater` (rptTodos) | 一覧 | `TodoTable` + `TodoRow` の `map()` | データバインド → props渡し |
| 2 | `DropDownList` (ddlStatusFilter) | 一覧 | `FilterBar` の `<select>` | AutoPostBack → onChange + API再取得 |
| 3 | `DropDownList` (ddlPriorityFilter) | 一覧 | `FilterBar` の `<select>` | AutoPostBack → onChange + API再取得 |
| 4 | `DropDownList` (ddlSortField) | 一覧 | `FilterBar` の `<select>` | AutoPostBack → onChange + API再取得 |
| 5 | `DropDownList` (ddlSortDirection) | 一覧 | `FilterBar` の `<select>` | AutoPostBack → onChange + API再取得 |
| 6 | `Button` (btnFilter) | 一覧 | 不要（即時反映） | React ではonChangeで即座にAPIを呼び出す |
| 7 | `Panel` (pnlEmpty) | 一覧 | `EmptyState` コンポーネント | 条件レンダリング |
| 8 | `LinkButton` (lnkToggle) | 一覧 | `StatusToggle` コンポーネント | PostBack → API PATCH |
| 9 | `LinkButton` (lnkDelete) | 一覧 | `DeleteButton` コンポーネント | PostBack → API DELETE |
| 10 | `Label` (lblTitle等) | 詳細 | `DetailCard` 内の JSX | サーバーコントロール → JSX式 |
| 11 | `Button` (btnEdit) | 詳細 | `<Link>` / `useNavigate()` | Response.Redirect → クライアントルーティング |
| 12 | `Button` (btnToggle) | 詳細 | `<button>` + API呼び出し | PostBack → API PATCH |
| 13 | `Button` (btnDelete) | 詳細 | `DeleteButton` コンポーネント | PostBack → API DELETE |
| 14 | `TextBox` (txtTitle) | 編集 | `<input>` + useState | サーバーコントロール → 制御コンポーネント |
| 15 | `TextBox` (txtDescription) | 編集 | `<textarea>` + useState | MultiLine → textarea |
| 16 | `TextBox` (txtDueDate) | 編集 | `<input type="datetime-local">` + useState | 変更なし |
| 17 | `DropDownList` (ddlPriority) | 編集 | `<select>` + useState | サーバーコントロール → 制御コンポーネント |
| 18 | `RequiredFieldValidator` | 編集 | `TodoForm` 内のバリデーションロジック | サーバーバリデーション → クライアント + サーバー両方 |
| 19 | `ValidationSummary` | 編集 | `TodoForm` 内のエラー表示JSX | ASP.NETコントロール → JSX条件レンダリング |
| 20 | `ContentPlaceHolder` | マスター | React Router `<Outlet />` | サーバーテンプレート → クライアントルーティング |

### 4.2 イベント処理マッピング

| レガシーイベント | 処理方式 | モダン対応 | 処理方式 |
|---------------|---------|-----------|---------|
| `AutoPostBack` (DropDownList変更) | サーバー PostBack | `onChange` → `setState` → `useEffect` | クライアントサイドAPI呼び出し |
| `OnClick` (Button) | サーバー PostBack | `onClick` → `async function` | API呼び出し + ナビゲーション |
| `OnItemCommand` (Repeater) | サーバー PostBack | `onClick` (各行) → API呼び出し | コールバック props |
| `OnClientClick="return confirm()"` | クライアント `confirm()` | `window.confirm()` in onClick | 同等の実装 |
| `Page_Load (!IsPostBack)` | 初回ロード | `useEffect(() => {}, [])` | 初回マウント時のデータ取得 |
| `Response.Redirect` | サーバーリダイレクト | `useNavigate()` | クライアントサイドナビゲーション |
