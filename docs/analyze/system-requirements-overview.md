# システム要件 - 概要

## 1. システム概要

本システムは **ToDoアプリケーション** であり、ユーザーがタスクの作成・閲覧・編集・削除・完了管理を行うためのWebアプリケーションである。ASP.NET Web Forms を基盤として構築されたレガシーアプリケーションであり、サーバーサイドレンダリングによる画面遷移型のアーキテクチャを採用している。

### アプリケーション名
- **ToDoアプリ**（画面タイトル・ヘッダーに表示）

### 名前空間
- `TodoApp`（ルート名前空間）

---

## 2. アーキテクチャ概要

### 全体構成図

```mermaid
graph TB
    subgraph "クライアント（ブラウザ）"
        Browser[Webブラウザ]
    end

    subgraph "ASP.NET Web Forms アプリケーション"
        subgraph "UI層（プレゼンテーション）"
            Master["Site.Master<br/>マスターページ"]
            Default["Default.aspx<br/>一覧ページ"]
            Detail["Detail.aspx<br/>詳細ページ"]
            Edit["Edit.aspx<br/>編集/新規ページ"]
            CSS["Site.css<br/>スタイルシート"]
        end

        subgraph "データアクセス層"
            Repo["TodoRepository<br/>データ操作"]
            DbHelper["DatabaseHelper<br/>DB初期化"]
        end

        subgraph "モデル層"
            Model["TodoItem<br/>エンティティ"]
            Enum["Priority<br/>列挙型"]
        end

        subgraph "アプリケーション基盤"
            Global["Global.asax<br/>アプリケーション起動"]
            WebConfig["web.config<br/>設定"]
        end
    end

    subgraph "データストア"
        SQLite["SQLite<br/>TodoApp.db"]
    end

    Browser --> Master
    Master --> Default
    Master --> Detail
    Master --> Edit
    Default --> Repo
    Detail --> Repo
    Edit --> Repo
    Repo --> Model
    Repo --> SQLite
    DbHelper --> SQLite
    Global --> DbHelper
    WebConfig --> Repo
    WebConfig --> DbHelper
```

### レイヤー構成

```mermaid
graph LR
    subgraph "3層アーキテクチャ"
        direction TB
        A["UI層<br/>.aspx / .aspx.cs / .Master"]
        B["データアクセス層<br/>TodoRepository / DatabaseHelper"]
        C["モデル層<br/>TodoItem / Priority"]
    end
    A --> B --> C
```

| レイヤー | 担当 | 主要クラス/ファイル |
|---------|------|-------------------|
| UI層（プレゼンテーション） | 画面表示・ユーザー操作の処理 | `Site.Master`, `Default.aspx`, `Detail.aspx`, `Edit.aspx` |
| データアクセス層 | データベースとのCRUD操作 | `TodoRepository`, `DatabaseHelper` |
| モデル層 | データ構造の定義 | `TodoItem`, `Priority` |

> **注記**: ビジネスロジック層は独立しておらず、UI層のコードビハインドとデータアクセス層に分散している。

---

## 3. 技術スタック一覧

| カテゴリ | 技術 | バージョン | 備考 |
|---------|------|-----------|------|
| フレームワーク | .NET Framework | 4.8 | `TargetFrameworkVersion` |
| Webフレームワーク | ASP.NET Web Forms | 4.8 | `httpRuntime targetFramework` |
| プログラミング言語 | C# | - | コードビハインドモデル |
| データベース | SQLite | - | ファイルベースDB |
| DB接続ライブラリ | System.Data.SQLite | 1.0.118.0 | NuGetパッケージ |
| ビルドツール | MSBuild | 15.0 | `ToolsVersion` |
| Webサーバー | IIS Express | - | 開発用（ポート60772） |
| スタイルシート | プレーンCSS | - | CSSフレームワーク不使用 |
| 文字エンコーディング | UTF-8 | - | `globalization` 設定 |

---

## 4. 依存関係一覧

### NuGet パッケージ

| パッケージID | バージョン | ターゲット | 用途 |
|-------------|-----------|-----------|------|
| `System.Data.SQLite` | 1.0.118 | net48 | SQLiteデータベースアクセス |
| `System.Data.SQLite.Core` | 1.0.118 | net48 | SQLiteコアライブラリ |
| `MSBuild.Microsoft.VisualStudio.Web.targets` | 14.0.0.3 | net48 | ビルド用（developmentDependency） |
| `Stub.System.Data.SQLite.Core.NetFramework` | 1.0.118.0 | - | SQLiteネイティブバイナリ |

### .NET Framework アセンブリ参照

| アセンブリ | 用途 |
|-----------|------|
| `System` | 基本型 |
| `System.Configuration` | 接続文字列の読み取り（`ConfigurationManager`） |
| `System.Core` | LINQ |
| `System.Data` | データアクセス基盤 |
| `System.Data.SQLite` | SQLite接続・操作 |
| `System.Drawing` | 描画 |
| `System.Web` | ASP.NET基盤 |
| `System.Web.ApplicationServices` | アプリケーションサービス |
| `System.Web.DynamicData` | 動的データ |
| `System.Web.Entity` | Entity関連 |
| `System.Web.Extensions` | ASP.NET AJAX拡張 |
| `System.Web.Services` | Webサービス |
| `System.Xml` | XML処理 |
| `System.Xml.Linq` | LINQ to XML |
| `Microsoft.CSharp` | C# ランタイムサポート |

### プロジェクト構成

| 設定項目 | 値 |
|---------|-----|
| プロジェクトGUID | `{A1B2C3D4-E5F6-7890-ABCD-EF1234567890}` |
| 出力タイプ | Library |
| ルート名前空間 | `TodoApp` |
| アセンブリ名 | `TodoApp` |
| プラットフォーム | AnyCPU |
| Debug定数 | `DEBUG;TRACE` |
| Release定数 | `TRACE` |

---

## 5. デプロイ・実行環境

| 項目 | 値 |
|------|-----|
| データベースファイルパス | `App_Data\TodoApp.db` |
| 接続文字列名 | `TodoDb` |
| 接続文字列 | `Data Source=\|DataDirectory\|\TodoApp.db;Version=3;` |
| プロバイダ名 | `System.Data.SQLite` |
| 開発用URL | `http://localhost:60772/` |
| IIS統合モード検証 | 無効（`validateIntegratedModeConfiguration="false"`） |
