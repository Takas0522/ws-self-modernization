# TodoApp モダン版

レガシー ASP.NET Web Forms アプリケーションを **React + Tailwind CSS（フロントエンド）** と **ASP.NET Core Web API（バックエンド）** にモダナイズしたプロジェクトです。

## 技術スタック

| カテゴリ | 技術 |
|---------|------|
| Backend | ASP.NET Core Web API (.NET 8) |
| Frontend | React 18 + TypeScript + Vite |
| スタイリング | Tailwind CSS 3 |
| データベース | SQLite (EF Core) |
| ルーティング | React Router v6 |

## プロジェクト構造

```
src/
├── TodoApp.Api/                # ASP.NET Core Web API
│   ├── Controllers/            # REST API コントローラー
│   ├── Services/               # ビジネスロジック層
│   ├── Data/                   # DbContext + シーダー
│   ├── Models/                 # エンティティ + DTO
│   └── wwwroot/                # フロントエンドビルド出力先
└── todo-app-client/            # React SPA
    └── src/
        ├── api/                # API通信モジュール
        ├── types/              # TypeScript型定義
        ├── components/         # UIコンポーネント
        └── pages/              # ページコンポーネント
```

## セットアップ

### 1. プロジェクト初期化

```powershell
cd C:\source\ws-demo-legacy
.\init-modern-project.ps1
```

### 2. バックエンドビルド

```bash
cd src/TodoApp.Api
dotnet restore
dotnet build
```

### 3. フロントエンドビルド

```bash
cd src/todo-app-client
npm install
npm run build
```

### 4. アプリケーション起動

```bash
cd src/TodoApp.Api
dotnet run
```

ブラウザで http://localhost:5000 にアクセスしてください。

### 開発モード（フロントエンド）

```bash
# ターミナル1: バックエンド
cd src/TodoApp.Api
dotnet run

# ターミナル2: フロントエンド（HMR付き）
cd src/todo-app-client
npm run dev
```

フロントエンドの開発サーバーは http://localhost:5173 で起動し、API呼び出しは http://localhost:5000 にプロキシされます。

## API エンドポイント

| メソッド | パス | 説明 |
|---------|------|------|
| GET | `/api/todos` | タスク一覧取得（フィルタ・ソート対応） |
| GET | `/api/todos/{id}` | タスク詳細取得 |
| POST | `/api/todos` | タスク新規作成 |
| PUT | `/api/todos/{id}` | タスク更新 |
| DELETE | `/api/todos/{id}` | タスク削除 |
| PATCH | `/api/todos/{id}/toggle` | 完了状態切替 |

### クエリパラメータ（GET /api/todos）

| パラメータ | 値 | デフォルト |
|-----------|-----|----------|
| `status` | `completed`, `incomplete` | なし（全件） |
| `priority` | `low`, `medium`, `high` | なし（全件） |
| `sortField` | `createdAt`, `priority`, `duedate` | `createdAt` |
| `sortDirection` | `ASC`, `DESC` | `DESC` |

## 実装済み機能

- [x] UC-01: タスク追加（タイトル必須バリデーション付き）
- [x] UC-02: タスク一覧表示（空テーブル時メッセージ対応）
- [x] UC-03: タスク詳細表示
- [x] UC-04: タスク編集（CreatedAt/IsCompleted保持）
- [x] UC-05: タスク削除（確認ダイアログ付き）
- [x] UC-06: 完了状態切替（確認なしで即時実行）
- [x] UC-07: フィルタリング（ステータス+優先度同時対応）
- [x] UC-08: ソート（作成日時/優先度/期限日時）

## ビジネスルール互換性

全16件のビジネスルール（BR-01〜BR-16）をモダンアーキテクチャで完全に実現しています。
特にBR-15（ステータス+優先度の同時フィルタ）は、レガシーのメモリフィルタ方式からLINQ統一方式に改善されています。
