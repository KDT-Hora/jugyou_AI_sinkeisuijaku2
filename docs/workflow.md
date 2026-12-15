# Spec Kit ワークフロー詳細

## フェーズと成果物

| 順 | Skill | 必須 | 主な成果物 |
|---|---|---|---|
| 1 | `/speckit-constitution` | 最初に1回 | `.specify/memory/constitution.md` |
| 2 | `/speckit-specify` | ○ | `specs/NNN-<name>/spec.md` |
| 3 | `/speckit-clarify` | 任意 | spec.md に追記（曖昧な点の解消） |
| 4 | `/speckit-plan` | ○ | `plan.md`、`research.md`、`data-model.md`、`contracts/`、`quickstart.md` |
| 5 | `/speckit-tasks` | ○ | `tasks.md` |
| 6 | `/speckit-analyze` | 任意 | 読み取り専用。spec/plan/tasks の整合性レポート |
| 7 | `/speckit-checklist` | 任意 | `checklists/*.md` |
| 8 | `/speckit-implement` | ○ | コードの実装。tasks.md のチェックを更新 |
| 9 | `/speckit-converge` | 任意 | 未実装分を tasks.md に追記 |
| - | `/speckit-taskstoissues` | 任意 | tasks を GitHub Issues に変換 |

- feature 番号は連番（`init-options.json` の `feature_numbering: sequential`）。
- tasks.md の `[P]` は並列実行できるタスクを表す（ファイルが衝突しない）。

## 対象 feature ディレクトリの決まり方
`common.ps1` は次の優先順位で対象を決める。
1. 環境変数 `SPECIFY_FEATURE_DIRECTORY`（明示的な上書き）
2. `.specify/feature.json` の `feature_directory`（`/speckit-specify` 実行時に書き込まれる）
3. どちらもなければ `ERROR: Feature directory not found` になる

`feature.json` は各マシン固有の状態として扱い、git では管理しない（`.specify/.gitignore`）。作業対象の feature を切り替えるときは、このファイルを書き換えるか、環境変数を設定する。

## 前処理スクリプト
| スクリプト | 用途 |
|---|---|
| `create-new-feature.ps1` | specify で feature ディレクトリを作る |
| `setup-plan.ps1` | plan の前準備 |
| `setup-tasks.ps1` | tasks の前準備 |
| `check-prerequisites.ps1` | 各フェーズで前提ファイルが揃っているか確認 |
| `resolve-template.ps1` | テンプレートの解決 |

## /clear の運用（トークン節約）
- 区切りはフェーズ完了の直後（成果物が書き出された後）か、`tasks.md` のチェックが付いた直後にする。
- `/clear` の前に、ファイルに残っていない合意事項や設計判断を書き出す。
  - その feature 固有のもの → `spec.md` / `plan.md` に追記する。
  - 横断的なもの（複数 feature に効く判断、つまずきと解決策）→ `docs/` に1テーマ1ファイルで書く（書式は docs/docs-guide.md）。
- 再開時は、全部を読み直さず、`docs/` を Grep で検索して必要な箇所だけ読む。対象ファイルを指定して始める（例：「`specs/001-xxx/tasks.md` の続きから」）。

## トラブル：PowerShell スクリプトが実行できない
- 症状：`setup-plan.ps1` などが「署名されていない」で拒否され、plan/tasks が成果物なしで終わる（`LocalMachine` の実行ポリシーが `AllSigned` の環境）。
- 原因：Bash ツール経由の `powershell` はポリシーの影響を受ける。PowerShell ツール（Process=Bypass）経由なら動く。
- 対処：スクリプトは PowerShell ツールで実行する。`claude -p` で自動実行するときは `--allowedTools` に `PowerShell` を入れる（`Bash(powershell:*)` では動かない）。実行ポリシーそのものは変更しない。
