# 要件ドキュメント インデックス

## 概要

本ドキュメント群は、レガシー ToDoアプリケーション（ASP.NET Web Forms / .NET Framework 4.8）のソースコードおよび既存仕様書（`docs/init.md`）を解析し、システム要件とビジネス要件を包括的に文書化したものである。

---

## ドキュメント一覧

### システム要件ドキュメント

| # | ファイル | タイトル | 概要 |
|---|---------|---------|------|
| 1 | [system-requirements-overview.md](./system-requirements-overview.md) | システム要件 - 概要 | システム全体の概要、アーキテクチャ構成図（Mermaid）、技術スタック一覧、NuGet/アセンブリ依存関係、デプロイ・実行環境 |
| 2 | [system-requirements-data.md](./system-requirements-data.md) | システム要件 - データ | データベーステーブル定義（DDL）、C#モデルクラス定義、Priority列挙型、リポジトリパターンのメソッド一覧、DB接続・初期化方式、シードデータ仕様、フィルタ/ソートのSQL構築ロジック |
| 3 | [system-requirements-ui.md](./system-requirements-ui.md) | システム要件 - UI | 画面一覧（4画面）、画面遷移図（Mermaid）、マスターページ構成、各画面のレイアウト構成図、UIコンポーネント一覧（全ASP.NETコントロール）、ルーティング/ナビゲーション構造、クエリ文字列パラメータ |
| 4 | [system-requirements-api.md](./system-requirements-api.md) | システム要件 - API / メソッド | TodoRepositoryの全メソッド詳細（引数・戻り値・SQL）、UI層イベントハンドラ一覧、BindDataフローチャート、バリデーションルール、エラーハンドリング仕様、XSSサニタイズ実装状況、確認ダイアログ仕様 |

### ビジネス要件ドキュメント

| # | ファイル | タイトル | 概要 |
|---|---------|---------|------|
| 5 | [business-requirements-features.md](./business-requirements-features.md) | ビジネス要件 - 機能要件 | ユースケース図（Mermaid）、8つのユースケース詳細（入力/出力/処理/代替フロー）、ビジネスルール一覧（16項目） |
| 6 | [business-requirements-ui-ux.md](./business-requirements-ui-ux.md) | ビジネス要件 - UI/UX | レスポンシブ対応仕様、フォント/配色設定、日付・優先度・完了状態の表示フォーマット、フィルタリング仕様（組み合わせ動作含む）、ソート仕様、ユーザーインタラクションフロー（シーケンス図4本）、ボタンスタイル仕様 |
| 7 | [business-requirements-data-lifecycle.md](./business-requirements-data-lifecycle.md) | ビジネス要件 - データライフサイクル | CRUD操作の詳細（各操作の対象フィールド・SQL・遷移先）、完了/未完了の状態遷移図、トグル操作の画面別動作、デフォルト値一覧（モデル/DB/UI各層）、バリデーション一覧、入力制約 |

---

## ドキュメント生成情報

| 項目 | 内容 |
|------|------|
| 解析対象プロジェクト | `src/TodoApp/` |
| 参照した仕様書 | `docs/init.md` |
| 解析対象ファイル数 | 18ファイル（.cs, .aspx, .Master, .css, .config, .csproj） |
| 生成ドキュメント数 | 8ファイル（本インデックスを含む） |

### 解析対象ファイル一覧

| カテゴリ | ファイル |
|---------|---------|
| プロジェクト設定 | `TodoApp.csproj`, `web.config`, `packages.config` |
| モデル層 | `Models/TodoItem.cs` |
| データアクセス層 | `Data/DatabaseHelper.cs`, `Data/TodoRepository.cs` |
| UI層 - マスターページ | `Site.Master`, `Site.Master.cs`, `Site.Master.designer.cs` |
| UI層 - 一覧画面 | `Default.aspx`, `Default.aspx.cs`, `Default.aspx.designer.cs` |
| UI層 - 詳細画面 | `Detail.aspx`, `Detail.aspx.cs`, `Detail.aspx.designer.cs` |
| UI層 - 編集画面 | `Edit.aspx`, `Edit.aspx.cs`, `Edit.aspx.designer.cs` |
| スタイル | `Site.css` |
| アプリケーション基盤 | `Global.asax`, `Global.asax.cs` |
| 仕様書 | `docs/init.md` |
