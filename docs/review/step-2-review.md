# ステップ 2 レビューレポート

## レビュー概要
- **レビュー対象**: テストシナリオ作成（test-scenarios-index.md, test-scenarios-model.md, test-scenarios-data.md, test-scenarios-business.md, test-scenarios-database.md）
- **レビュー日時**: 2025-01-20
- **判定結果**: 【合格】
- **リビジョン**: 初回

## 評価サマリー

| 観点 | 評価 | 重大度 |
|------|------|--------|
| 要件カバレッジ（UC-01〜UC-08） | ✅ 合格 | - |
| 要件カバレッジ（BR-01〜BR-16） | ✅ 合格 | - |
| TodoRepository 全6メソッドのカバレッジ | ✅ 合格 | - |
| 境界値・エッジケーステスト | ✅ 合格（一部改善推奨） | 低〜中 |
| 異常系テスト | ✅ 合格（一部改善推奨） | 低 |
| フィルタ・ソートの組み合わせテスト | ✅ 合格 | - |
| テストシナリオの具体性・実装可能性 | ✅ 合格（一部改善推奨） | 低〜中 |
| ドキュメント内の数値整合性 | ❌ 不正確（重大ではない） | 低 |
| テスト間の独立性 | ✅ 合格 | - |

---

## 検出事項

### 🔴 重大（不合格要因）

**該当なし**

全体として、テストシナリオは要件ドキュメントとソースコードに対して高い網羅性と正確性を持ち、実装可能な品質に達している。

---

### 🟡 注意（改善推奨）

#### 1. **テスト優先度カウントの数値不整合**
- **問題**: `test-scenarios-index.md` 256行目の優先度サマリーが「高:43件 / 中:28件 / 低:6件」と記載されているが、各テストシナリオファイルの個別優先度を集計すると **高:47件 / 中:27件 / 低:3件** となる。
- **箇所**: `docs/test-scenarios-index.md` 243〜256行目
- **検証詳細**:
  - モデル層: 高:6, 中:4, 低:0 → 計10件 ✅
  - データアクセス層: 高:28, 中:10, 低:0 → 計38件 ✅
  - ビジネスロジック: 高:6, 中:10, 低:3 → 計19件 ✅
  - データベース初期化: 高:7, 中:3, 低:0 → 計10件 ✅
  - **実際の合計**: 高:47, 中:27, 低:3 → 総数77件は正しい
- **改善案**: 各テストシナリオファイルの優先度を基に、インデックスの優先度サマリー表（テスト優先度サマリー）と pie チャートの数値を正しい値に修正する。

#### 2. **テストカバレッジマトリクスの分類重複**
- **問題**: TodoRepository メソッド vs テストシナリオのマトリクス（230〜239行目）で、TS-046 が GetAll の「正常系」列（TS-042〜TS-047 の範囲内として）と「境界値」列の両方に記載されている。テスト分類サマリー（270〜276行目）の正常系/異常系/境界値の内訳も実数と合致しない可能性がある。
- **箇所**: `docs/test-scenarios-index.md` 233行目、275行目
- **改善案**: TS-046 はソートフィールド指定時にソート方向が無視されるという「境界値」テストとして一意に分類し、正常系列からは除外する。テスト分類サマリーの数値も再集計する。

#### 3. **未認識フィルタ値に対するエッジケーステストの欠如**
- **問題**: `TodoRepository.GetAll` は `filter` パラメータに不正な値（例: `"xyz"`）を渡された場合、`!string.IsNullOrEmpty(filter)` が `true` だが switch 文のどのケースにも一致せず、WHERE 句が追加されない（= 全件返却）。この暗黙の挙動を検証するテストシナリオが存在しない。
- **箇所**: `src/TodoApp/Data/TodoRepository.cs` 27〜47行目（switch 文に default ケースでの WHERE 句追加がない）
- **ソースコード参照**:
  ```csharp
  if (!string.IsNullOrEmpty(filter))
  {
      switch (filter.ToLower())
      {
          case "completed": ... break;
          case "incomplete": ... break;
          case "low": ... break;
          case "medium": ... break;
          case "high": ... break;
          // default ケースなし → WHERE句なしで全件返却
      }
  }
  ```
- **改善案**: TS-041 の後に「フィルタ - 不明な値（全件返却）」テストを追加する。例: `repository.GetAll(filter: "unknown")` → 全件が返却されること。なお、実際の UI では DropDownList の固定値しか渡されないため優先度「低」で良い。

#### 4. **DueDate が NULL のレコードを含むソートの境界値テスト欠如**
- **問題**: DueDate ソートテスト（TS-044, TS-045）は全レコードに DueDate が設定されている前提だが、実際のアプリケーションでは DueDate が null のタスクが混在する。SQLite では NULL 値のソート順序が ASC/DESC で異なる（ASC: NULL が先頭、DESC: NULL が末尾）。この境界条件のテストがない。
- **箇所**: `docs/test-scenarios-data.md` TS-044, TS-045
- **改善案**: TS-044 または TS-045 の派生として「DueDate が null のレコードを含む duedate ソート」テストを追加する。テストデータに DueDate=null のタスクを1件含め、ソート結果内での位置を検証する。

#### 5. **TS-055 のユニットテスト実装可能性の懸念**
- **問題**: TS-055（タイトル必須バリデーション）は「`Page.IsValid` が `false` になることを確認する」と記述しているが、`RequiredFieldValidator` は ASP.NET Web Forms のサーバーコントロールであり、純粋なユニットテストでは ASP.NET ランタイムなしに `Page.IsValid` を検証できない。テスト手順にユニットテストとしての実装方法が明記されていない。
- **箇所**: `docs/test-scenarios-business.md` TS-055（166〜172行目）
- **ソースコード参照**: `src/TodoApp/Edit.aspx.cs` 55〜56行目
  ```csharp
  if (!Page.IsValid)
      return;
  ```
- **改善案**: テスト手順を以下のいずれかに具体化する:
  1. `btnSave_Click` メソッドの `Page.IsValid == false` 時に Add/Update が呼ばれないことをモック経由で検証する
  2. `TodoRepository.Add` に Title=null/空文字列 のタスクを追加し、データベースレベルの NOT NULL 制約でエラーになることを検証する
  3. このテストを UI テスト対象に移す（テスト対象外のセクションに記載）

#### 6. **Description の空文字列 vs null のテストケース欠如**
- **問題**: 実際の UI フロー（Edit.aspx.cs btnSave_Click）では `txtDescription.Text.Trim()` が空入力時に `""` （空文字列）を返す（null ではない）。`TodoRepository.Add` の NULL 処理 `(object)item.Description ?? DBNull.Value` は null のみ `DBNull.Value` に変換し、空文字列はそのまま `""` として格納する。しかし TS-012 は `Description=null` のケースのみテストし、`Description=""` （空文字列）のケースが欠如している。
- **箇所**: `docs/test-scenarios-data.md` TS-012 / `docs/test-scenarios-business.md` TS-062
- **ソースコード参照**:
  - `src/TodoApp/Edit.aspx.cs` 62行目: `Description = txtDescription.Text.Trim()` → 空入力時 `""`
  - `src/TodoApp/Data/TodoRepository.cs` 121行目: `(object)item.Description ?? DBNull.Value` → `""` は DBNull にならない
  - `src/TodoApp/Detail.aspx.cs` 38行目: `string.IsNullOrEmpty(item.Description) ? "-" : ...` → `""` でも `"-"` 表示
- **改善案**: TS-012 の派生として「Description が空文字列の場合」のテストケースを追加し、DB 格納時の挙動（空文字列がそのまま格納される）と読み取り・表示時の挙動（`"-"` で表示される）を検証する。

#### 7. **テストシナリオ間の重複（データアクセス層 vs ビジネスロジック）**
- **問題**: 以下のテストペアは本質的に同じ検証内容である:
  - TS-022（Update - CreatedAt 非更新）≒ TS-065（編集時 CreatedAt 不変）
  - TS-023（Update - IsCompleted 非更新）≒ TS-066（編集時 IsCompleted 不変）
  
  どちらもリポジトリレベルで同じ SQL（`UPDATE TodoItems SET Title=@Title, Description=@Description, DueDate=@DueDate, Priority=@Priority WHERE Id=@Id`）の動作を検証しており、テスト手順も実質的に同一。
- **箇所**: `docs/test-scenarios-data.md` TS-022, TS-023 / `docs/test-scenarios-business.md` TS-065, TS-066
- **改善案**: 重複自体は品質に悪影響を与えないが、実装時の効率を考慮し、以下のいずれかを推奨:
  1. ビジネスロジック側（TS-065, TS-066）をデータアクセス層テスト（TS-022, TS-023）への参照に変更する
  2. ビジネスロジック側は Edit.aspx.cs の保存ロジック全体の統合テストとして差別化する（フォーム入力 → TodoItem 構築 → Update → 検証）

#### 8. **TS-061/TS-063 のテスト対象画面の明確化不足**
- **問題**: TS-061 は「一覧画面」と「詳細画面」の完了状態表示テキストを検証するが、テスト手順は一つのテストケースにまとめられている。実際にはソースが異なる:
  - 一覧画面: `Default.aspx` 61行目のインラインコード `(bool)Eval("IsCompleted") ? "✔ 完了" : "未完了"` 
  - 詳細画面: `Detail.aspx.cs` 62行目の `item.IsCompleted ? "完了" : "未完了"`
  
  同様に TS-063 は「一覧・詳細画面で」と記述しているが、テスト手順は詳細画面のロジック（`yyyy/MM/dd HH:mm`）のみ。一覧画面の DueDate 表示フォーマットは `yyyy/MM/dd`（時分なし）で異なる。
- **箇所**: `docs/test-scenarios-business.md` TS-061（250〜262行目）, TS-063（279〜289行目）
- **ソースコード参照**:
  - `src/TodoApp/Default.aspx` 57行目: `((DateTime)Eval("DueDate")).ToString("yyyy/MM/dd")` — 時分なし
  - `src/TodoApp/Detail.aspx.cs` 40行目: `item.DueDate.Value.ToString("yyyy/MM/dd HH:mm")` — 時分あり
- **改善案**: TS-061 を画面別に分割するか、テスト手順内で各画面のソースコード参照を明記する。TS-063 についても一覧画面での DueDate フォーマット（`yyyy/MM/dd`）と詳細画面でのフォーマット（`yyyy/MM/dd HH:mm`）の違いを明記する。

---

### 🟢 良好点

1. **要件カバレッジの網羅性**: ユースケース UC-01〜UC-08、ビジネスルール BR-01〜BR-16 の全要件に対して、テストシナリオの対応が漏れなくマッピングされている。BR-10（削除確認ダイアログ）を UI テスト対象外とした判断も適切。

2. **TodoRepository 全6メソッドの十分なカバレッジ**: GetAll(19件), GetById(3件), Add(4件), Update(6件), Delete(3件), ToggleComplete(4件) と、各メソッドに正常系・異常系・境界値のテストが体系的に設計されている。

3. **フィルタ・ソートテストの充実**: 5種類のフィルタ値（completed, incomplete, low, medium, high）+ null/空文字列、3種類のソートフィールド × 2方向のテストが網羅されている。BindData のメモリフィルタ（ステータス+優先度の同時適用）もカバーされている（TS-050, TS-051）。

4. **テストシナリオの具体性**: 各シナリオに「前提条件」「テスト手順（番号付きステップ）」「期待結果」「優先度」「対象要件」が明確に記載されており、テスト実装者が迷わない品質。入力値（例: "テストタスク"、Priority=High）や期待値（例: `Count == 0`、`null`）が具体的。

5. **テストデータフローの可視化**: Mermaid 図でフィルタテストのデータフローやソート結果、データベース初期化シーケンスが可視化されており、テストの全体像が把握しやすい。

6. **テスト独立性の確保**: 各テストが「空のデータベースが初期化済み」を前提条件とし、テスト間のデータ干渉を防ぐ設計になっている。テスト実行環境の前提（SQLite インメモリ、テストごとの DB 初期化）も明記。

7. **シードデータテストの的確さ**: DatabaseHelper のシードデータ投入ロジックについて、投入条件（COUNT チェック）、冪等性（2回実行）、既存データ時のスキップが体系的にテストされている（TS-071〜TS-076）。ソースコード（DatabaseHelper.cs 38〜44行目）の SeedData ロジックと整合している。

8. **ソースコードとの正確な照合**: Update SQL が `CreatedAt` と `IsCompleted` を含まないこと（TodoRepository.cs 136〜138行目）が TS-022, TS-023 で正しく反映されている。ToggleComplete の SQL（CASE WHEN 式）もソースコード（TodoRepository.cs 170行目）と正確に一致。

---

## 合否判定理由

🔴 重大事項が **0件** であるため、**合格** と判定する。

テストシナリオは全体として、要件ドキュメント（8つのユースケース、16のビジネスルール）とソースコード（TodoItem.cs, DatabaseHelper.cs, TodoRepository.cs）に対して高い網羅性と正確性を持っている。77件のテストシナリオは4カテゴリに適切に分類され、正常系・異常系・境界値のバランスも良好である。

🟡 注意事項8件はいずれも改善推奨レベルであり、テストシナリオの実装や品質を阻害するものではない。特に項目1（優先度カウントの数値不整合）と項目3（未認識フィルタのエッジケース）は修正コストが低いため、可能であれば対応を推奨する。

---

## 次のアクション

- ✅ **次ステップ（ステップ3: レガシーテスト実装）へ進行可能**
- 以下の改善を推奨（優先度順）:
  1. **[低コスト]** インデックスの優先度サマリー数値を正しい値（高:47, 中:27, 低:3）に修正
  2. **[低コスト]** TS-046 のマトリクス分類重複を解消
  3. **[中コスト]** 未認識フィルタ値のエッジケーステスト追加（TS-041.5 相当）
  4. **[中コスト]** DueDate NULL を含むソートの境界値テスト追加
  5. **[中コスト]** Description 空文字列テストケースの追加
  6. **[低コスト]** TS-055 のテスト手順をユニットテスト実装可能な形に具体化
  7. **[低コスト]** TS-061, TS-063 の画面別フォーマット差異を明記
  8. **[低コスト]** TS-022/TS-065, TS-023/TS-066 の重複に関する方針決定
