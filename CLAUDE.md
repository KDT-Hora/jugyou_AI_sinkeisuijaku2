# AI_sinkeisuijaku2

## Spec-Driven Development
- Spec Kit のフェーズ順（constitution → specify → clarify → plan → tasks → analyze → implement）で進める。各フェーズは `/speckit-*` で実行する。
- `.specify/memory/constitution.md` に `[PLACEHOLDER]` が残っていたら、計画や実装の前に `/speckit-constitution` を提案する。
- スクリプトは PowerShell 版のみ。
- 区切りで `/clear` してよい。その前に、ファイルに残っていない合意事項を書き出す。再開は `docs/` を Grep で検索して必要分だけ読む（docs/workflow.md の「/clear の運用」）。
- 小さな修正は Spec Kit のフル工程にせず直接依頼する。`clarify` `checklist` `analyze` は必要なときだけ使う。
- 制作物の内容はユーザーと合意して決める。docs と CLAUDE.md の整理は確認せずに行い、報告で一言伝える。

## 参照資料（該当する作業のときだけ読む）
- docs/workflow.md — フェーズごとの入力と成果物、`/clear` の運用。フェーズの実行やトラブル調査のとき
- docs/docs-guide.md — docs/ の追加・更新ルール。docs/ に書き足すとき
- docs/unity-cli-setup.md — akiojin 版 unity-cli の導入手順と、似た名前の道具との区別。Unity エディタを操作するとき、接続できないとき
