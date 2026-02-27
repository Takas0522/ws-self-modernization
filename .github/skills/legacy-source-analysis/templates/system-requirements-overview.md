# システム要件概要

## システム概要
- **アプリケーション名**: [名前]
- **技術スタック**: [フレームワーク、言語、バージョン]
- **アプリケーションタイプ**: [Web Forms / MVC / API 等]

## アーキテクチャ概要

```mermaid
graph TD
    subgraph Presentation [プレゼンテーション層]
    end
    subgraph Business [ビジネスロジック層]
    end
    subgraph Data [データアクセス層]
    end
    subgraph Database [データベース]
    end
    Presentation --> Business
    Business --> Data
    Data --> Database
```

## 技術スタック一覧

| カテゴリ | 技術 | バージョン |
|----------|------|-----------|
| フレームワーク | | |
| 言語 | | |
| データベース | | |
| ORM / データアクセス | | |

## 依存関係一覧

| パッケージ名 | バージョン | 用途 |
|-------------|-----------|------|
