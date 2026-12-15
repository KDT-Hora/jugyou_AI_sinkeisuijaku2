# 花札神経衰弱

花札48枚を畳に広げ、同じ月の2枚を揃えて集める神経衰弱です。集めた札で役ができると点が入ります。
1人（CPU 3段階）でも、1台の PC を使った2人対戦でも遊べます。

## 遊び方

1. 最初の画面で、CPU の強さか「対戦を始める」（2人対戦）を選ぶ。
2. 札を2枚めくる。同じ月なら獲得して、もう一度めくれる。違う月なら相手の番になる。
3. 48枚すべてを取り終えたら終了。役の合計点が高い方の勝ち。

操作はマウスだけです。役と点数は、画面の「役の一覧」で確認できます。

## 動かし方

必要なもの：Windows、Unity 6000.6.4f1

- **エディタで遊ぶ**：`HanafudaMemory/` を Unity で開き、`Assets/Scenes/Main.unity` を開いて再生する。
- **exe を作る**：Unity のメニュー「花札 → Windows 用にビルドする」を選ぶ。
  `HanafudaMemory/Builds/Windows/HanafudaMemory.exe` ができる。

## 開発

| 場所 | 内容 |
|---|---|
| `specs/001-hanafuda-memory/` | 仕様書、計画、タスク |
| `HanafudaMemory/Assets/Scripts/Core/` | 札、役、得点、手番、CPU（Unity に依存しない） |
| `HanafudaMemory/Assets/Scripts/View/` | 画面 |
| `HanafudaMemory/Assets/Tests/` | 自動テスト |
| `tools/art/` | 札の画像の変換と、畳などの画像の生成 |

Unity の操作には [akiojin/unity-cli](https://github.com/akiojin/unity-cli) を使います（`docs/unity-cli-setup.md`）。

## 素材の利用条件

札の絵柄は Louie Mantia さんと、すけじょさんの作品です（CC BY-SA 4.0）。
書体を含む詳細は `HanafudaMemory/Assets/ThirdParty/LICENSES.md` にあります。
