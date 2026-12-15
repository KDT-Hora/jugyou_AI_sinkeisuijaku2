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
README の Windows での確認済みの版は 6000.3.28f1、6000.6.8f1 など。このプロジェクトの 6000.6.4f1 そのものは記載がない。
