# unity-cli（akiojin 版）の導入と注意点

コーディング時の Unity エディタ操作に使う道具。ユーザーの指定（2026-12-15）。
配布元：https://github.com/akiojin/unity-cli

## 似た名前の道具との区別
- 使うもの：`unity-cli`（akiojin 版）。
- 別物：`unity`（`%LOCALAPPDATA%\Unity\bin\unity.exe`）と、Claude の `unity:unity-cli` スキル。代わりに使わない。

## 導入手順（README より。Unity プロジェクトを作った後に行う）
1. PowerShell で `irm https://raw.githubusercontent.com/akiojin/unity-cli/main/scripts/install.ps1 | iex` を実行し、シェルを開き直す。
2. Unity プロジェクトのルートで `unity-cli --output json setup --launch-editor` を実行する。`ok: true` なら接続済み。
3. `unity-cli lsp install`、続けて `unity-cli lsp doctor` を実行し、`binaryExists: true` を確認する。
4. `unity-cli system ping` で接続を確認する。失敗したら `unity-cli doctor --output json` の `diagnosis` に従う。

手順2は `Packages/manifest.json` に OpenUPM の登録と `com.akiojin.unity-cli-bridge` を追加する。
旧入力方式だけのプロジェクトでは `ProjectSettings.asset` の `activeInputHandler` も Both に変わる。

## Unity の版との対応
Unity 6000.6.4f1 と unity-cli 0.22.0 の組み合わせで、接続・テスト・撮影・入力の再現が動くことを確認した（2026-12-15）。

## つまずきと対処
- PlayMode テスト：`unity-cli test --mode playmode` は `UNAUTHORIZED` で失敗した。
  `unity-cli raw run_tests --json '{"testMode":"PlayMode"}'` で始め、`unity-cli raw get_test_status --json '{}'` で結果を見る。
- EditMode テスト：絞り込まないとブリッジ付属のテストも動く。付属のゲームパッドのテストは失敗することがあり、ゲームとは関係ない。
  `unity-cli test --mode editmode --filter Hanafuda.Tests` で自分のテストだけを動かす。
- 応答が無いとき：Unity に確認画面が出て止まっていることがある。エディタの画面を見る。
- TextMeshPro の必須素材（TMP Essential Resources）：取り込むと「Unofficial Unity source」の確認で止まるため、使っていない。
  文字は uGUI の `Text` で表示する。
- 画面の撮影：先に `UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1920,1080,"FHD")` を `unity-cli editor eval` で
  実行する。しないと、エディタの小さい表示を引き伸ばした画像になる。
