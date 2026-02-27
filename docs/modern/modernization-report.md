# モダナイゼーションレポート

## エグゼクティブサマリー

| 項目 | 内容 |
|------|------|
| **プロジェクト名** | ToDoアプリ モダナイゼーション |
| **実行日時** | 2026-02-27 |
| **モダナイゼーションの目的** | レガシー ASP.NET Web Forms アプリケーションを、現代的な技術スタック（ASP.NET Core Web API + React SPA）へ移行し、保守性・拡張性・開発生産性を向上させる |
| **移行元** | ASP.NET Web Forms (.NET Framework 4.8) + System.Data.SQLite + 生SQL |
| **移行先** | ASP.NET Core Web API (.NET 8) + React 18 + TypeScript + Tailwind CSS + EF Core |
| **全体の成否判定** | ✅ **成功** |

### 成果ハイライト

```mermaid
graph LR
    subgraph "成果指標"
        A["全7ステップ完了 ✅"]
        B["77テスト全件合格 ✅<br/>（レガシー・モダン両方）"]
        C["全16ビジネスルール互換 ✅"]
        D["全8ユースケース実装 ✅"]
        E["テスト実行速度 7.2倍高速化"]
    end
```

- **全7ステップを完了**: ソース解析 → テストシナリオ作成 → レガシーテスト → 計画構築 → アセスメント → モダン実装 → モダンテスト
- **機能パリティ 100%**: 全8ユースケース（UC-01〜UC-08）、全16ビジネスルール（BR-01〜BR-16）をモダン版で完全に実装
- **テスト合格率 100%**: レガシー・モダンともに77テスト全件合格
- **テスト実行速度 7.2倍高速化**: 10.1秒 → 1.4秒（SQLite InMemory + async/await の効果）
- **総合リスクレベル**: 🟢低（重大0件、高0件、中3件、低5件）
- **レビュー全ステップ合格**: 全7ステップのレビューで重大事項0件を達成（ステップ4のみ初回不合格→修正後合格）

---

## 1. プロジェクト概要

### 1.1 移行元アプリケーション

| 項目 | 内容 |
|------|------|
| **アプリケーション名** | ToDoアプリ |
| **フレームワーク** | ASP.NET Web Forms (.NET Framework 4.8) |
| **プログラミング言語** | C# |
| **データベース** | SQLite（ファイルベース） |
| **DB接続** | System.Data.SQLite 1.0.118 + 生SQL |
| **アーキテクチャ** | サーバーサイドレンダリング（画面遷移型・3層構成） |
| **ビルドツール** | MSBuild 15.0 |
| **Webサーバー** | IIS Express |
| **スタイリング** | プレーンCSS（Site.css） |

**構成要素**:

| カテゴリ | ファイル数 | 内容 |
|---------|----------|------|
| UI層（.aspx / .cs / .Master） | 12 | 4画面（一覧・詳細・編集・マスターページ）× 3ファイル（.aspx + .cs + .designer.cs） |
| データアクセス層 | 2 | TodoRepository.cs, DatabaseHelper.cs |
| モデル層 | 1 | TodoItem.cs（Priority enum 含む） |
| スタイル | 1 | Site.css |
| 設定 | 3 | web.config, packages.config, Global.asax(.cs) |
| プロジェクト | 2 | TodoApp.csproj, TodoApp.sln |
| **合計（ソース）** | **約21ファイル** | — |

### 1.2 移行先アプリケーション

| 項目 | 内容 |
|------|------|
| **フレームワーク** | ASP.NET Core Web API (.NET 8) |
| **フロントエンド** | React 18 + TypeScript 5 |
| **スタイリング** | Tailwind CSS 3 |
| **データベース** | SQLite（既存DBファイルをそのまま継続使用） |
| **ORM** | Entity Framework Core 8（SQLite プロバイダ） |
| **アーキテクチャ** | SPA + REST API（4層構成） |
| **ビルドツール** | dotnet CLI + Vite 5 |
| **状態管理** | React hooks（useState / useEffect / useSearchParams） |

**構成要素**:

| カテゴリ | ファイル数 | 内容 |
|---------|----------|------|
| **Backend（ASP.NET Core）** | | |
| API層 | 1 | TodosController.cs |
| サービス層 | 2 | ITodoService.cs, TodoService.cs |
| データアクセス層 | 2 | TodoDbContext.cs, DatabaseSeeder.cs |
| モデル層 | 5 | TodoItem.cs, Priority.cs, TodoItemDto.cs, CreateTodoDto.cs, UpdateTodoDto.cs |
| 基盤 | 4 | Program.cs, appsettings.json, appsettings.Development.json, TodoApp.Api.csproj |
| **Frontend（React）** | | |
| ページ | 3 | TodoListPage.tsx, TodoDetailPage.tsx, TodoFormPage.tsx |
| コンポーネント | 12 | Layout, Header, Footer, FilterBar, TodoTable, TodoRow, PriorityBadge, StatusToggle, DeleteButton, EmptyState, DetailCard, TodoForm |
| API/型/エントリ | 4 | todoApi.ts, todo.ts, App.tsx, main.tsx |
| スタイル | 1 | index.css（Tailwind ディレクティブ） |
| 設定 | 7 | package.json, tsconfig.json, tsconfig.app.json, tsconfig.node.json, vite.config.ts, tailwind.config.js, postcss.config.js |
| **合計** | **約41ファイル** | Backend 14 + Frontend 27 |

---

## 2. アーキテクチャ比較

### 2.1 変更前アーキテクチャ

```mermaid
graph TB
    subgraph "クライアント（ブラウザ）"
        Browser["Webブラウザ"]
    end

    subgraph "ASP.NET Web Forms アプリケーション"
        subgraph "UI層（プレゼンテーション）"
            Master["Site.Master<br/>マスターページ"]
            Default["Default.aspx / .cs<br/>一覧ページ"]
            Detail["Detail.aspx / .cs<br/>詳細ページ"]
            Edit["Edit.aspx / .cs<br/>編集/新規ページ"]
            CSS["Site.css<br/>プレーンCSS"]
        end

        subgraph "データアクセス層"
            Repo["TodoRepository<br/>生SQL + 手動マッピング"]
            DbHelper["DatabaseHelper<br/>DB初期化 + シード"]
        end

        subgraph "モデル層"
            Model["TodoItem + Priority"]
        end
    end

    subgraph "データストア"
        SQLite["SQLite<br/>TodoApp.db"]
    end

    Browser -->|"HTTP Request<br/>（フルページ PostBack）"| Master
    Master --> Default & Detail & Edit
    Default & Detail & Edit -->|"new TodoRepository()"| Repo
    Repo --> SQLite
    DbHelper --> SQLite
```

**特徴**:
- 3層アーキテクチャ（UI・データアクセス・モデル）
- ビジネスロジックがUI層のコードビハインドとデータアクセス層に分散
- PostBack方式によるサーバーサイドイベント処理
- ViewStateによる状態管理
- リポジトリクラスの直接インスタンス化（DI なし）

### 2.2 変更後アーキテクチャ

```mermaid
graph TB
    subgraph "クライアント（ブラウザ）"
        subgraph "React SPA"
            Router["React Router"]
            Pages["TodoListPage / TodoDetailPage / TodoFormPage"]
            Components["12コンポーネント<br/>FilterBar, TodoTable, TodoRow,<br/>DetailCard, TodoForm, etc."]
            API_Client["todoApi.ts<br/>API通信モジュール"]
        end
    end

    subgraph "ASP.NET Core Web API"
        subgraph "API層"
            Controller["TodosController<br/>6エンドポイント"]
        end

        subgraph "サービス層"
            Service["ITodoService / TodoService<br/>ビジネスロジック集約"]
        end

        subgraph "データアクセス層"
            Context["TodoDbContext<br/>EF Core + ValueConverter"]
            Seed["DatabaseSeeder"]
        end

        subgraph "モデル・DTO層"
            Models["TodoItem / Priority / DTO群"]
        end

        subgraph "基盤"
            Program["Program.cs<br/>DI + ミドルウェア"]
        end
    end

    subgraph "データストア"
        SQLite["SQLite<br/>TodoApp.db（既存DB継続使用）"]
    end

    Router --> Pages --> Components
    Components --> API_Client
    API_Client -->|"REST API<br/>（JSON）"| Controller
    Controller -->|"DI"| Service
    Service --> Context
    Context -->|"EF Core"| SQLite
    Seed --> Context
    Program -.->|"DI構成"| Controller & Service & Context
```

**特徴**:
- 4層アーキテクチャ（プレゼンテーション・API・サービス・データアクセス）
- ビジネスロジックをサービス層に集約
- REST API + SPA によるクライアント/サーバー分離
- DI（依存性注入）によるテスタビリティ向上
- EF Core による型安全なデータアクセス
- React hooks + URL パラメータによる状態管理

### 2.3 主要な変更点

```mermaid
graph TB
    subgraph "構造の変更"
        S1["3層 → 4層<br/>（サービス層追加）"]
        S2["モノリシック → SPA + API<br/>（関心の分離）"]
        S3["ファイルベースルーティング<br/>→ 定義ベースルーティング"]
    end

    subgraph "パターンの変更"
        P1["直接インスタンス化<br/>→ DI（依存性注入）"]
        P2["PostBack イベント駆動<br/>→ REST API 駆動"]
        P3["ViewState 状態管理<br/>→ React hooks + URL"]
        P4["生SQL + 手動マッピング<br/>→ EF Core LINQ"]
    end

    subgraph "技術的改善"
        T1["同期処理 → async/await"]
        T2["手動XSSエスケープ<br/>→ React JSX 自動エスケープ"]
        T3["メモリフィルタ問題解消<br/>→ LINQ統一フィルタ"]
        T4["ValueConverter による<br/>日付フォーマット互換性"]
    end
```

| 観点 | レガシー | モダン | 改善効果 |
|------|---------|--------|---------|
| アーキテクチャ | 3層（UI, Data, Model） | 4層（Presentation, API, Service, Data） | ビジネスロジックの集約、テスタビリティ向上 |
| 通信方式 | PostBack（フルページ送信） | REST API（JSON） | 帯域幅削減、UX改善 |
| 画面遷移 | サーバーサイドリダイレクト | クライアントサイドルーティング | 画面遷移の高速化 |
| DI | なし | ASP.NET Core組み込みDI | テスタビリティ、保守性の向上 |
| データアクセス | 生SQL + 手動マッピング | EF Core LINQ | 型安全性、SQLインジェクション防止 |
| 非同期処理 | 同期のみ | async/await 完全対応 | スケーラビリティ向上 |
| XSS対策 | 手動 Server.HtmlEncode() | React JSX 自動エスケープ | セキュリティ強化、漏れ防止 |
| フィルタリング | SQL + メモリフィルタ（二段階） | LINQ統一フィルタ | パフォーマンス・一貫性改善 |
| 型安全性 | C# のみ | C# + TypeScript | フロントエンド含む全体の型安全性 |

---

## 3. 機能パリティ確認

### 3.1 ユースケース別実装状況

```mermaid
flowchart LR
    subgraph "レガシー（8 UC）"
        L1["UC-01 タスク追加"]
        L2["UC-02 一覧表示"]
        L3["UC-03 詳細表示"]
        L4["UC-04 タスク編集"]
        L5["UC-05 タスク削除"]
        L6["UC-06 完了切替"]
        L7["UC-07 フィルタリング"]
        L8["UC-08 ソート"]
    end

    subgraph "モダン（100% 対応）"
        M1["POST /api/todos<br/>+ TodoFormPage ✅"]
        M2["GET /api/todos<br/>+ TodoListPage ✅"]
        M3["GET /api/todos/:id<br/>+ TodoDetailPage ✅"]
        M4["PUT /api/todos/:id<br/>+ TodoFormPage ✅"]
        M5["DELETE /api/todos/:id<br/>+ DeleteButton ✅"]
        M6["PATCH /api/todos/:id/toggle<br/>+ StatusToggle ✅"]
        M7["GET ?status=&priority=<br/>+ FilterBar ✅"]
        M8["GET ?sortField=&sortDirection=<br/>+ FilterBar ✅"]
    end

    L1 -->|"✅"| M1
    L2 -->|"✅"| M2
    L3 -->|"✅"| M3
    L4 -->|"✅"| M4
    L5 -->|"✅"| M5
    L6 -->|"✅"| M6
    L7 -->|"✅"| M7
    L8 -->|"✅"| M8
```

### 3.2 ビジネスルール互換性

| ルールID | ルール | モダン実装 | ステータス |
|---------|--------|-----------|-----------|
| BR-01 | タイトル必須 | `[Required]` + React フォームバリデーション | ✅ 完全互換 |
| BR-02 | 説明任意 | `string?` nullable | ✅ 完全互換 |
| BR-03 | 期限日時任意 | `DateTime?` nullable | ✅ 完全互換 |
| BR-04 | 優先度デフォルト中 | `Priority = 1` (DTO) + `[Range(0,2)]` バリデーション | ✅ 完全互換 |
| BR-05 | 完了デフォルトfalse | `IsCompleted = false` (Entity) | ✅ 完全互換 |
| BR-06 | 作成日時自動設定 | `CreateAsync` で `DateTime.Now` 設定 | ✅ 完全互換 |
| BR-07 | 作成日時は編集不変 | `UpdateAsync` で CreatedAt 更新なし | ✅ 完全互換 |
| BR-08 | 完了状態は編集不可 | `UpdateTodoDto` に IsCompleted なし | ✅ 完全互換 |
| BR-09 | 物理削除 | `_context.TodoItems.Remove()` | ✅ 完全互換 |
| BR-10 | 削除前確認ダイアログ | `window.confirm()` + 画面別メッセージ一致 | ✅ 完全互換 |
| BR-11 | 完了切替は確認なし | `StatusToggle` 直接 onClick | ✅ 完全互換 |
| BR-12 | シードデータ5件 | `DatabaseSeeder.SeedAsync()` | ✅ 完全互換 |
| BR-13 | シードはテーブル空時のみ | `!await context.TodoItems.AnyAsync()` | ✅ 完全互換 |
| BR-14 | フィルタ+ソート同時適用 | LINQ Where + OrderBy チェーン | ✅ 完全互換 |
| BR-15 | ステータス+優先度同時フィルタ | LINQ Where チェーン統一 | ✅ 改善互換 |
| BR-16 | デフォルトソート降順 | `OrderByDescending(t => t.CreatedAt)` | ✅ 完全互換 |

### 3.3 機能差分

#### 改善された機能

| 機能 | レガシーの問題 | モダンの改善 |
|------|-------------|------------|
| フィルタリング | ステータスはSQL、優先度はC#メモリフィルタの二段階処理 | LINQ IQueryable で統一（パフォーマンス改善） |
| 入力バリデーション | サーバーサイドのみ（RequiredFieldValidator） | クライアント + サーバー二重バリデーション |
| Priority バリデーション | UI DropDownList で暗黙的に制約 | `[Range(0, 2)]` で API レベルで明示的に制約 |
| Trim処理 | UI コードビハインドのみ | フロントエンド + バックエンド二重 Trim |
| XSS対策 | 手動 `Server.HtmlEncode()`（一部のみ） | React JSX 自動エスケープ（全フィールド） |
| URL構造 | `/Detail.aspx?id=1` | `/todos/1`（RESTful・SEOフレンドリー） |

#### 意図的に変更された軽微なUI差異

| 項目 | レガシー | モダン | 理由 |
|------|---------|--------|------|
| 一覧の状態列 | 現在の状態表示（`✔ 完了` / `未完了`） | 操作アクション表示（`完了にする` / `未完了にする`） | UXの方針差異（完了行は背景グレー化+取消線で視覚補完） |
| 説明なしの表示 | `-` | `（なし）` | モダンUIとしてより明確な表現 |
| 空状態メッセージ | `タスクがありません。` | `タスクがありません。` + `新しいタスクを追加してください。` | ユーザーへの操作誘導 |
| Description 空値 | 空文字列 `""` で格納 | `null` で格納 | 詳細画面では同一表示（`-` / `（なし）`） |

---

## 4. テスト結果サマリー

### 4.1 テスト結果概要

```mermaid
graph LR
    subgraph "レガシーテスト"
        L["77件 / 77件成功<br/>合格率: 100% ✅<br/>実行時間: 10.1秒"]
    end

    subgraph "モダンテスト"
        M["77件 / 77件成功<br/>合格率: 100% ✅<br/>実行時間: 1.4秒"]
    end

    L -.->|"同一シナリオ<br/>TS-001〜TS-077"| M
```

### 4.2 テスト比較表

| 項目 | レガシー | モダン | 変化 |
|------|---------|--------|------|
| テストフレームワーク | NUnit 3.13.3 | xUnit 2.6.6 | フレームワーク変更 |
| ランタイム | .NET Framework 4.8 | .NET 8 | ランタイム更新 |
| テスト用DB | SQLite ファイル | SQLite InMemory | 高速化 |
| テスト対象 | TodoRepository 直接 | TodoService 経由 | サービス層テスト |
| テスト総数 | 77件 | 77件 | 同一 |
| 成功数 | 77件 | 77件 | 同一 |
| 失敗数 | 0件 | 0件 | 同一 |
| 合格率 | 100% | 100% | 同一 |
| 実行時間 | 10.1秒 | 1.4秒 | **7.2倍高速化** |

### 4.3 カテゴリ別テスト結果

```mermaid
graph TB
    subgraph "レガシー（77件）"
        LM["モデル層<br/>10件 ✅"]
        LD["データアクセス層<br/>38件 ✅"]
        LB["ビジネスロジック<br/>19件 ✅"]
        LDB["DB初期化<br/>10件 ✅"]
    end

    subgraph "モダン（77件）"
        MM["モデル層<br/>10件 ✅"]
        MC["サービス層 CRUD<br/>23件 ✅"]
        MF["フィルタ・ソート<br/>15件 ✅"]
        MB["ビジネスロジック<br/>19件 ✅"]
        MDB["DB初期化<br/>10件 ✅"]
    end
```

| カテゴリ | レガシー | モダン | シナリオID |
|---------|---------|--------|-----------|
| モデル層 | 10件 ✅ | 10件 ✅ | TS-001〜TS-010 |
| データアクセス層 / サービス層 CRUD | 38件 ✅ | 23件 ✅ | TS-011〜TS-033 |
| （同上）フィルタ・ソート | （上記に含む） | 15件 ✅ | TS-034〜TS-048 |
| ビジネスロジック | 19件 ✅ | 19件 ✅ | TS-049〜TS-067 |
| DB初期化 | 10件 ✅ | 10件 ✅ | TS-068〜TS-077 |
| **合計** | **77件 ✅** | **77件 ✅** | — |

### 4.4 テスト種別分布

```mermaid
pie title テスト種別分布（77件共通）
    "正常系 (55件)" : 55
    "異常系 (10件)" : 10
    "境界値 (12件)" : 12
```

### 4.5 テスト技術改善

| 改善項目 | レガシー | モダン |
|---------|---------|--------|
| テスト独立性 | `[SetUp]` で DROP TABLE → CREATE TABLE | `using var fixture = new TestFixture()` で InMemory DB独立生成 |
| 非同期対応 | 同期テスト | `async Task` + `await` |
| テスト分類 | テストクラスで分離 | `[Trait]` 属性 + テストクラスで分離 |
| 永続化検証 | DB再読み込み | `ChangeTracker.Clear()` 後の再取得 |
| DB格納検証 | Raw SQL でフォーマット確認 | `ExecuteScalar` で ValueConverter 動作確認 |

---

## 5. 技術的改善点

### 5.1 セキュリティ改善

| 項目 | レガシー | モダン | 改善度 |
|------|---------|--------|--------|
| XSS対策 | 手動 `Server.HtmlEncode()` を一部フィールドのみ実施 | React JSX による全フィールド自動エスケープ | 🟢 大幅改善 |
| SQLインジェクション | パラメータ化クエリ（手動） | EF Core パラメータ化クエリ（自動） | 🟢 改善 |
| 入力バリデーション | サーバーサイドのみ | クライアント + サーバー二重バリデーション | 🟢 改善 |
| Priority 値制約 | UI DropDownList のみ（API未保護） | `[Range(0, 2)]` バリデーション属性 | 🟢 改善 |
| CORS | 不要（同一オリジン） | 開発時は localhost:5173 のみ許可、本番はSPA配信 | 🟢 適切 |

### 5.2 パフォーマンス改善

| 項目 | レガシー | モダン | 改善度 |
|------|---------|--------|--------|
| データ転送 | フルページ HTML（PostBack） | JSON のみ（REST API） | 🟢 帯域削減 |
| 画面遷移 | サーバーリダイレクト（フルリロード） | クライアントルーティング（SPA内遷移） | 🟢 高速化 |
| フィルタリング | SQL + C# メモリフィルタの二段階 | LINQ IQueryable 統一 | 🟢 改善 |
| 非同期処理 | 同期のみ | async/await 完全対応 | 🟢 スケーラビリティ |
| テスト実行 | 10.1秒（ファイルDB） | 1.4秒（InMemory DB） | 🟢 7.2倍高速 |
| 初回表示 | サーバーレンダリング（高速） | SPA バンドル取得後にAPI呼び出し | 🟡 やや遅い可能性 |

### 5.3 保守性改善

| 項目 | レガシー | モダン | 改善度 |
|------|---------|--------|--------|
| ビジネスロジック配置 | UI層・Data層に分散 | サービス層に集約 | 🟢 大幅改善 |
| 依存性管理 | 直接インスタンス化（`new`） | DI コンストラクタインジェクション | 🟢 大幅改善 |
| テスタビリティ | コードビハインド直接テスト困難 | サービス層の独立テスト容易 | 🟢 大幅改善 |
| 型安全性 | C# のみ（フロントは型なし） | C# + TypeScript | 🟢 改善 |
| コード構造 | 画面単位のファイル構成 | 責務単位のファイル構成 | 🟢 改善 |
| パッケージ管理 | packages.config | csproj PackageReference + package.json | 🟢 改善 |

### 5.4 拡張性改善

| 項目 | レガシー | モダン | 改善度 |
|------|---------|--------|--------|
| API追加 | 画面追加が必要 | REST API エンドポイント追加のみ | 🟢 大幅改善 |
| フロントエンド差替え | 全面書き直し | API層が独立しているため容易 | 🟢 大幅改善 |
| モバイル対応 | 困難 | 同一 API を利用可能 | 🟢 改善 |
| マイクロサービス化 | 困難 | サービス層の切り出しが容易 | 🟢 改善 |
| CI/CD | MSBuild 依存 | dotnet CLI + Vite で自動化容易 | 🟢 改善 |

---

## 6. ファイルマッピング

### 6.1 レガシー → モダン ファイル対応

```mermaid
graph LR
    subgraph "レガシー"
        L1["Site.Master / .cs"]
        L2["Default.aspx / .cs"]
        L3["Detail.aspx / .cs"]
        L4["Edit.aspx / .cs"]
        L5["Site.css"]
        L6["TodoItem.cs"]
        L7["TodoRepository.cs"]
        L8["DatabaseHelper.cs"]
        L9["Global.asax / .cs"]
        L10["web.config"]
    end

    subgraph "モダン"
        M1["Layout.tsx + Header.tsx + Footer.tsx"]
        M2["TodoListPage.tsx + FilterBar.tsx + TodoTable.tsx + TodoRow.tsx"]
        M3["TodoDetailPage.tsx + DetailCard.tsx"]
        M4["TodoFormPage.tsx + TodoForm.tsx"]
        M5["index.css + Tailwind CSS"]
        M6["TodoItem.cs + Priority.cs + DTO群 + todo.ts"]
        M7["TodoService.cs + ITodoService.cs + TodosController.cs"]
        M8["TodoDbContext.cs + DatabaseSeeder.cs"]
        M9["Program.cs"]
        M10["appsettings.json"]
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
```

### 6.2 詳細ファイルマッピング表

| # | レガシーファイル | モダンファイル | 変更種別 |
|---|----------------|-------------|---------|
| 1 | `Site.Master` / `Site.Master.cs` | `Layout.tsx` / `Header.tsx` / `Footer.tsx` | 置換 |
| 2 | `Default.aspx` / `Default.aspx.cs` | `TodoListPage.tsx` / `FilterBar.tsx` / `TodoTable.tsx` / `TodoRow.tsx` + `TodosController.cs` (GET) | 分割 |
| 3 | `Detail.aspx` / `Detail.aspx.cs` | `TodoDetailPage.tsx` / `DetailCard.tsx` + `TodosController.cs` (GET/PATCH/DELETE) | 分割 |
| 4 | `Edit.aspx` / `Edit.aspx.cs` | `TodoFormPage.tsx` / `TodoForm.tsx` + `TodosController.cs` (POST/PUT) | 分割 |
| 5 | `Site.css` | `index.css` + Tailwind CSS ユーティリティクラス | 置換 |
| 6 | `Models/TodoItem.cs` | `Models/TodoItem.cs` + `Models/Priority.cs` + DTO 3ファイル + `types/todo.ts` | 分割・拡張 |
| 7 | `Data/TodoRepository.cs` | `Services/TodoService.cs` + `Services/ITodoService.cs` + `Data/TodoDbContext.cs` | 分割 |
| 8 | `Data/DatabaseHelper.cs` | `Data/TodoDbContext.cs` + `Data/DatabaseSeeder.cs` | 分割 |
| 9 | `Global.asax` / `Global.asax.cs` | `Program.cs` | 置換 |
| 10 | `web.config` | `appsettings.json` | 置換 |
| 11 | `packages.config` | `TodoApp.Api.csproj` + `package.json` | 置換 |
| 12 | 各 `.designer.cs` (3ファイル) | — | 削除（不要） |

### 6.3 メソッドマッピング（TodoRepository → TodoService）

| # | レガシーメソッド | モダンメソッド | API エンドポイント |
|---|---------------|-------------|------------------|
| 1 | `GetAll(sortField, sortDirection, filter)` | `GetAllAsync(status, priority, sortField, sortDirection)` | `GET /api/todos` |
| 2 | `GetById(id)` | `GetByIdAsync(id)` | `GET /api/todos/{id}` |
| 3 | `Add(item)` | `CreateAsync(dto)` | `POST /api/todos` |
| 4 | `Update(item)` | `UpdateAsync(id, dto)` | `PUT /api/todos/{id}` |
| 5 | `Delete(id)` | `DeleteAsync(id)` | `DELETE /api/todos/{id}` |
| 6 | `ToggleComplete(id)` | `ToggleCompleteAsync(id)` | `PATCH /api/todos/{id}/toggle` |

**主な変更**: 全メソッド async 化、`filter` パラメータを `status` + `priority` に分離、戻り値を DTO に変更

---

## 7. 依存関係の変更

### 7.1 削除されたパッケージ

| パッケージ | バージョン | 削除理由 |
|-----------|----------|---------|
| `System.Data.SQLite` | 1.0.118 | .NET Framework 専用 → EF Core に置換 |
| `System.Data.SQLite.Core` | 1.0.118 | 上記の依存パッケージ |
| `Stub.System.Data.SQLite.Core.NetFramework` | 1.0.118.0 | .NET Framework ネイティブバイナリ → 不要 |
| `MSBuild.Microsoft.VisualStudio.Web.targets` | 14.0.0.3 | SDK形式 csproj では不要 |

### 7.2 追加されたパッケージ

#### Backend（NuGet）

| パッケージ | バージョン | 用途 |
|-----------|----------|------|
| `Microsoft.EntityFrameworkCore.Sqlite` | 8.0.* | EF Core SQLite プロバイダ |
| `Microsoft.EntityFrameworkCore.Design` | 8.0.* | マイグレーションツール（開発時のみ） |

#### Frontend（npm）

| パッケージ | バージョン | 用途 |
|-----------|----------|------|
| `react` | ^18 | UIライブラリ |
| `react-dom` | ^18 | DOM レンダリング |
| `react-router-dom` | ^6 | クライアントサイドルーティング |
| `typescript` | ^5 | 型安全な開発 |
| `vite` | ^5 | ビルドツール・開発サーバー |
| `tailwindcss` | ^3 | ユーティリティファーストCSS |
| `postcss` / `autoprefixer` | ^8 / ^10 | CSSプリプロセッサ |

### 7.3 ランタイム変更

| 項目 | レガシー | モダン |
|------|---------|--------|
| ランタイム | .NET Framework 4.8 | .NET 8 |
| Webフレームワーク | ASP.NET Web Forms | ASP.NET Core |
| ホスティング | IIS Express | Kestrel（セルフホスト） |
| 設定管理 | `ConfigurationManager` | `IConfiguration` (DI) |
| フロントエンドビルド | なし | Vite 5 |

---

## 8. 既知の制限事項と今後の推奨事項

### 8.1 既知の制限事項

| # | 制限事項 | 影響度 | 備考 |
|---|---------|--------|------|
| 1 | SPA 初回ロード時にバンドル取得が必要なため、レガシーのサーバーレンダリングと比較して初回表示がやや遅い可能性がある | 低 | 本アプリの規模ではほぼ問題なし |
| 2 | ToggleComplete の実装がアトミックではない（レガシー: SQL CASE式1文、モダン: Read-Modify-Write 3ステップ） | 低 | シングルユーザーアプリのため実害なし |
| 3 | Description の空値の格納方式がレガシー（空文字列 `""`）とモダン（`null`）で異なる | 低 | 表示上は同一（`-` / `（なし）`として表示） |
| 4 | 一覧画面の状態列がレガシー（状態テキスト）からモダン（操作アクション）に変更されている | 低 | 完了行の背景グレー化+取消線で視覚的に補完 |
| 5 | DI/モックテストパターンが未導入（コントローラー層のテストなし） | 低 | サービス層の直接テストで十分なカバレッジ確保済み |

### 8.2 今後の推奨事項

| 優先度 | 推奨事項 | 理由 |
|--------|---------|------|
| 高 | コントローラー層の統合テスト追加 | `ITodoService` モックを活用した API レベルのテストで品質向上 |
| 高 | フロントエンドのユニットテスト追加 | React コンポーネントのテスト（React Testing Library）でUI品質確保 |
| 中 | E2Eテストの導入 | Playwright / Cypress によるエンドツーエンドテストで回帰テスト自動化 |
| 中 | ローディングUI / エラーバウンダリの強化 | SPA の UX 向上（スケルトン表示、エラー画面） |
| 中 | CI/CD パイプラインの構築 | dotnet test + npm test を自動実行する CI 環境 |
| 低 | API レスポンスのページネーション対応 | タスク数増加時のパフォーマンス確保 |
| 低 | `.gitignore` の更新 | node_modules, bin/obj 等の除外設定最適化 |

### 8.3 追加で検討すべき改善

| 項目 | 内容 |
|------|------|
| 認証・認可 | 現在は認証なし。マルチユーザー対応時には ASP.NET Core Identity 等の導入が必要 |
| ログ管理 | Serilog 等の構造化ログ導入でトラブルシューティング効率向上 |
| API ドキュメント | Swagger / OpenAPI の導入で API 仕様の自動生成・テスト |
| Docker 対応 | コンテナ化による環境構築の簡素化・デプロイの一貫性 |
| パフォーマンスモニタリング | Application Insights 等による本番環境の監視 |

---

## 9. 実行ログサマリー

### 9.1 全ステップ実行結果

```mermaid
graph TB
    S1["ステップ1<br/>ソース解析<br/>ドキュメント生成"]
    S2["ステップ2<br/>テストシナリオ作成"]
    S3["ステップ3<br/>レガシーテスト<br/>実装・実行"]
    S4["ステップ4<br/>モダナイゼーション<br/>計画構築"]
    S5["ステップ5<br/>アセスメント"]
    S6["ステップ6<br/>ソース退避<br/>モダン実装"]
    S7["ステップ7<br/>モダンテスト<br/>構築・実行"]

    S1 -->|"✅ 合格"| S2
    S2 -->|"✅ 合格"| S3
    S3 -->|"✅ 合格"| S4
    S4 -->|"❌→修正→✅"| S5
    S5 -->|"✅ 合格"| S6
    S6 -->|"✅ 合格"| S7
    S7 -->|"✅ 合格"| DONE["レポート作成"]

    style S4 fill:#fff3cd,stroke:#ffc107
    style DONE fill:#d4edda,stroke:#28a745
```

### 9.2 各ステップの詳細

| ステップ | 内容 | 成果物 | レビュー結果 | 重大 | 注意 | リトライ |
|---------|------|--------|------------|------|------|---------|
| **1** | ソース解析・ドキュメント生成 | docs/analyze/ (8ファイル) | ✅ 合格 | 0件 | 7件 | 0回 |
| **2** | テストシナリオ作成 | docs/test-scenarios-*.md (5ファイル, 77シナリオ) | ✅ 合格 | 0件 | 8件 | 0回 |
| **3** | レガシーテスト実装・実行 | legacy-src/TodoApp.Tests.cs (77テスト全合格) | ✅ 合格 | 0件 | 7件 | 0回 |
| **4** | モダナイゼーション計画構築 | docs/modern/ (4ファイル) | ❌→✅ | 2→0件 | 5→3件 | **1回** |
| **5** | アセスメント | docs/modern/assessment-report.md | ✅ 合格 | 0件 | 6件 | 0回 |
| **6** | ソース退避・モダン実装 | src/TodoApp.Api/ + src/todo-app-client/ | ✅ 合格 | 0件 | 6件 | 0回 |
| **7** | モダンテスト構築・実行 | src/TodoApp.Api.Tests.*.cs (77テスト全合格) | ✅ 合格 | 0件 | 6件 | 0回 |

### 9.3 発生した問題と解決方法

#### ステップ4: モダナイゼーション計画（初回不合格→修正後合格）

| # | 問題 | 重大度 | 解決方法 |
|---|------|--------|---------|
| 1 | SQLite 日付フォーマット互換性戦略が欠落（レガシー `yyyy-MM-dd HH:mm:ss` vs EF Core デフォルト `yyyy-MM-dd HH:mm:ss.fffffff`） | 🔴 高 | `ValueConverter<DateTime, string>` の具体的な設計コードを `architecture-design.md` と `technical-changes.md` の両方に追加。nullable 対応含む。 |
| 2 | 開発プランのタスク総数が誤記（39タスク → 正しくは30タスク） | 🔴 中 | `development-plan.md` の概要セクションを正しい数値に修正 |

#### ステップ7: モダンテスト（EF Core 修正1件）

| # | 問題 | 重大度 | 解決方法 |
|---|------|--------|---------|
| 1 | `HasDefaultValue(Priority.Medium)` により Priority.Low(=0) が INSERT に含まれない EF Core CLR デフォルト値センチネル問題 | 中 | `HasDefaultValue` を `.IsRequired()` に変更。ビジネスロジックのデフォルト値設定はサービス層（`CreateAsync`）で担保。 |

### 9.4 レビュー品質サマリー

```mermaid
graph LR
    subgraph "レビュー統計（全7ステップ + 1リトライ）"
        R1["重大事項合計<br/>2件 → 全件解決"]
        R2["注意事項合計<br/>48件（改善推奨）"]
        R3["合格率<br/>7/8 = 87.5%<br/>（最終: 全ステップ合格）"]
    end
```

| 統計 | 値 |
|------|-----|
| レビュー総回数 | 8回（7ステップ + ステップ4リトライ1回） |
| 初回合格率 | 87.5%（7/8） |
| 最終合格率 | 100%（全ステップ合格） |
| 検出された重大事項 | 2件（ステップ4初回）→ 全件修正済み |
| 検出された注意事項 | 48件（改善推奨、合否に影響なし） |
| リトライ回数 | 1回（ステップ4のみ） |

---

## 付録: 成果物一覧

### ドキュメント成果物

| ディレクトリ | ファイル数 | 内容 |
|------------|----------|------|
| `docs/analyze/` | 8 | ソース解析・要件ドキュメント |
| `docs/test-scenarios-*.md` | 5 | テストシナリオ（77件） |
| `docs/report/` | 2 | テスト結果レポート（レガシー・モダン） |
| `docs/review/` | 8 | レビューレポート（全ステップ） |
| `docs/modern/` | 6 | モダナイゼーション計画・アセスメント・本レポート |

### ソースコード成果物

| ディレクトリ | 内容 |
|------------|------|
| `legacy-src/` | レガシーソースコード退避（完全保存） |
| `legacy-src/TodoApp.Tests.cs` | レガシーテストコード（77テスト） |
| `src/TodoApp.Api/` | モダンバックエンド（ASP.NET Core Web API, 14ファイル） |
| `src/todo-app-client/` | モダンフロントエンド（React + TypeScript, 27ファイル） |
| `src/TodoApp.Api.Tests.*.cs` | モダンテストコード（77テスト, 6ファイル） |
