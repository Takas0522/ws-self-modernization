# 技術的変更点一覧

## 1. フレームワーク変更

### 1.1 全体比較

| カテゴリ | レガシー | モダン |
|---------|---------|--------|
| ランタイム | .NET Framework 4.8 | .NET 8 |
| Webフレームワーク | ASP.NET Web Forms | ASP.NET Core Web API + React SPA |
| アーキテクチャ | サーバーサイドレンダリング（画面遷移型） | SPA + REST API（API駆動型） |
| ホスティング | IIS (Express) | Kestrel（セルフホスト） |
| プロジェクト形式 | 従来型 csproj | SDK 形式 csproj |
| ビルドシステム | MSBuild 15.0 | dotnet CLI + Vite |
| 言語 | C# + Web Forms マークアップ | C#（Backend）+ TypeScript（Frontend） |

### 1.2 ライフサイクルの違い

```mermaid
graph TB
    subgraph "レガシー: ASP.NET Web Forms ページライフサイクル"
        direction TB
        WF1["ブラウザ"] -->|"HTTP Request"| WF2["Page_Init"]
        WF2 --> WF3["Page_Load<br/>(!IsPostBack判定)"]
        WF3 --> WF4["イベントハンドラ<br/>(btnSave_Click等)"]
        WF4 --> WF5["Page_Render<br/>(HTML生成)"]
        WF5 -->|"HTML Response"| WF1
        WF3 -->|"PostBack"| WF3
    end

    subgraph "モダン: React SPA + API"
        direction TB
        M1["ブラウザ（React）"] -->|"初回: index.html取得"| M2["Kestrel<br/>静的ファイル配信"]
        M2 -->|"React アプリ起動"| M1
        M1 -->|"API呼び出し<br/>fetch('/api/todos')"| M3["TodosController<br/>アクションメソッド"]
        M3 --> M4["TodoService"]
        M4 --> M5["TodoDbContext"]
        M5 -->|"JSON Response"| M1
        M1 -->|"仮想DOM更新"| M1
    end
```

| 側面 | レガシー | モダン |
|------|---------|--------|
| 画面描画 | サーバーでHTMLを生成し全体を送信 | クライアントでReactが仮想DOMを更新 |
| 画面遷移 | `Response.Redirect` → 新しいHTTPリクエスト | React Router → URLのみ変更（SPA内遷移） |
| イベント処理 | PostBack（フォーム全体をサーバーに送信） | API呼び出し（必要なデータのみJSON送受信） |
| 状態管理 | ViewState（隠しフィールドで状態保持） | React useState / URLパラメータ |
| データバインド | `DataBind()` + `Eval()` + Repeater | JSX内の `map()` + props |

### 1.3 状態管理の変更

| 状態の種類 | レガシー | モダン |
|-----------|---------|--------|
| フォーム入力値 | ViewState + サーバーコントロール | React `useState` |
| フィルタ/ソート選択 | ViewState + DropDownList SelectedValue | URLクエリパラメータ（`useSearchParams`） |
| 現在のページ/画面 | URLパス（各.aspxファイル） | React Router（クライアントサイドルーティング） |
| エンティティデータ | サーバーメモリ（PostBack間で再取得） | `useEffect` で必要時にAPI呼び出し |
| 認証/セッション | ASP.NET セッション状態（未使用） | なし（未使用のまま） |

---

## 2. パッケージ変更

### 2.1 Backend パッケージ

#### 廃止パッケージ

| パッケージ | バージョン | 廃止理由 | 代替 |
|-----------|----------|---------|------|
| `System.Data.SQLite` | 1.0.118 | .NET Framework 専用 | `Microsoft.EntityFrameworkCore.Sqlite` |
| `System.Data.SQLite.Core` | 1.0.118 | 上記に依存 | 同上 |
| `Stub.System.Data.SQLite.Core.NetFramework` | 1.0.118.0 | .NET Framework ネイティブバイナリ | 不要（.NET Core にはネイティブサポートあり） |
| `MSBuild.Microsoft.VisualStudio.Web.targets` | 14.0.0.3 | SDK形式csprojでは不要 | .NET SDK 組み込み |

#### 新規追加パッケージ

| パッケージ | バージョン | 用途 |
|-----------|----------|------|
| `Microsoft.EntityFrameworkCore.Sqlite` | 8.0.* | EF Core SQLite プロバイダ |
| `Microsoft.EntityFrameworkCore.Design` | 8.0.* | EF Core マイグレーションツール（開発時のみ） |

#### .NET Framework アセンブリ → .NET 8 対応

| レガシーアセンブリ | モダン対応 | 備考 |
|------------------|----------|------|
| `System.Configuration` | `Microsoft.Extensions.Configuration` | .NET Core 組み込み |
| `System.Data.SQLite` | `Microsoft.Data.Sqlite`（EF Core経由） | EF Core が内部で使用 |
| `System.Web` | `Microsoft.AspNetCore.*` | ASP.NET Core 基盤 |
| `System.Web.Extensions` | 不要 | AJAX 機能は React が担当 |
| `System.Web.Services` | 不要 | REST API に置換 |
| `System` / `System.Core` | .NET 8 ランタイムに内包 | 暗黙参照 |

### 2.2 Frontend パッケージ（すべて新規）

| パッケージ | バージョン | 用途 |
|-----------|----------|------|
| `react` | ^18 | UIライブラリ |
| `react-dom` | ^18 | DOM レンダリング |
| `react-router-dom` | ^6 | クライアントサイドルーティング |
| `typescript` | ^5 | 型安全な開発 |

#### 開発依存パッケージ

| パッケージ | バージョン | 用途 |
|-----------|----------|------|
| `vite` | ^5 | ビルドツール・開発サーバー |
| `@vitejs/plugin-react` | ^4 | Vite用Reactプラグイン |
| `@types/react` | ^18 | React型定義 |
| `@types/react-dom` | ^18 | ReactDOM型定義 |
| `tailwindcss` | ^3 | ユーティリティファーストCSS |
| `postcss` | ^8 | CSSプリプロセッサ |
| `autoprefixer` | ^10 | ベンダープレフィックス自動付与 |

---

## 3. コーディングパターン変更

### 3.1 イベント駆動 → API駆動

#### レガシー: Web Forms イベント駆動パターン

```csharp
// Default.aspx.cs - PostBack ベースのイベント処理
public partial class Default : Page
{
    private TodoRepository _repository = new TodoRepository();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            BindData();
    }

    protected void Filter_Changed(object sender, EventArgs e)
    {
        BindData();  // PostBack でサーバー側のメソッドが呼ばれる
    }

    protected void rptTodos_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int id = Convert.ToInt32(e.CommandArgument);
        if (e.CommandName == "Delete")
            _repository.Delete(id);
        BindData();  // 削除後に再バインド
    }
}
```

#### モダン: REST API + React パターン

```csharp
// TodosController.cs - RESTful API
[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodosController(ITodoService todoService)
    {
        _todoService = todoService;  // DIで注入
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItemDto>>> GetAll(
        [FromQuery] string? status, [FromQuery] string? priority,
        [FromQuery] string? sortField, [FromQuery] string? sortDirection)
    {
        var items = await _todoService.GetAllAsync(status, priority, sortField, sortDirection);
        return Ok(items);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _todoService.DeleteAsync(id);
        return result ? NoContent() : NotFound();
    }
}
```

```typescript
// TodoListPage.tsx - React コンポーネント
const TodoListPage: React.FC = () => {
  const [todos, setTodos] = useState<TodoItem[]>([]);
  const [searchParams, setSearchParams] = useSearchParams();

  useEffect(() => {
    const fetchTodos = async () => {
      const params: FilterParams = {
        status: searchParams.get('status') || undefined,
        priority: searchParams.get('priority') || undefined,
        sortField: searchParams.get('sortField') || undefined,
        sortDirection: searchParams.get('sortDirection') || undefined,
      };
      const data = await todoApi.getAll(params);
      setTodos(data);
    };
    fetchTodos();
  }, [searchParams]);

  const handleDelete = async (id: number) => {
    if (window.confirm('このタスクを削除してもよろしいですか？')) {
      await todoApi.delete(id);
      // API再呼び出しで一覧更新
      const data = await todoApi.getAll();
      setTodos(data);
    }
  };

  return ( /* JSX */ );
};
```

### 3.2 設定管理の変更

#### レガシー: ConfigurationManager パターン

```csharp
// web.config から接続文字列を読み取り
using System.Configuration;

public class TodoRepository
{
    private readonly string _connectionString;

    public TodoRepository()
    {
        // ConfigurationManager で直接アクセス
        _connectionString = ConfigurationManager.ConnectionStrings["TodoDb"].ConnectionString;
    }
}
```

#### モダン: IConfiguration + DI パターン

```csharp
// appsettings.json
{
  "ConnectionStrings": {
    "TodoDb": "Data Source=TodoApp.db"
  }
}

// Program.cs で DI 設定
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("TodoDb")));

// TodoService では DbContext が DI される（接続文字列を直接扱わない）
public class TodoService : ITodoService
{
    private readonly TodoDbContext _context;

    public TodoService(TodoDbContext context)
    {
        _context = context;  // DI で注入
    }
}
```

### 3.3 DI パターンの導入

#### レガシー: 直接インスタンス化

```csharp
// Default.aspx.cs - リポジトリを直接 new する
public partial class Default : Page
{
    private TodoRepository _repository = new TodoRepository();
    // ...
}

// Edit.aspx.cs - メソッド内でも new する
protected void btnSave_Click(object sender, EventArgs e)
{
    var repo = new TodoRepository();
    // ...
}
```

#### モダン: コンストラクタインジェクション

```csharp
// DI 登録 (Program.cs)
builder.Services.AddDbContext<TodoDbContext>(options => ...);
builder.Services.AddScoped<ITodoService, TodoService>();

// コントローラー - インターフェースに依存
public class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodosController(ITodoService todoService)  // DI
    {
        _todoService = todoService;
    }
}

// サービス - DbContext に依存
public class TodoService : ITodoService
{
    private readonly TodoDbContext _context;

    public TodoService(TodoDbContext context)  // DI
    {
        _context = context;
    }
}
```

```mermaid
graph TB
    subgraph "レガシー: 直接依存"
        LP["Default.aspx.cs"] -->|"new"| LR["TodoRepository"]
        LR -->|"new SQLiteConnection"| LD["SQLite"]
    end

    subgraph "モダン: DI による間接依存"
        MC["TodosController"] -->|"ITodoService"| MS["TodoService"]
        MS -->|"TodoDbContext"| MD["SQLite"]
        MPRG["Program.cs<br/>DI Container"] -.->|"解決"| MC
        MPRG -.->|"解決"| MS
        MPRG -.->|"解決"| MD
    end
```

### 3.4 日付フォーマット互換性の対応

#### 課題

レガシーの SQLite データベースでは日付を `yyyy-MM-dd HH:mm:ss` 形式の TEXT カラムとして格納している（`TodoRepository.DateFormat` 定数で定義）。一方、EF Core SQLite プロバイダはデフォルトで `yyyy-MM-dd HH:mm:ss.fffffff` 形式（マイクロ秒精度）を使用するため、既存データの読み取り・新規データの書き込みで互換性の問題が生じる。

```mermaid
graph LR
    subgraph "レガシー（現行）"
        L1["TodoRepository"]
        L2["DateFormat = 'yyyy-MM-dd HH:mm:ss'"]
        L3["SQLite TEXT カラム<br/>例: '2025-01-10 14:30:00'"]
        L1 -->|"ToString(DateFormat)"| L3
        L3 -->|"ParseExact(DateFormats)"| L1
    end

    subgraph "モダン（未対策の場合）"
        M1["EF Core SQLite Provider"]
        M2["デフォルト: 'yyyy-MM-dd HH:mm:ss.fffffff'"]
        M3["SQLite TEXT カラム<br/>例: '2025-01-10 14:30:00.0000000'"]
        M1 -->|"デフォルト変換"| M3
        M3 -.->|"❌ 既存データのパース失敗"| M1
    end

    subgraph "モダン（ValueConverter 適用後）"
        V1["EF Core + ValueConverter"]
        V2["DateFormat = 'yyyy-MM-dd HH:mm:ss'"]
        V3["SQLite TEXT カラム<br/>例: '2025-01-10 14:30:00'"]
        V1 -->|"ToString(DateFormat)"| V3
        V3 -->|"ParseExact(DateFormat)"| V1
    end
```

#### 解決策: ValueConverter の適用

`TodoDbContext.OnModelCreating` で `ValueConverter` を設定し、レガシーと同一のフォーマットで日付の読み書きを行う。

```csharp
// レガシーの TodoRepository.DateFormat と同一のフォーマット
private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

// DateTime → string（書き込み時）/ string → DateTime（読み取り時）の変換
var dateTimeConverter = new ValueConverter<DateTime, string>(
    v => v.ToString(DateFormat, CultureInfo.InvariantCulture),
    v => DateTime.ParseExact(v, DateFormat, CultureInfo.InvariantCulture));

var nullableDateTimeConverter = new ValueConverter<DateTime?, string?>(
    v => v.HasValue
        ? v.Value.ToString(DateFormat, CultureInfo.InvariantCulture)
        : null,
    v => !string.IsNullOrEmpty(v)
        ? DateTime.ParseExact(v, DateFormat, CultureInfo.InvariantCulture)
        : (DateTime?)null);

// エンティティ設定で適用
entity.Property(e => e.CreatedAt)
    .HasColumnType("TEXT")
    .HasConversion(dateTimeConverter);

entity.Property(e => e.DueDate)
    .HasColumnType("TEXT")
    .HasConversion(nullableDateTimeConverter);
```

#### 互換性の保証

| 項目 | 保証内容 |
|------|---------|
| 既存データの読み取り | `yyyy-MM-dd HH:mm:ss` 形式のTEXT値を `DateTime.ParseExact` で正しくパース |
| 新規データの書き込み | `DateTime.ToString("yyyy-MM-dd HH:mm:ss")` でレガシーと同一形式で格納 |
| 更新データの書き込み | 同上。更新時もフォーマットが変わらない |
| 既存DBファイルの変更 | **不要**。カラム型の変更やデータ移行スクリプトは必要ない |
| マイクロ秒精度 | レガシーと同様に秒精度で格納（マイクロ秒は切り捨て） |
| レガシーとの併用 | ValueConverter によりフォーマットが統一されるため、同一DBファイルをレガシー・モダン両方から安全にアクセス可能 |

> **注記**: レガシーの `TodoRepository` では読み取り時に `DateFormats` 配列（`yyyy-MM-dd HH:mm:ss`, `o`, `yyyy-MM-dd'T'HH:mm:ss.fffffffzzz`, `yyyy-MM-dd'T'HH:mm:ss.fffffff`）で複数フォーマットに対応していたが、ValueConverter により書き込みフォーマットが統一されるため、モダン版では単一フォーマットでの ParseExact で十分である。

### 3.5 データアクセスパターンの変更

#### レガシー: 生SQL + 手動マッピング

```csharp
public List<TodoItem> GetAll(string sortField, string sortDirection, string filter)
{
    var items = new List<TodoItem>();
    string sql = "SELECT Id, Title, Description, CreatedAt, DueDate, Priority, IsCompleted FROM TodoItems";

    // SQL文字列を動的に組み立て
    if (!string.IsNullOrEmpty(filter))
    {
        switch (filter.ToLower())
        {
            case "completed": sql += " WHERE IsCompleted = 1"; break;
            case "incomplete": sql += " WHERE IsCompleted = 0"; break;
            // ...
        }
    }

    using (var connection = new SQLiteConnection(_connectionString))
    {
        connection.Open();
        using (var command = new SQLiteCommand(sql, connection))
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                items.Add(MapToTodoItem(reader));  // 手動マッピング
            }
        }
    }
    return items;
}

private TodoItem MapToTodoItem(SQLiteDataReader reader)
{
    return new TodoItem
    {
        Id = Convert.ToInt32(reader["Id"]),
        Title = reader["Title"].ToString(),
        // ... 各フィールドを手動で変換
    };
}
```

#### モダン: EF Core LINQ

```csharp
public async Task<IEnumerable<TodoItemDto>> GetAllAsync(
    string? status, string? priority, string? sortField, string? sortDirection)
{
    IQueryable<TodoItem> query = _context.TodoItems;

    // フィルタ（LINQ で型安全に構築）
    if (!string.IsNullOrEmpty(status))
    {
        query = status switch
        {
            "completed" => query.Where(t => t.IsCompleted),
            "incomplete" => query.Where(t => !t.IsCompleted),
            _ => query
        };
    }

    if (!string.IsNullOrEmpty(priority))
    {
        query = priority switch
        {
            "low" => query.Where(t => t.Priority == Priority.Low),
            "medium" => query.Where(t => t.Priority == Priority.Medium),
            "high" => query.Where(t => t.Priority == Priority.High),
            _ => query
        };
    }

    // ソート
    query = (sortField?.ToLower()) switch
    {
        "priority" => sortDirection == "DESC"
            ? query.OrderByDescending(t => t.Priority)
            : query.OrderBy(t => t.Priority),
        "duedate" => sortDirection == "DESC"
            ? query.OrderByDescending(t => t.DueDate)
            : query.OrderBy(t => t.DueDate),
        _ => query.OrderByDescending(t => t.CreatedAt)
    };

    var items = await query.ToListAsync();
    return items.Select(MapToDto);
}
```

**改善点**:
- SQL文字列の動的組み立て → LINQ による型安全なクエリ構築
- 手動マッピング → EF Core の自動マッピング
- フィルタの「メモリフィルタ問題」（ステータス+優先度の同時フィルタ時に優先度がC#のLINQでフィルタされていた）を解消し、すべてのフィルタをIQueryableで統一的に適用
- 同期処理 → async/await パターン
- `using` ブロックでの手動接続管理 → DbContext のライフサイクルをDIコンテナが管理

### 3.5 バリデーションの変更

#### レガシー: ASP.NET バリデーションコントロール

```aspx
<!-- Edit.aspx -->
<asp:RequiredFieldValidator ID="rfvTitle" runat="server"
    ControlToValidate="txtTitle"
    ErrorMessage="タイトルは必須です。"
    Display="Dynamic" />

<asp:ValidationSummary ID="ValidationSummary1" runat="server" />
```

```csharp
// Edit.aspx.cs
protected void btnSave_Click(object sender, EventArgs e)
{
    if (!Page.IsValid)  // サーバーサイドバリデーション
        return;
    // ...
}
```

#### モダン: DataAnnotations + React フォームバリデーション

```csharp
// Backend: DTO にバリデーション属性
public class CreateTodoDto
{
    [Required(ErrorMessage = "タイトルは必須です。")]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public int Priority { get; set; } = 1;
}

// Controller: ModelState 自動検証
[HttpPost]
public async Task<ActionResult<TodoItemDto>> Create(CreateTodoDto dto)
{
    // [ApiController] 属性により、ModelState が無効の場合は
    // 自動的に 400 Bad Request が返される
    var result = await _todoService.CreateAsync(dto);
    return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
}
```

```typescript
// Frontend: React フォームバリデーション
const TodoForm: React.FC = () => {
  const [title, setTitle] = useState('');
  const [errors, setErrors] = useState<Record<string, string>>({});

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    // クライアントサイドバリデーション
    if (!title.trim()) {
      setErrors({ title: 'タイトルは必須です。' });
      return;
    }

    try {
      await todoApi.create({ title: title.trim(), ... });
      navigate('/');
    } catch (err: any) {
      // サーバーサイドバリデーションエラーの表示
      if (err.errors) {
        setErrors(err.errors);
      }
    }
  };

  return (
    <form onSubmit={handleSubmit}>
      <input value={title} onChange={e => setTitle(e.target.value)} />
      {errors.title && <span className="text-red-500 text-sm">{errors.title}</span>}
      {/* ... */}
    </form>
  );
};
```

### 3.6 ルーティングの変更

| 側面 | レガシー | モダン |
|------|---------|--------|
| ルーティング方式 | ファイルベース（各.aspxファイル） | 定義ベース（React Router + ASP.NET Core属性ルーティング） |
| URL構造 | `/Default.aspx`, `/Detail.aspx?id=1` | `/`, `/todos/1` |
| パラメータ渡し | クエリ文字列（`Request.QueryString["id"]`） | パスパラメータ（`useParams()`） + クエリパラメータ |
| 画面遷移 | `Response.Redirect`（サーバーサイド） | `useNavigate()`（クライアントサイド） |
| リンク生成 | HTML `<a>` タグに直接URL記述 | `<Link to="">` コンポーネント |

#### URL マッピング

| レガシーURL | モダンURL（画面） | モダンURL（API） |
|-----------|----------------|----------------|
| `/Default.aspx` | `/` | `GET /api/todos` |
| `/Detail.aspx?id=1` | `/todos/1` | `GET /api/todos/1` |
| `/Edit.aspx` | `/todos/new` | `POST /api/todos` |
| `/Edit.aspx?id=1` | `/todos/1/edit` | `PUT /api/todos/1` |

### 3.7 XSS サニタイズの変更

| レガシー | モダン |
|---------|--------|
| `Server.HtmlEncode()` で手動エスケープ | React の JSX が自動的にエスケープ |
| 一部のフィールドでのみ実施 | 全フィールドで自動的に適用 |
| `Eval()` のXSSリスク | `dangerouslySetInnerHTML` を使わない限り安全 |

### 3.8 エラーハンドリングの変更

| シナリオ | レガシー | モダン |
|---------|---------|--------|
| ID不正/レコード不在 | `Response.Redirect("Default.aspx")` | API: `404 Not Found`、React: エラーメッセージ表示 or ナビゲーション |
| バリデーションエラー | `RequiredFieldValidator` | API: `400 Bad Request` + エラーJSON、React: フォームエラー表示 |
| DB接続エラー | ハンドリングなし | グローバル例外ハンドラ（`UseExceptionHandler`） |
| 予期しないエラー | ASP.NET デフォルトエラーページ | `Problem Details` 形式のJSONレスポンス |

---

## 4. ビジネス要件の実現性確認

全16件のビジネスルール（BR-01〜BR-16）がモダンアーキテクチャで実現可能であることを確認する。

| ルールID | ルール | モダンでの実現方法 | 互換性 |
|---------|--------|----------------|--------|
| BR-01 | タイトル必須 | `[Required]` 属性 + React バリデーション | ✅ 完全互換 |
| BR-02 | 説明は任意 | `string?` nullable + DTO定義 | ✅ 完全互換 |
| BR-03 | 期限日時は任意 | `DateTime?` nullable | ✅ 完全互換 |
| BR-04 | 優先度デフォルトは中 | モデルのデフォルト値 + フォーム初期値 | ✅ 完全互換 |
| BR-05 | 完了デフォルトはfalse | モデルのデフォルト値 | ✅ 完全互換 |
| BR-06 | 作成日時は自動設定 | `TodoService.CreateAsync` で `DateTime.Now` 設定 | ✅ 完全互換 |
| BR-07 | 作成日時は編集で変更されない | `UpdateAsync` で `CreatedAt` を更新しない | ✅ 完全互換 |
| BR-08 | 完了状態は編集画面から変更不可 | `UpdateTodoDto` に `IsCompleted` を含めない | ✅ 完全互換 |
| BR-09 | 物理削除 | `_context.TodoItems.Remove()` | ✅ 完全互換 |
| BR-10 | 削除前に確認ダイアログ | `window.confirm()` | ✅ 完全互換 |
| BR-11 | 完了切替は確認なしで即時 | API呼び出し直後に状態更新 | ✅ 完全互換 |
| BR-12 | シードデータ5件 | `DatabaseSeeder.SeedAsync()` | ✅ 完全互換 |
| BR-13 | シードはテーブル空時のみ | `!await context.TodoItems.AnyAsync()` で判定 | ✅ 完全互換 |
| BR-14 | フィルタとソートの同時適用 | LINQ の `Where` + `OrderBy` チェーン | ✅ 完全互換 |
| BR-15 | ステータス+優先度の同時フィルタ | LINQ で両条件を `Where` チェーン（改善：メモリフィルタ廃止） | ✅ 改善互換 |
| BR-16 | 作成日時のデフォルトソートは降順 | `OrderByDescending(t => t.CreatedAt)` | ✅ 完全互換 |

> **すべてのビジネスルールがモダンアーキテクチャで完全に実現可能であることを確認済み。**
> BR-15（ステータス+優先度の同時フィルタ）については、レガシーの「メモリフィルタ」方式からLINQ統一方式に改善されている。
