# モダナイゼーション アセスメントレポート

## 総合評価

| 項目 | 評価 |
|------|------|
| **リスクレベル** | 🟢 **低** |
| **実行可否判定** | ✅ **実行可** |
| **概要サマリー** | 開発プランは6フェーズ・30タスクで適切に構成されており、全8ユースケース・16ビジネスルールの機能パリティが確保されている。日付フォーマット互換性（ValueConverter）やフィルタリング改善（LINQ統一）など、技術的課題への対策が事前に設計されており、重大・高リスクは検出されなかった。 |

```mermaid
quadrantChart
    title リスクマトリクス（影響度 × 発生確率）
    x-axis "発生確率 低" --> "発生確率 高"
    y-axis "影響度 低" --> "影響度 高"
    quadrant-1 "高リスク（該当なし）"
    quadrant-2 "重大リスク（該当なし）"
    quadrant-3 "低リスク"
    quadrant-4 "中リスク"
    "R-01 ToggleComplete競合": [0.15, 0.45]
    "R-02 DueDate NULLソート": [0.25, 0.35]
    "R-03 削除確認メッセージ差異": [0.60, 0.10]
    "R-04 Description空文字/null": [0.30, 0.20]
    "R-05 Gantt図タスク不一致": [0.70, 0.05]
    "R-06 エラーハンドリング未明示": [0.35, 0.30]
    "R-07 日付フォーマット(対策済)": [0.10, 0.70]
    "R-08 createdAtソート方向": [0.15, 0.50]
</quadrantChart>
```

### 評価サマリー

```mermaid
pie title 検出リスクの分布
    "重大" : 0
    "高" : 0
    "中" : 3
    "低" : 5
```

| 重大度 | 検出数 | 説明 |
|--------|--------|------|
| 🔴 重大 | **0件** | データ損失・機能欠落・移行不可能な制約は検出されなかった |
| 🟠 高 | **0件** | パフォーマンスへの大きな影響・複雑な回避策が必要な問題はない |
| 🟡 中 | **3件** | 軽微な機能差異があるが、代替手段で対応可能 |
| 🟢 低 | **5件** | コスメティックな差異・ベストプラクティスへの準拠に関する指摘 |

---

## 1. 機能パリティ分析

### 1.1 ユースケースカバレッジ

全8ユースケースがモダンアーキテクチャで完全にカバーされていることを確認した。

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

    subgraph "モダン（完全対応）"
        M1["POST /api/todos + TodoFormPage"]
        M2["GET /api/todos + TodoListPage"]
        M3["GET /api/todos/:id + TodoDetailPage"]
        M4["PUT /api/todos/:id + TodoFormPage"]
        M5["DELETE /api/todos/:id + DeleteButton"]
        M6["PATCH /api/todos/:id/toggle + StatusToggle"]
        M7["GET ?status=&priority= + FilterBar"]
        M8["GET ?sortField=&sortDirection= + FilterBar"]
    end

    L1 -->|"✅"| M1
    L2 -->|"✅"| M2
    L3 -->|"✅"| M3
    L4 -->|"✅"| M4
    L5 -->|"✅"| M5
    L6 -->|"✅"| M6
    L7 -->|"✅ 改善"| M7
    L8 -->|"✅"| M8
```

### 1.2 ビジネスルールカバレッジ

全16ビジネスルール（BR-01〜BR-16）を検証し、すべてが実現可能であることを確認した。

| ルールID | ルール内容 | モダンでの実現方法 | 判定 |
|---------|-----------|-----------------|------|
| BR-01 | タイトル必須 | `[Required]` 属性 + React フォームバリデーション | ✅ 完全互換 |
| BR-02 | 説明は任意 | `string?` nullable 型 | ✅ 完全互換 |
| BR-03 | 期限日時は任意 | `DateTime?` nullable 型 | ✅ 完全互換 |
| BR-04 | 優先度デフォルト「中」 | モデルデフォルト値 + フォーム初期値 | ✅ 完全互換 |
| BR-05 | 完了デフォルト false | モデルデフォルト値 | ✅ 完全互換 |
| BR-06 | 作成日時の自動設定 | `TodoService.CreateAsync` で `DateTime.Now` | ✅ 完全互換 |
| BR-07 | 作成日時は編集で不変 | `UpdateAsync` で `CreatedAt` を更新しない | ✅ 完全互換 |
| BR-08 | 完了状態は編集画面から変更不可 | `UpdateTodoDto` に `IsCompleted` を含めない | ✅ 完全互換 |
| BR-09 | 物理削除 | `_context.TodoItems.Remove()` | ✅ 完全互換 |
| BR-10 | 削除前に確認ダイアログ | `window.confirm()` | ✅ 完全互換 |
| BR-11 | 完了切替は確認なしで即時 | API 呼び出し後に即座に状態更新 | ✅ 完全互換 |
| BR-12 | シードデータ5件 | `DatabaseSeeder.SeedAsync()` | ✅ 完全互換 |
| BR-13 | シードはテーブル空時のみ | `!await context.TodoItems.AnyAsync()` | ✅ 完全互換 |
| BR-14 | フィルタとソートの同時適用 | LINQ の `Where` + `OrderBy` チェーン | ✅ 完全互換 |
| BR-15 | ステータス+優先度の同時フィルタ | LINQ で両条件を `Where` チェーン | ✅ 改善互換 |
| BR-16 | 作成日時のデフォルトソートは降順 | `OrderByDescending(t => t.CreatedAt)` | ✅ 完全互換 |

### 問題点

#### [中] R-03: 削除確認ダイアログのメッセージ差異

レガシーでは画面ごとに異なる確認メッセージが使用されている。

| 画面 | レガシーメッセージ |
|------|-----------------|
| 一覧（Default.aspx） | `このタスクを削除してもよろしいですか？` |
| 詳細（Detail.aspx） | `本当に削除しますか？` |

開発プランの `DeleteButton` コンポーネントは共通化されるため、メッセージが統一される可能性がある。機能上の影響はないが、ユーザー体験の完全再現が必要な場合は考慮が必要。

#### [低] R-04: Description フィールドの空文字列 vs null の扱い

レガシーでは `txtDescription.Text.Trim()` の結果が空文字列（`""`）の場合、そのまま空文字列として INSERT される（`null` に変換されない）。モダン版の React フォームでは、空のテキストエリアの値をどのように API に送信するかにより、空文字列または `null` として保存される可能性がある。

### 対策

- **R-03**: `DeleteButton` コンポーネントに `confirmMessage` props を追加し、呼び出し元（一覧/詳細）で異なるメッセージを指定可能にする。または、メッセージを統一して「このタスクを削除してもよろしいですか？」に揃える（ユーザー体験上の影響は軽微）。
- **R-04**: `TodoForm` コンポーネントで、Description が空文字列の場合は空文字列のまま API に送信する実装とする。API 側（`CreateTodoDto` / `UpdateTodoDto`）では `string?` として受け取り、EF Core が適切にマッピングする。レガシーと完全に一致させる場合は、空文字列をそのまま保存する。

---

## 2. データ互換性評価

### 2.1 データモデル互換性

```mermaid
flowchart TB
    subgraph "レガシー TodoItems テーブル"
        LT["Id INTEGER PK AUTO<br/>Title TEXT NOT NULL<br/>Description TEXT<br/>CreatedAt TEXT NOT NULL<br/>DueDate TEXT<br/>Priority INTEGER NOT NULL DEFAULT 1<br/>IsCompleted INTEGER NOT NULL DEFAULT 0"]
    end

    subgraph "モダン EF Core マッピング"
        MT["Id int PK (AUTOINCREMENT)<br/>Title string (IsRequired)<br/>Description string? (nullable)<br/>CreatedAt DateTime → TEXT (ValueConverter)<br/>DueDate DateTime? → TEXT (ValueConverter)<br/>Priority Priority enum → INTEGER (HasDefaultValue)<br/>IsCompleted bool → INTEGER (HasDefaultValue)"]
    end

    subgraph "互換性判定"
        V1["✅ テーブル名: TodoItems 一致"]
        V2["✅ カラム名: 全7カラム 一致"]
        V3["✅ データ型: 全カラム互換"]
        V4["✅ デフォルト値: Priority=1, IsCompleted=0 一致"]
        V5["✅ NULL許容: Description, DueDate のみ NULL 一致"]
    end

    LT -->|"完全互換"| MT
    MT --> V1
    MT --> V2
    MT --> V3
    MT --> V4
    MT --> V5
```

### 2.2 日付フォーマット互換性（対策済み）

アーキテクチャ設計書で `ValueConverter` による日付フォーマット互換性の対策が事前に設計されていることを確認した。

```mermaid
flowchart LR
    subgraph "レガシー"
        L["TodoRepository<br/>DateFormat = 'yyyy-MM-dd HH:mm:ss'<br/>読み取り: ParseExact(DateFormats配列)"]
    end

    subgraph "モダン（ValueConverter適用）"
        M["TodoDbContext<br/>DateFormat = 'yyyy-MM-dd HH:mm:ss'<br/>ValueConverter で読み書き統一"]
    end

    subgraph "SQLite DB (共有)"
        DB["CreatedAt TEXT: '2025-01-10 14:30:00'<br/>DueDate TEXT: '2025-01-12 14:30:00' or NULL"]
    end

    L <-->|"読み書き"| DB
    M <-->|"読み書き（同一フォーマット）"| DB
```

| 検証項目 | 結果 | 詳細 |
|---------|------|------|
| 既存データの読み取り | ✅ | `ValueConverter` で `yyyy-MM-dd HH:mm:ss` を `DateTime.ParseExact` でパース |
| 新規データの書き込み | ✅ | `ValueConverter` で `DateTime.ToString("yyyy-MM-dd HH:mm:ss")` で格納 |
| 更新データの書き込み | ✅ | 同上。フォーマットが変わらない |
| 既存DBファイルの変更 | ✅ | 不要。スキーマ変更なし |
| マイクロ秒精度 | ✅ | レガシーと同様に秒精度で格納 |
| DB共有の安全性 | ✅ | 同一フォーマットのため双方向互換 |

### 2.3 Priority 列挙型の値互換性

| 値名 | レガシー値 | モダン値 | 互換性 |
|------|-----------|---------|--------|
| Low | 0 | 0 | ✅ |
| Medium | 1 | 1 | ✅ |
| High | 2 | 2 | ✅ |

### 2.4 接続文字列の互換性

| 項目 | レガシー | モダン | 影響 |
|------|---------|--------|------|
| Data Source | `\|DataDirectory\|\\TodoApp.db` | `TodoApp.db` | パス解決方法が異なるが、DB ファイルの配置で対応可 |
| Version | `Version=3;` | 不要 | Microsoft.Data.Sqlite では自動判定 |
| Provider | `System.Data.SQLite` | `Microsoft.EntityFrameworkCore.Sqlite` | EF Core 経由で透過的にアクセス |

### 問題点

#### [中] R-01: ToggleComplete のアトミック性の変更

レガシーでは SQL の `CASE` 式で `IsCompleted` を原子的に反転しているが、モダン版では EF Core でエンティティを読み取り → C# で値を反転 → SaveChanges で保存する2ステップ操作になる。

```
レガシー: UPDATE SET IsCompleted = CASE WHEN IsCompleted = 1 THEN 0 ELSE 1 END WHERE Id = @Id
モダン:   entity = FindAsync(id) → entity.IsCompleted = !entity.IsCompleted → SaveChangesAsync()
```

#### [中] R-02: DueDate NULL 値のソート順

SQLite では NULL 値のソート順は ASC で先頭、DESC で末尾になる。EF Core LINQ の `OrderBy(t => t.DueDate)` が生成する SQL でも同じ動作となるが、ValueConverter 適用時のクエリ翻訳がサーバーサイドで正しく実行されることを確認する必要がある。

### 対策

- **R-01**: ToDoアプリの利用シナリオ（シングルユーザー・ローカル使用）では同時アクセスの競合は発生しない。EF Core の標準的な楽観的同時実行制御で十分。将来的にマルチユーザー対応が必要になった場合は、`ExecuteSqlRawAsync` でアトミックな SQL を直接実行する方法にフォールバック可能。
- **R-02**: EF Core SQLite プロバイダは ValueConverter 適用時でも `ORDER BY` 句をサーバーサイド（SQL レベル）で実行するため、NULL のソート順は SQLite のデフォルト動作と一致する。Phase 6 の動作確認（タスク 6-4）で期限日時ソートの NULL 処理を検証項目に含めることを推奨。

---

## 3. 技術的リスク評価

### 3.1 フレームワーク移行の評価

```mermaid
flowchart TB
    subgraph "移行パス評価"
        direction TB
        F1[".NET Framework 4.8 → .NET 8"]
        F2["ASP.NET Web Forms → ASP.NET Core Web API"]
        F3["サーバーサイドレンダリング → React SPA"]
        F4["System.Data.SQLite → EF Core SQLite"]
        F5["ConfigurationManager → IConfiguration"]
        F6["直接インスタンス化 → DI"]
    end

    F1 -->|"✅ 完全リライト<br/>破壊的変更の影響なし"| R1["リスク: なし"]
    F2 -->|"✅ アーキテクチャ変更<br/>全メソッドマッピング済み"| R2["リスク: なし"]
    F3 -->|"✅ UI再実装<br/>全コンポーネント設計済み"| R3["リスク: なし"]
    F4 -->|"✅ ORM導入<br/>ValueConverter対策済み"| R4["リスク: なし"]
    F5 -->|"✅ 設定方式変更<br/>appsettings.json定義済み"| R5["リスク: なし"]
    F6 -->|"✅ DI導入<br/>Program.cs設計済み"| R6["リスク: なし"]
```

**判定**: 本プロジェクトは段階的マイグレーションではなく**完全リライト**方式を採用しているため、.NET Framework → .NET 8 の破壊的変更の直接的影響を受けない。レガシーコードからのロジック移植はすべてマッピングドキュメントで追跡されている。

### 3.2 非サポート API / 廃止予定機能の使用

| レガシーで使用している API | モダンでの代替 | 状態 |
|--------------------------|-------------|------|
| `System.Web.UI.Page` | ASP.NET Core Controller | ✅ 対応済み |
| `System.Web.UI.WebControls.*` | React コンポーネント | ✅ 対応済み |
| `ConfigurationManager` | `IConfiguration` | ✅ 対応済み |
| `System.Data.SQLite.*` | `Microsoft.EntityFrameworkCore.Sqlite` | ✅ 対応済み |
| `HttpApplication` (Global.asax) | `Program.cs` トップレベルコード | ✅ 対応済み |
| `ViewState` | React `useState` / URL パラメータ | ✅ 対応済み |
| `PostBack` | REST API + `fetch` | ✅ 対応済み |

**判定**: 廃止予定機能の使用はない。すべてのレガシー API に対して適切な代替が設計されている。

### 3.3 サードパーティライブラリの互換性

#### Backend

| パッケージ | バージョン | .NET 8 互換性 | 長期サポート |
|-----------|----------|-------------|------------|
| `Microsoft.EntityFrameworkCore.Sqlite` | 8.0.* | ✅ ネイティブ対応 | LTS（.NET 8） |
| `Microsoft.EntityFrameworkCore.Design` | 8.0.* | ✅ ネイティブ対応 | LTS |

#### Frontend

| パッケージ | バージョン | 安定性 | コミュニティサポート |
|-----------|----------|--------|------------------|
| `react` / `react-dom` | ^18 | ✅ 安定版 | 最大級のエコシステム |
| `react-router-dom` | ^6 | ✅ 安定版 | 広く採用 |
| `typescript` | ^5 | ✅ 安定版 | Microsoft 公式 |
| `vite` | ^5 | ✅ 安定版 | 急速に成長中 |
| `tailwindcss` | ^3 | ✅ 安定版 | 広く採用 |

**判定**: すべてのパッケージが安定版であり、互換性の問題はない。

### 3.4 パフォーマンスへの影響

| 側面 | レガシー | モダン | 影響 |
|------|---------|--------|------|
| DB アクセス | 生 SQL（低オーバーヘッド） | EF Core LINQ（若干のオーバーヘッド） | 🟡 微増（数ミリ秒程度） |
| ページレンダリング | サーバー側 HTML 生成 | クライアント側 React レンダリング | 🟢 初回ロード後は高速 |
| ネットワーク | HTML 全体を毎回送信 | JSON データのみ送受信 | 🟢 **改善**（データ量削減） |
| フィルタリング | ステータス+優先度同時フィルタ時にメモリフィルタ | LINQ で SQL レベルフィルタ | 🟢 **改善** |
| 非同期処理 | 同期（スレッドブロッキング） | async/await（非ブロッキング） | 🟢 **改善** |
| 初回表示 | サーバーから完成 HTML | SPA バンドルのダウンロード | 🟡 初回は若干遅い可能性 |

**判定**: 全体的にパフォーマンスは**改善方向**。EF Core の微小なオーバーヘッドと SPA 初回ロードのバンドルサイズは、ToDoアプリの規模では無視できるレベル。

### 3.5 セキュリティ上の考慮事項

| 項目 | レガシー | モダン | 評価 |
|------|---------|--------|------|
| XSS 対策 | `Server.HtmlEncode()` 手動適用 | React JSX 自動エスケープ | 🟢 **改善** |
| SQL インジェクション | パラメータ化クエリ | EF Core LINQ（パラメータ化自動） | 🟢 維持 |
| CSRF 対策 | ViewState による暗黙的保護 | SPA + REST API（トークンベース推奨） | 🟡 注意（後述） |
| 入力バリデーション | `RequiredFieldValidator`（サーバー＆クライアント） | `[Required]` 属性 + React バリデーション | 🟢 維持 |
| エラー情報の漏洩 | ASP.NET デフォルトエラーページ | `UseExceptionHandler` + Production モード | 🟢 **改善** |

**CSRF に関する注記**: レガシーの Web Forms は ViewState とイベントバリデーションにより暗黙的に CSRF 保護が提供されていた。モダンの REST API では、同一オリジンからの fetch 呼び出しを使用するため、ブラウザの SameSite Cookie ポリシーと CORS 設定により基本的な保護は確保される。本アプリケーションは認証機能を持たないため、CSRF は実質的なリスクとはならない。

### 問題点

#### [低] R-06: エラーハンドリングのタスク定義が不明確

開発プランにおいて、グローバル例外ハンドラ（`UseExceptionHandler`）やAPIエラーレスポンスの統一フォーマットに関する実装が明示的なタスクとして定義されていない。`technical-changes.md` のエラーハンドリング変更セクションで言及はされているが、どのタスクで実装するかが不明確。

#### [低] R-08: createdAt ソート方向の制御

レガシーでは `createdAt` でソートする場合、ユーザーが「昇順」を選択しても常に降順（DESC）で返される仕様がある。モダン版の `TodoService.GetAllAsync` で `default` ケースとして `OrderByDescending(t => t.CreatedAt)` が設計されており、この動作は維持される。ただし、この「暗黙の仕様」が実装時に見落とされないよう、コード内にコメントとして明記することを推奨。

### 対策

- **R-06**: Phase 3 タスク 3-3（Program.cs DI/ミドルウェア構成）にて `UseExceptionHandler` の設定を含めることを推奨。`[ApiController]` 属性によるモデルバリデーションエラーの自動 400 レスポンスは標準で動作するため、追加実装の負担は最小限。
- **R-08**: `TodoService.GetAllAsync` のソートロジックに `// レガシー互換: createdAt ソートは常に降順（UI の昇順/降順指定を無視）` のコメントを追記する。Phase 6 の動作確認チェックリストにこの動作の検証を含める。

---

## 4. 依存関係の評価

### 4.1 NuGet パッケージの互換性

```mermaid
flowchart LR
    subgraph "レガシー packages.config"
        LP1["System.Data.SQLite 1.0.118"]
        LP2["System.Data.SQLite.Core 1.0.118"]
        LP3["MSBuild.Web.targets 14.0.0.3"]
        LP4["Stub.System.Data.SQLite.Core.NetFramework 1.0.118.0"]
    end

    subgraph "モダン PackageReference"
        MP1["Microsoft.EntityFrameworkCore.Sqlite 8.0.*"]
        MP2["Microsoft.EntityFrameworkCore.Design 8.0.*"]
    end

    LP1 -->|"置換"| MP1
    LP2 -->|"内包"| MP1
    LP3 -->|"不要（SDK形式）"| X1["削除"]
    LP4 -->|"不要（.NET Core）"| X2["削除"]

    style X1 fill:#f5f5f5,stroke:#999
    style X2 fill:#f5f5f5,stroke:#999
```

| 検証項目 | 結果 | 詳細 |
|---------|------|------|
| `System.Data.SQLite` → `Microsoft.Data.Sqlite` | ✅ | EF Core SQLite プロバイダが内部で使用 |
| ネイティブバイナリの互換性 | ✅ | .NET 8 ランタイムに内包、追加ライブラリ不要 |
| EF Core 8.0 と .NET 8 の互換性 | ✅ | 同一メジャーバージョン、完全互換 |
| Design パッケージの用途 | ✅ | 開発時のマイグレーションツール専用 |

### 4.2 .NET Framework → .NET 8 の破壊的変更

本プロジェクトは完全リライト方式のため、インプレース移行における破壊的変更の直接的影響はない。参照として、レガシーで使用されている API と対応を以下に示す。

| レガシー API | .NET 8 での状態 | モダン版での対応 |
|-------------|---------------|----------------|
| `System.Configuration.ConfigurationManager` | 互換パッケージあり（非推奨） | `IConfiguration` に完全置換 ✅ |
| `System.Web.*` | .NET Core に存在しない | ASP.NET Core API に完全置換 ✅ |
| `System.Data.SQLite` | .NET Core 非対応 | EF Core SQLite に完全置換 ✅ |
| `DateTime.Now` | 動作変更なし | そのまま使用 ✅ |
| `string.IsNullOrEmpty` | 動作変更なし | そのまま使用 ✅ |
| `Convert.ToInt32` | 動作変更なし | そのまま使用 ✅ |
| LINQ (`System.Linq`) | 動作変更なし | そのまま使用 ✅ |

### 4.3 System.Data.SQLite → Microsoft.Data.Sqlite の移行リスク

| 検証項目 | リスク | 詳細 |
|---------|-------|------|
| 接続文字列の互換性 | ✅ 対処済み | `Version=3;` と `\|DataDirectory\|` の除去が設計書に明記 |
| パラメータバインド | ✅ 影響なし | EF Core が内部的に処理 |
| NULL 値の処理 | ✅ 影響なし | 両プロバイダとも `DBNull.Value` / `null` を同等に処理 |
| BLOB/TEXT の型マッピング | ✅ 影響なし | 日付は TEXT 型、ValueConverter で制御 |
| WAL モード | ✅ 影響なし | どちらのプロバイダでもデフォルト動作 |
| 暗号化機能 | ✅ 不使用 | レガシーで暗号化は使用していない |

### 問題点

依存関係に関する重大な問題は検出されなかった。

### 対策

特になし。パッケージの互換性は十分に確認されている。

---

## 5. 開発プランの実現可能性

### 5.1 フェーズ構成と依存関係の検証

```mermaid
flowchart TB
    P1["Phase 1: プロジェクト基盤構築<br/>7タスク<br/>Backend/Frontend スケルトン"]
    P2["Phase 2: データ層実装<br/>6タスク<br/>モデル・DbContext・DTO"]
    P3["Phase 3: ビジネスロジック層<br/>3タスク<br/>サービス層・DI構成"]
    P4["Phase 4: プレゼンテーション層<br/>6タスク<br/>Controller・全ページ"]
    P5["Phase 5: 静的リソース・共通UI<br/>3タスク<br/>レイアウト・Tailwind"]
    P6["Phase 6: 統合とビルド確認<br/>5タスク<br/>SPA配信・動作確認"]

    P1 -->|"✅"| P2
    P2 -->|"✅"| P3
    P3 -->|"✅"| P4
    P4 -->|"✅"| P5
    P5 -->|"✅"| P6

    style P1 fill:#e8f5e9
    style P2 fill:#e8f5e9
    style P3 fill:#e8f5e9
    style P4 fill:#e8f5e9
    style P5 fill:#e8f5e9
    style P6 fill:#e8f5e9
```

**依存関係の矛盾チェック結果**: ✅ 矛盾なし

| フェーズ間依存 | 検証結果 | 理由 |
|-------------|---------|------|
| Phase 1 → Phase 2 | ✅ | プロジェクトが存在しないとモデル定義不可 |
| Phase 2 → Phase 3 | ✅ | モデル・DbContext がないとサービス層を実装不可 |
| Phase 3 → Phase 4 | ✅ | サービス層がないとコントローラーを実装不可 |
| Phase 4 → Phase 5 | ✅ | ページコンポーネントが存在しないとスタイリング不可 |
| Phase 5 → Phase 6 | ✅ | 全機能が揃ってから統合テスト |

### 5.2 タスク内部の依存関係の検証

| タスク依存 | 宣言された依存 | 検証結果 |
|-----------|-------------|---------|
| 2-1 (Priority enum) → 1-1 | ✅ | Backend プロジェクトが必要 |
| 2-2 (TodoItem) → 2-1 | ✅ | Priority 型を参照 |
| 2-3 (DTO) → 2-2 | ✅ | TodoItem 型を参照 |
| 2-4 (DbContext) → 2-2 | ✅ | TodoItem エンティティを構成 |
| 2-5 (Seeder) → 2-4 | ✅ | DbContext を使用 |
| 2-6 (TS型) → 1-4 | ✅ | Frontend プロジェクトが必要 |
| 3-1 (ITodoService) → 2-3 | ✅ | DTO 型をシグネチャで使用 |
| 3-2 (TodoService) → 3-1, 2-4 | ✅ | インターフェースと DbContext |
| 3-3 (Program.cs) → 3-2, 2-5 | ✅ | DI 登録にサービスとシーダーが必要 |
| 4-1 (Controller) → 3-2 | ✅ | ITodoService をDI注入 |
| 4-2 (API通信) → 2-6, 4-1 | ✅ | TypeScript 型とAPI エンドポイント |
| 4-3 (Router) → 1-5 | ✅ | react-router-dom パッケージが必要 |
| 4-4〜4-6 → 4-2, 4-3 | ✅ | API通信モジュールとルーティングが必要 |
| 5-1 (Layout) → 4-3 | ✅ | Router の Outlet を含むレイアウト |
| 5-3 (Tailwind) → 5-1, 4-4〜4-6 | ✅ | 全コンポーネントにスタイル適用 |
| 6-1 (ビルド設定) → 5-3 | ✅ | スタイリング完了後にビルド設定 |
| 6-2 (SPA配信) → 6-1, 3-3 | ✅ | ビルド出力先と Program.cs の設定 |

### 5.3 実装順序の妥当性評価

**ボトムアップ設計**: データ層 → ビジネスロジック層 → API層 → プレゼンテーション層 の順序は、各層の依存関係に沿った自然な実装順序であり、適切と判断する。

**Backend/Frontend 並行開発**: Phase 1 で Backend（1-1〜1-3）と Frontend（1-4〜1-7）が並行で進行可能。Phase 2 でも TypeScript 型定義（2-6）と Backend モデル（2-1〜2-5）が並行可能。これは効率的なプラン構成である。

### 5.4 見落としているタスクの検証

| 検証項目 | 状態 | 説明 |
|---------|------|------|
| グローバル例外ハンドラの設定 | ⚠️ 暗黙的 | タスク 3-3（Program.cs）に含まれると想定されるが明示されていない |
| React エラーバウンダリ | ⚠️ 未記載 | API エラー時の表示は各ページの実装で対応するが、グローバルエラーバウンダリは未記載 |
| Loading 状態の表示 | ⚠️ 未記載 | API 呼び出し中の表示状態が明示されていないが、各ページ実装（4-4〜4-6）で対応可能 |
| `launchSettings.json` | ⚠️ 未記載 | 開発環境の起動設定ファイルが明示されていないが、`dotnet new webapi` テンプレートで自動生成 |
| `.gitignore` の更新 | ℹ️ 未記載 | `node_modules/`, `wwwroot/` などの除外設定が必要 |
| API レスポンスの日付形式 | ℹ️ 暗黙的 | JSON シリアライズ時の DateTime フォーマット（ISO 8601）の明示がないが、ASP.NET Core のデフォルトで適切に処理 |

### 問題点

#### [低] R-05: Gantt 図とタスク表の項目数の軽微な不一致

Gantt 図のアイテム数がタスク表と完全に一致していない箇所がある。

| フェーズ | タスク表 | Gantt | 差異 |
|---------|---------|-------|------|
| Phase 2 | 6タスク（2-1〜2-6） | 5アイテム（p2t1〜p2t5） | 2-1 と 2-2 が Gantt では1アイテムに統合 |
| Phase 4 | 6タスク（4-1〜4-6） | 5アイテム（p4t1〜p4t5） | 4-3（React Router）が Gantt に未表示 |
| Phase 5 | 3タスク（5-1〜5-3） | 2アイテム（p5t1〜p5t2） | 5-2（index.html 更新）が Gantt に未表示 |
| Phase 6 | 5タスク（6-1〜6-5） | 2アイテム（p6t1〜p6t2） | 6-3〜6-5（非コードタスク）が Gantt に未表示 |

#### [低] R-07: 日付フォーマット問題（対策済みだが実装時の注意が必要）

ValueConverter の実装はアーキテクチャ設計書に詳細なコードが記載されているが、Phase 2 のタスク 2-4（TodoDbContext 実装）で正確に反映されることを確認する必要がある。

### 対策

- **R-05**: Gantt 図はあくまで概要レベルの視覚化であり、実際のタスク管理はタスク表に基づく。影響は軽微であり、必要に応じて Gantt 図を更新する。
- **R-07**: タスク 2-4 の実装時に `architecture-design.md` セクション 3.2 の `TodoDbContext` 設定コードを参照し、`ValueConverter` の設定を確実に実装する。Phase 6 の動作確認（タスク 6-5: レガシーDB移行確認）で既存データの読み取りを検証する。

---

## リスク一覧表

| ID | カテゴリ | リスク内容 | 影響度 | 発生確率 | 重大度 | 対策 |
|----|---------|-----------|--------|---------|--------|------|
| R-01 | データ互換性 | ToggleComplete が Read-Modify-Write に変更され、理論上の競合可能性 | 中 | 極低 | 🟡 中 | シングルユーザーアプリのため実質影響なし。必要時は `ExecuteSqlRawAsync` でアトミック操作にフォールバック可能 |
| R-02 | データ互換性 | DueDate NULL 値の ValueConverter 適用時のソート順 | 中 | 低 | 🟡 中 | Phase 6 動作確認で DueDate NULL のソート結果を検証項目に追加 |
| R-03 | 機能パリティ | 削除確認ダイアログのメッセージが画面間で異なる | 低 | 中 | 🟡 中 | `DeleteButton` に `confirmMessage` props を追加するか、メッセージを統一 |
| R-04 | データ互換性 | Description の空文字列 vs null の扱い | 低 | 低 | 🟢 低 | フロントエンドで空文字列をそのまま送信する実装で対応 |
| R-05 | 開発プラン | Gantt 図とタスク表の項目数の軽微な不一致 | 極低 | 確定 | 🟢 低 | タスク表を正とし、Gantt は概要表示と位置付け |
| R-06 | 技術的 | グローバル例外ハンドラのタスク定義が不明確 | 低 | 低 | 🟢 低 | タスク 3-3（Program.cs）に含めて実装 |
| R-07 | データ互換性 | ValueConverter 実装の正確性（対策済み） | 高 | 極低 | 🟢 低 | 設計書のコードを参照し実装。Phase 6 で検証 |
| R-08 | 機能パリティ | createdAt ソート方向の暗黙的仕様の見落とし | 中 | 低 | 🟢 低 | コード内コメントで明記。Phase 6 動作確認チェックリストに含める |

---

## 推奨事項

### 必須対応（実装時に確実に反映すべき事項）

1. **ValueConverter の正確な実装**: タスク 2-4 の `TodoDbContext` 実装時に、`architecture-design.md` セクション 3.2 のコードを正確に反映し、`CreatedAt` と `DueDate` の両プロパティに `ValueConverter` を適用すること
2. **createdAt ソートの仕様維持**: `TodoService.GetAllAsync` のデフォルトソートケースで `OrderByDescending(t => t.CreatedAt)` を実装し、ソート方向パラメータを無視する動作を維持すること
3. **Phase 6 動作確認チェックリストの活用**: 開発プランに定義された12項目の動作確認チェックリストを全件実行すること

### 推奨対応（品質向上のための追加事項）

4. **削除確認メッセージの仕様決定**: 一覧と詳細で同一メッセージとするか、レガシーと同様に異なるメッセージとするかを事前に決定する
5. **エラーハンドリングの明確化**: タスク 3-3（Program.cs）で `UseExceptionHandler` の Production モード設定を含め、エラー情報の漏洩を防止する
6. **React コンポーネントのローディング状態**: API 呼び出し中のローディング表示を各ページコンポーネント（4-4〜4-6）の実装に含める
7. **Phase 6 検証項目の追加**: 以下の検証を動作確認チェックリストに追加する
   - DueDate が NULL のタスクの期限日時ソート（昇順/降順）の表示順
   - 既存の `TodoApp.db` をモダンアプリにそのまま配置した場合の読み取り確認
   - 空のテーブル状態でのシードデータ投入確認

### 将来的な改善提案（本移行のスコープ外）

8. **テストの追加**: ユニットテスト（サービス層）と E2E テスト（主要ユースケース）の追加を将来的に検討
9. **API ドキュメントの自動生成**: Swagger/OpenAPI の導入を検討
10. **パフォーマンス最適化**: React.lazy による遅延ロード、API レスポンスキャッシュの検討

---

## 結論

本モダナイゼーション計画は、**実行可能**と判定する。

- 全8ユースケース・全16ビジネスルールの機能パリティが設計レベルで確認されている
- 最大のリスクであった日付フォーマット互換性は、ValueConverter による対策が事前に設計されている
- データモデル（テーブル構造・型・デフォルト値）の完全な互換性が確保されている
- フレームワーク移行は完全リライト方式のため、破壊的変更の直接的影響を受けない
- 検出された8件のリスクはすべて中・低レベルであり、既知の対策で解決可能
- 開発プランの6フェーズ・30タスクは適切な依存関係で構成されており、実装順序に矛盾がない

```mermaid
flowchart LR
    A["レガシー<br/>ASP.NET Web Forms<br/>.NET Framework 4.8<br/>System.Data.SQLite"] 
    
    A -->|"✅ 実行可<br/>リスクレベル: 低<br/>重大問題: 0件"| 
    
    B["モダン<br/>React + ASP.NET Core<br/>.NET 8<br/>EF Core SQLite"]

    style A fill:#fff3e0,stroke:#ff9800
    style B fill:#e8f5e9,stroke:#4caf50
```
