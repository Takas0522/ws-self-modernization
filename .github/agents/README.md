# アプリケーションモダナイゼーション エージェント群

レガシー ASP.NET Web Forms (.NET Framework 4.8) アプリケーションを、指定されたモダン技術スタックに自動移行するためのオーケストレーター＋サブエージェント群です。

## クイックスタート

1. VS Code のチャットでエージェントドロップダウンから **Modernize** を選択
2. ターゲット技術スタックを指定して実行

```
ASP.NET Core MVC (.NET 9) でモダナイゼーションを実行してください
```

## 全体フロー

```mermaid
flowchart TD
    Start([🚀 ユーザーがターゲット技術スタックを指定]) --> S1

    subgraph Step1 [ステップ 1: ソース解析]
        S1[SourceAnalyzer<br/>ソースコード解析・要件ドキュメント生成]
        S1 --> R1{CriticalReviewer<br/>レビュー}
        R1 -->|合格| S2
        R1 -->|不合格| S1fix1[SourceAnalyzer<br/>修正 1回目]
        S1fix1 --> R1r1{CriticalReviewer<br/>再レビュー}
        R1r1 -->|合格| S2
        R1r1 -->|不合格| S1fix2[SourceAnalyzer<br/>修正 2回目]
        S1fix2 --> R1r2{CriticalReviewer<br/>最終レビュー}
        R1r2 -->|合格| S2
        R1r2 -->|不合格| Escalate1[/ユーザー判断/]
        Escalate1 --> S2
    end

    subgraph Step2 [ステップ 2: テストシナリオ作成]
        S2[TestScenarioWriter<br/>ユニットテストシナリオ作成]
        S2 --> R2{CriticalReviewer<br/>レビュー}
        R2 -->|合格| S3
        R2 -->|不合格| S2fix[修正ループ<br/>最大2回]
        S2fix --> S3
    end

    subgraph Step3 [ステップ 3: レガシーテスト実装]
        S3[LegacyTestRunner<br/>テスト実装・全件成功まで実行]
        S3 --> R3{CriticalReviewer<br/>レビュー}
        R3 -->|合格| S4
        R3 -->|不合格| S3fix[修正ループ<br/>最大2回]
        S3fix --> S4
    end

    subgraph Step4 [ステップ 4: モダナイゼーション計画]
        S4[ModernizationPlanner<br/>変更内容・開発プラン構築]
        S4 --> R4{CriticalReviewer<br/>レビュー}
        R4 -->|合格| S5
        R4 -->|不合格| S4fix[修正ループ<br/>最大2回]
        S4fix --> S5
    end

    subgraph Step5 [ステップ 5: アセスメント]
        S5[Assessment<br/>リスク評価・問題検出]
        S5 --> R5{CriticalReviewer<br/>レビュー}
        R5 -->|合格| S5check{重大リスク?}
        R5 -->|不合格| S5fix[修正ループ<br/>最大2回]
        S5fix --> S5check
        S5check -->|なし| S6
        S5check -->|あり| S5user[/ユーザー確認/]
        S5user -->|続行| S6
    end

    subgraph Step6 [ステップ 6: ソース退避・モダン実装]
        S6[CodeMigrator<br/>src/ → legacy-src/ 退避<br/>モダン実装・ビルド成功まで]
        S6 --> R6{CriticalReviewer<br/>レビュー}
        R6 -->|合格| S7
        R6 -->|不合格| S6fix[修正ループ<br/>最大2回]
        S6fix --> S7
    end

    subgraph Step7 [ステップ 7: モダンテスト構築]
        S7[ModernTestBuilder<br/>テスト構築・全件成功まで実行]
        S7 --> R7{CriticalReviewer<br/>レビュー}
        R7 -->|合格| S8
        R7 -->|不合格| S7fix[修正ループ<br/>最大2回]
        S7fix --> S8
    end

    subgraph Step8 [ステップ 8: レポート作成]
        S8[ModernizationReporter<br/>包括的レポート作成]
        S8 --> R8{CriticalReviewer<br/>レビュー}
        R8 -->|合格| S9
        R8 -->|不合格| S8fix[修正ループ<br/>最大2回]
        S8fix --> S9
    end

    subgraph Step9 [ステップ 9: 環境起動]
        S9[EnvironmentLauncher<br/>レガシー・モダン両環境起動]
    end

    S9 --> End([✅ ユーザーが動作確認])
```

## レビューサイクル詳細

各ステップ（1〜8）で以下のレビューループが適用されます。

```mermaid
flowchart LR
    Worker[ワーカー<br/>サブエージェント実行] --> Review{CriticalReviewer<br/>批判的レビュー}
    Review -->|✅ 合格| Next[次のステップへ]
    Review -->|❌ 不合格| Fix1[レビュー指摘を参照し<br/>ワーカー再実行]
    Fix1 --> Review2{CriticalReviewer<br/>再レビュー r1}
    Review2 -->|✅ 合格| Next
    Review2 -->|❌ 不合格| Fix2[レビュー指摘を参照し<br/>ワーカー再実行]
    Fix2 --> Review3{CriticalReviewer<br/>最終レビュー r2}
    Review3 -->|✅ 合格| Next
    Review3 -->|❌ 不合格| Escalate[/ユーザーに報告<br/>判断を仰ぐ/]
```

## エージェント構成

```mermaid
graph TD
    subgraph Orchestrator
        M[Modernize<br/>オーケストレーター]
    end

    subgraph Workers [ワーカーエージェント]
        SA[SourceAnalyzer]
        TSW[TestScenarioWriter]
        LTR[LegacyTestRunner]
        MP[ModernizationPlanner]
        AS[Assessment]
        CM[CodeMigrator]
        MTB[ModernTestBuilder]
        MR[ModernizationReporter]
        EL[EnvironmentLauncher]
    end

    subgraph Reviewer [レビューエージェント]
        CR[CriticalReviewer]
    end

    M --> SA
    M --> TSW
    M --> LTR
    M --> MP
    M --> AS
    M --> CM
    M --> MTB
    M --> MR
    M --> EL
    M --> CR

    CR -.->|レビュー| SA
    CR -.->|レビュー| TSW
    CR -.->|レビュー| LTR
    CR -.->|レビュー| MP
    CR -.->|レビュー| AS
    CR -.->|レビュー| CM
    CR -.->|レビュー| MTB
    CR -.->|レビュー| MR
```

## エージェント一覧

| エージェント | ファイル | ツール | 役割 |
|---|---|---|---|
| **Modernize** | `modernize.agent.md` | agent, read, search, edit, run, fetch | 全9ステップの統括オーケストレーター |
| **SourceAnalyzer** | `source-analyzer.agent.md` | read, search, edit | ソースコード解析→要件ドキュメント生成 |
| **TestScenarioWriter** | `test-scenario-writer.agent.md` | read, search, edit | 要件からテストシナリオ作成 |
| **LegacyTestRunner** | `legacy-test-runner.agent.md` | read, search, edit, run | レガシーコードのテスト実装・実行 |
| **ModernizationPlanner** | `modernization-planner.agent.md` | read, search, edit, fetch | 移行計画・開発プラン策定 |
| **Assessment** | `assessment.agent.md` | read, search, edit, fetch | リスク評価・アセスメント |
| **CodeMigrator** | `code-migrator.agent.md` | read, search, edit, run | ソース退避＋モダン実装 |
| **ModernTestBuilder** | `modern-test-builder.agent.md` | read, search, edit, run | モダンコードのテスト構築・実行 |
| **ModernizationReporter** | `modernization-reporter.agent.md` | read, search, edit | 包括的レポート作成 |
| **EnvironmentLauncher** | `environment-launcher.agent.md` | read, search, run | 両環境の起動 |
| **CriticalReviewer** | `critical-reviewer.agent.md` | read, search, edit | 批判的レビュー・合否判定 |

## Skill 一覧

エージェント横断で再利用される手順・テンプレート・スクリプトを `.github/skills/` に格納しています。
Copilot はプロンプトに応じて自動的に関連する Skill を読み込みます。

| Skill | ディレクトリ | 利用エージェント | 概要 |
|---|---|---|---|
| **critical-review-cycle** | `critical-review-cycle/` | CriticalReviewer, Modernize | レビューサイクルのフロー、合否判定基準、レポートテンプレート、ステップ別レビュー観点 |
| **dotnet-test-fix-loop** | `dotnet-test-fix-loop/` | LegacyTestRunner, ModernTestBuilder | テスト実行→失敗分析→修正の反復ループ手順＋ヘルパースクリプト |
| **dotnet-build-fix-loop** | `dotnet-build-fix-loop/` | CodeMigrator | ビルド→エラー分析→修正の反復ループ手順＋よくあるエラー対処パターン |
| **legacy-source-analysis** | `legacy-source-analysis/` | SourceAnalyzer | レガシーコード解析戦略、要件ドキュメントテンプレート群 |
| **modernization-risk-assessment** | `modernization-risk-assessment/` | Assessment | 5観点リスク評価フレームワーク、判定基準、レポートテンプレート |
| **modernization-report-generation** | `modernization-report-generation/` | ModernizationReporter | 9セクション構成の包括レポートテンプレート、データ収集手順 |

## 成果物ディレクトリ構成

```
docs/
├── init.md                              # 初期仕様
├── requirements-index.md                # 要件ドキュメント一覧
├── system-requirements-overview.md      # システム概要
├── system-requirements-data.md          # データモデル定義
├── system-requirements-ui.md            # 画面仕様
├── system-requirements-api.md           # API仕様
├── business-requirements-features.md    # 機能要件
├── business-requirements-ui-ux.md       # UI/UX要件
├── business-requirements-data-lifecycle.md  # データライフサイクル
├── test-scenarios-index.md              # テストシナリオ一覧
├── test-scenarios-model.md              # モデル層テスト
├── test-scenarios-data.md               # データアクセス層テスト
├── test-scenarios-business.md           # ビジネスロジックテスト
├── test-scenarios-database.md           # DB初期化テスト
├── modern/
│   ├── architecture-design.md           # アーキテクチャ設計書
│   ├── migration-mapping.md             # マッピングドキュメント
│   ├── development-plan.md              # 開発プラン
│   ├── technical-changes.md             # 技術的変更点
│   ├── assessment-report.md             # アセスメントレポート
│   └── modernization-report.md          # モダナイゼーションレポート
└── review/
    ├── step-1-review.md                 # ステップ1 レビュー（初回）
    ├── step-1-review-r1.md              # ステップ1 レビュー（修正1回目）
    ├── step-1-review-r2.md              # ステップ1 レビュー（修正2回目）
    ├── step-2-review.md
    ├── ...
    └── step-8-review.md

legacy-src/                              # 退避されたレガシーソース
├── TodoApp.sln                          # レガシーソリューション
└── TodoApp/                             # レガシープロジェクト
src/                                     # モダナイズされた新ソース
├── TodoApp.sln                          # モダンソリューション
└── TodoApp/                             # モダンプロジェクト
tests/                                   # テストプロジェクト
```

## レビュー合否基準

| 判定 | 条件 |
|------|------|
| ✅ **合格** | 🔴 重大事項が **0件** |
| ❌ **不合格** | 🔴 重大事項が **1件以上** |

- 🟡 注意事項のみの場合は合格（レポートに記録）
- 修正は最大 **2回** まで。超過時はユーザー判断

## レビュー観点（ステップ別）

| ステップ | 主なレビュー観点 |
|----------|-----------------|
| 1. ソース解析 | 網羅性、正確性（ソース照合）、具体性、一貫性 |
| 2. テストシナリオ | 要件カバレッジ、境界値、異常系、テスト独立性 |
| 3. レガシーテスト | シナリオ準拠、AAA パターン、アサーション品質 |
| 4. 移行計画 | 機能パリティ、マッピング完全性、技術的妥当性 |
| 5. アセスメント | リスク見落とし、過小評価、対策の具体性 |
| 6. モダン実装 | 機能完全実装、コード品質、セキュリティ、ビルド成功 |
| 7. モダンテスト | モダンパターン適合、カバレッジ、統合テスト |
| 8. レポート | 数値の正確性、網羅性、客観性、図表の正確性 |
