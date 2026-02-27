# ステップ 4 レビューレポート

## レビュー概要
- **レビュー対象**: モダナイゼーション計画の構築（architecture-design.md, migration-mapping.md, development-plan.md, technical-changes.md）
- **レビュー日時**: 2025-01-20
- **判定結果**: 【不合格】
- **リビジョン**: 初回

## 評価サマリー

| # | 観点 | 評価 | 重大度 |
|---|------|------|--------|
| 1 | ターゲット技術スタック反映 | ✅ 合格 | - |
| 2 | 現行機能のマッピング網羅性 | ✅ 合格 | - |
| 3 | API設計（CRUD+フィルタ・ソート） | ✅ 合格 | - |
| 4 | Reactコンポーネント設計（全4画面） | ✅ 合格 | - |
| 5 | ビジネスルール互換性（BR-01〜BR-16） | ✅ 合格 | - |
| 6 | 開発プランの実現可能性と順序 | ❌ 不合格 | 中 |
| 7 | データベース互換性（既存SQLite DB） | ❌ 不合格 | 高 |

## 検出事項

### 🔴 重大（不合格要因）

#### 1. 既存SQLiteの日付フォーマット互換性に対する具体的戦略が欠落

- **問題**: `architecture-design.md` セクション3.3（行397）に「日付フォーマット: EF Core SQLite プロバイダのデフォルト動作に合わせ、互換性を確保」と記載されているが、**具体的な互換性確保の戦略が一切記述されていない**。
  - レガシーは `System.Data.SQLite` を使用し、日付を `yyyy-MM-dd HH:mm:ss` 形式のTEXT型で格納している（`TodoRepository.cs` 行12, `DatabaseHelper.cs` 行46 で確認）。
  - EF Core SQLite プロバイダ（`Microsoft.Data.Sqlite`）は DateTime を TEXT として格納する際、デフォルトで ISO 8601 形式（`yyyy-MM-dd HH:mm:ss.fffffff`）を使用する。
  - さらにレガシーは読み取り時に4種類のフォーマットで `DateTime.ParseExact` している（`TodoRepository.cs` 行13）。
  - 「既存の SQLite データベースをそのまま使用する」（architecture-design.md 行392）と明記しているにもかかわらず、レガシーデータの読み取り互換性、新規データとの混在フォーマット、ソート順への影響に対する対策が示されていない。
- **箇所**: `docs/modern/architecture-design.md` セクション3.3「マイグレーション戦略」（行392-397）
- **改善案**: 以下のいずれかの戦略を具体的に記述すること：
  1. EF Core の `ValueConverter<DateTime, string>` を使用して、レガシーと同じ `yyyy-MM-dd HH:mm:ss` フォーマットでの読み書きを強制する
  2. データマイグレーションスクリプトを用意し、既存データの日付フォーマットを EF Core 互換に変換する
  3. `TodoDbContext.OnModelCreating` 内で各日付プロパティにカスタムコンバータを設定する具体的なコードを示す

#### 2. 開発プランのタスク総数に事実誤認がある

- **問題**: `development-plan.md` の概要セクション（行10）に「**総タスク数**: 39タスク」と記載されているが、フェーズ別サマリー表（行452）では「**合計 30**」と記載されており矛盾している。実際に各フェーズのタスクを数えると Phase 1: 7 + Phase 2: 6 + Phase 3: 3 + Phase 4: 6 + Phase 5: 3 + Phase 6: 5 = **30タスク** が正確な数値である。ドキュメント冒頭の「39」は明らかな誤りであり、計画の信頼性を損なう。
- **箇所**: `docs/modern/development-plan.md` 行10
- **改善案**: 行10の「総タスク数: 39タスク」を「総タスク数: 30タスク」に修正する。

### 🟡 注意（改善推奨）

#### 1. DTO に Priority 値の範囲バリデーションが未定義

- **問題**: `CreateTodoDto` / `UpdateTodoDto` で `Priority` フィールドが `int` 型で定義されているが、有効値の範囲（0〜2）を制約するバリデーション属性（例: `[Range(0, 2)]`）が設計に含まれていない。レガシーでは DropDownList によってUI側で値が制約されていたが、モダンの REST API では任意の整数値を送信可能であり、`Priority: 99` のような不正値がデータベースに保存されるリスクがある。
- **箇所**: `docs/modern/development-plan.md` 行159-171（CreateTodoDto の成果物コード）、`docs/modern/architecture-design.md` 行197-204（CreateTodoDto 定義）
- **改善案**: `CreateTodoDto` と `UpdateTodoDto` の `Priority` プロパティに `[Range(0, 2, ErrorMessage = "優先度は0（低）、1（中）、2（高）のいずれかです。")]` を追加する設計にする。

#### 2. API仕様に `createdAt` ソート時の方向固定動作が未記載

- **問題**: レガシーの `TodoRepository.GetAll()` では、`sortField` が `createdAt` の場合、`sortDirection` パラメータに関わらず常に `DESC`（降順）が適用される（`TodoRepository.cs` 行62-64）。ビジネスルール BR-16 にも「作成日時のデフォルトソートは降順」と定義されている。モダン側の LINQ 実装（`technical-changes.md` 行413-415）では `_ => query.OrderByDescending(t => t.CreatedAt)` として正しく再現されているが、API仕様書（`architecture-design.md` セクション4.1）にはこの動作制約が明記されていない。APIコンシューマーが `sortField=createdAt&sortDirection=ASC` を指定しても昇順にならないことを知らないと混乱する。
- **箇所**: `docs/modern/architecture-design.md` セクション4.1 GET /api/todos のクエリパラメータ表（行436-438）
- **改善案**: `sortField` パラメータの説明または注記として「`createdAt` 指定時は `sortDirection` は無視され、常に降順（DESC）が適用される（レガシー互換動作）」を追加する。

#### 3. 削除確認ダイアログのメッセージ差異が未記載

- **問題**: レガシーでは画面によって削除確認メッセージが異なる：
  - 一覧画面: `このタスクを削除してもよろしいですか？`（system-requirements-api.md 行196）
  - 詳細画面: `本当に削除しますか？`（system-requirements-api.md 行197）
  
  モダン計画のどのドキュメントにも画面別の確認メッセージが定義されていない。`technical-changes.md` 行204 では一覧の例のみ示している。レガシーと完全互換を目指すなら両メッセージを保持すべきだが、統一するなら変更点として明記すべき。
- **箇所**: `docs/modern/architecture-design.md` DeleteButton コンポーネント定義、`docs/modern/technical-changes.md` 行204
- **改善案**: 以下のいずれかを明記する：
  - レガシー互換: 一覧と詳細で異なる確認メッセージを使用する設計を記載
  - 改善: メッセージを統一する場合、技術的変更点として記載

#### 4. ToggleComplete のアトミック性変更がリスクとして未記載

- **問題**: レガシーでは `ToggleComplete` を単一の SQL `CASE` 式で実行しており、読み取りと書き込みがアトミック（1つのUPDATE文）である（`TodoRepository.cs` 行170）。モダン設計では「IsCompleted をC#側で反転して保存」（development-plan.md 行231）と記載されており、Read → Modify → Write パターンとなる。単一ユーザーのToDoアプリとしてはリスクは低いが、技術的変更点として動作メカニズムの差異を記載すべき。
- **箇所**: `docs/modern/development-plan.md` 行231、`docs/modern/technical-changes.md` セクション3.4
- **改善案**: `technical-changes.md` のToggleComplete対応箇所に「レガシーではSQL CASE式で1文でアトミックに反転していたが、モダンではEF Coreでエンティティを読み込み→C#で反転→SaveChangesの3ステップとなる。並行アクセスのリスクは本アプリの利用形態上は低い」と注記する。

#### 5. Description の空文字列 vs null の挙動差異が未考慮

- **問題**: レガシーの `Edit.aspx.cs` では `txtDescription.Text.Trim()` の結果をそのまま `TodoItem.Description` に設定する。ユーザーが説明を空にした場合、`Trim()` の結果は空文字列 `""` となり、`TodoRepository.Add()` の `(object)item.Description ?? DBNull.Value` では null チェックのみのため、空文字列はそのまま `""` として DB に格納される。一方、モダンの `CreateTodoDto.Description` は `string?` 型（nullable）であり、JSON で `"description": ""` を受け取った場合の挙動（空文字列保持 or null 変換）や、フロント側での空文字列の扱いが明記されていない。
- **箇所**: `docs/modern/architecture-design.md` DTO定義（行197-204）、`docs/modern/development-plan.md` CreateTodoDto（行159-171）
- **改善案**: サービス層での Description の正規化ロジック（空文字列 → null 変換の有無）を明記する。または、DTO に `[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]` などの設定方針を示す。

### 🟢 良好点

1. **技術スタック選定の的確さ**: `modern-plan.md` で定義されたターゲットスタック（React + Tailwind CSS / ASP.NET Core Web API / SQLite）が4つの全ドキュメントで一貫して反映されている。

2. **ファイルマッピングの網羅性**: `migration-mapping.md` のレガシー→モダンファイル対応表は20件のレガシーファイルすべてを網羅し、新規追加14件（Backend）+ 26件（Frontend）、削除対象20件が明確に整理されている。

3. **メソッドマッピングの精度**: `TodoRepository` の6メソッドすべてが `TodoService` の async メソッドに正確にマッピングされ、パラメータの変更理由（`filter` → `status`/`priority` 分離）も明記されている。

4. **ビジネスルールの完全対応**: BR-01〜BR-16 の全16件について、モダンでの実現方法と互換性が `technical-changes.md` セクション4 で網羅的に検証されている。BR-15（同時フィルタ）の改善（メモリフィルタ廃止→LINQ統一）も適切に記録されている。

5. **API設計の充実度**: 6つのRESTエンドポイントすべてにリクエスト・レスポンスの具体例、エラーレスポンス形式、CORS設定が定義されており、実装可能な粒度で記述されている。

6. **UIコンポーネントのきめ細かいマッピング**: Web Forms の20個のサーバーコントロールが個別にReactコンポーネント/JSX要素にマッピングされ、イベント処理方式の変更（PostBack → API呼び出し）も6パターンすべて対応表に記載されている。

7. **CSS→Tailwind CSS マッピング表の実用性**: `development-plan.md` Phase 5 の CSS マッピング表は18項目の具体的なクラス対応を示しており、実装者がすぐに作業に取り掛かれる実用的なレベルである。

8. **DI構成の明確さ**: `architecture-design.md` セクション2.3 で DI コンテナの依存関係図と `Program.cs` の登録コードが具体的に示されている。

9. **画面遷移設計の完全性**: React Router のルーティング定義（4ルート）と状態遷移図が、レガシーの画面遷移（`system-requirements-ui.md` セクション2の遷移図）と完全に一致している。

## 合否判定理由

**不合格**とする。理由は以下の🔴重大事項2件が存在するため：

1. **日付フォーマット互換性戦略の欠落**（重大度: 高）: 計画の中核目標の一つである「既存SQLiteデータベースのそのまま利用」に直結する問題である。レガシー `System.Data.SQLite` と モダン `Microsoft.Data.Sqlite` / EF Core で日付のTEXTフォーマットが異なるにもかかわらず、具体的な互換性確保の方法（ValueConverter設定、データ移行スクリプト等）が示されていない。実装段階で日付の読み取りエラーや不整合が発生するリスクが高い。

2. **タスク総数の事実誤認**（重大度: 中）: 開発プランの冒頭で「39タスク」と記載しているが実際は「30タスク」であり、同一ドキュメント内のサマリー表と矛盾する。プロジェクト管理の基礎数値が誤っており、ドキュメントの信頼性を損なう。

## 次のアクション

修正すべき項目の優先順リスト:

1. **【最優先】** `architecture-design.md` セクション3.3 に日付フォーマット互換性の具体的戦略を追記する（ValueConverter の設計コードを含む）
2. **【最優先】** `development-plan.md` 行10 のタスク総数を「39タスク」→「30タスク」に修正する
3. **【推奨】** `CreateTodoDto` / `UpdateTodoDto` の `Priority` に `[Range(0, 2)]` バリデーションを追加する設計に修正
4. **【推奨】** API仕様に `createdAt` ソート時の方向固定動作を注記として追加
5. **【推奨】** 削除確認メッセージの統一/維持方針を明記
