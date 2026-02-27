---
name: dotnet-build-fix-loop
description: dotnet build を実行し、ビルドエラーの分析・修正を成功するまで繰り返すワークフロー。.NETプロジェクトの実装やマイグレーション後のビルド修正で使用する。
---

# .NET ビルド・修正ループ

`dotnet build` を実行し、エラーを分析・修正してビルドが成功するまで繰り返す手順です。

## ループフロー

```
┌──────────────────────────────┐
│ 1. dotnet build を実行        │
└──────────┬───────────────────┘
           ▼
      ┌──────────┐
      │ 成功？    │─── Yes ──→ 完了
      └─────┬────┘
            │ No
            ▼
┌──────────────────────────────┐
│ 2. ビルドエラーを分析         │
│    - エラーコード確認          │
│    - エラーメッセージ分類      │
│    - 依存関係の確認           │
└──────────┬───────────────────┘
           ▼
┌──────────────────────────────┐
│ 3. エラーを修正               │
│    - 優先度順に対処           │
│    - 根本原因から修正         │
└──────────┬───────────────────┘
           ▼
      ┌──────────┐
      │ リトライ   │─── 上限超過 ──→ 失敗レポートを返す
      │ 回数確認   │
      └─────┬────┘
            │ 上限内
            ▼
        手順1に戻る
```

## ビルドコマンド

```bash
# 基本ビルド
dotnet build --no-restore

# 復元込みビルド
dotnet build

# 詳細出力
dotnet build --verbosity normal
```

## 最大リトライ回数

- デフォルト: **15回**
- 呼び出し元から指定がある場合はそちらに従う

## よくあるビルドエラーと対処パターン

### 1. 参照エラー

| エラー | 原因 | 対処 |
|--------|------|------|
| `CS0246: The type or namespace name 'X' could not be found` | using ディレクティブ不足、パッケージ未追加 | `using` 追加 or `dotnet add package` |
| `CS0234: The type or namespace name 'X' does not exist in the namespace 'Y'` | 名前空間の変更 | 正しい名前空間に修正 |
| `NU1101: Unable to find package` | パッケージ名の誤り or ソース未登録 | パッケージ名を確認、NuGet ソースを追加 |

### 2. 型エラー

| エラー | 原因 | 対処 |
|--------|------|------|
| `CS0029: Cannot implicitly convert type 'X' to 'Y'` | 型の不一致 | 明示的キャスト or ロジック修正 |
| `CS1503: Argument N: cannot convert from 'X' to 'Y'` | メソッド引数の型不一致 | 引数の型を修正 |
| `CS0266: Cannot implicitly convert type 'X' to 'Y'` | 暗黙変換不可 | 明示的キャスト追加 |

### 3. メンバーエラー

| エラー | 原因 | 対処 |
|--------|------|------|
| `CS0117: 'X' does not contain a definition for 'Y'` | メンバー名の誤り or API変更 | 正しいメンバー名に修正 |
| `CS1061: 'X' does not contain a definition for 'Y'` | メソッド/プロパティが存在しない | 実装追加 or 名前修正 |
| `CS0103: The name 'X' does not exist in the current context` | 変数未定義 | 宣言追加 or スコープ修正 |

### 4. .NET Framework → .NET 移行特有

| エラー | 原因 | 対処 |
|--------|------|------|
| `ConfigurationManager` 未定義 | System.Configuration 非参照 | `Microsoft.Extensions.Configuration` に移行 |
| `HttpContext.Current` 未定義 | ASP.NET Core では非サポート | DI 経由の `IHttpContextAccessor` に変更 |
| `System.Web` 未参照 | .NET Core に System.Web なし | 代替 API を使用 |

## エラー修正の優先順位

1. **NuGet パッケージ復元エラー** — 他のすべてに影響
2. **プロジェクト参照エラー** — 広範囲に影響
3. **名前空間・using エラー** — 1修正で複数エラー解消の可能性
4. **型・シグネチャエラー** — 個別修正
5. **警告（Warning）** — ビルドは通るが対応推奨

## ビルドスクリプト

ビルド実行と結果収集には `scripts/build-loop.ps1` を利用できます。

## 完了時の報告フォーマット

```
=== ビルド結果サマリー ===
- プロジェクト: {プロジェクトパス}
- 結果: 成功 / 失敗
- リトライ回数: {N}/{最大}
- エラー数: {N} → 0
- 警告数: {N}
```
