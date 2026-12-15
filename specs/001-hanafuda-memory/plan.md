# Implementation Plan: 花札神経衰弱

**Branch**: `main`（feature: `001-hanafuda-memory`） | **Date**: 2026-12-15 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-hanafuda-memory/spec.md`

**規模**: compact（ユーザーストーリー3つ、配布物1つ、未解決の点なし）。調査結果、データ、画面の取り決め、
確認手順はすべてこのファイルに書く。

## Summary

花札48枚の神経衰弱を Unity で作る。札・役・得点・手番・CPU のルールは Unity に依存しない C# の
まとまり（`Hanafuda.Core`）にし、画面（`Hanafuda.View`）はその結果を表示するだけにする。

## Technical Context

**Language/Version**: C#（Unity 6000.6.4f1）

**Primary Dependencies**: uGUI、Input System、Unity Test Framework、
`com.akiojin.unity-cli-bridge`（開発時のみ）

**Storage**: なし（途中保存と戦績は範囲外）

**Testing**: Unity Test Framework。ルールは EditMode、画面は PlayMode。`unity-cli` から実行する

**Target Platform**: Windows PC（x64）、横長 1280×720 以上

**Project Type**: デスクトップゲーム（Unity プロジェクト1つ）

**Performance Goals**: 60fps、クリックから0.1秒以内にめくる動きを開始

**Constraints**: ネット接続なしで動く。マウスだけで操作できる

**Scale/Scope**: シーン1つ、画面3つ（最初の画面・対戦・結果）、重ねて出す一覧1つ（役の一覧）

## Constitution Check

| 原則 | 判定 | 対応 |
|---|---|---|
| I. 仕様を先に決める | ✅ | spec.md は合意済み（2026-12-15） |
| II. ルールと画面を分ける | ✅ | `Hanafuda.Core` は `noEngineReferences: true`。UnityEngine を参照するとコンパイルエラーになる |
| III. 役と得点は自動テスト必須 | ✅ | 12の役それぞれに成立・不成立のテスト。手番と終了判定もテストする |
| IV. 和風の見た目 | ✅ | 配色と部品を `WaTheme` に集約。標準の見た目の部品は使わない |
| V. 素材の記録 | ✅ | `Assets/ThirdParty/LICENSES.md` に記録し、ゲーム内にも作者名を表示 |
| 技術上の制約 | ✅ | Unity 6000.6.4f1、`unity-cli` 0.22.0 を使用 |

設計後の再確認：違反なし。

## 決定事項

| 決定 | 理由 | 採用しなかった案 |
|---|---|---|
| 札の絵柄は Wikimedia Commons の「Hanafuda … Alt.svg」48枚（Louie Mantia、すけじょ、CC BY-SA 4.0） | 48枚が同じ画風で揃う。ユーザーが選択（2026-12-15） | 赤茶の枠の版：配布元の回数制限で取得に時間がかかる |
| SVG を PNG（512×839）に変換して取り込む | 追加パッケージが不要で、表示が安定する | Unity で SVG を直接読む |
| 札の裏面、畳、和紙、木の画像は自作（スクリプトで生成） | 権利の心配がなく、配色を統一できる | 写真素材 |
| 書体は Yuji Syuku（見出し）と Shippori Mincho（本文）。どちらも SIL OFL 1.1 | 筆文字と明朝で和風になり、埋め込みと再配布ができる | Windows 付属の書体：再配布できない |
| 画面はすべて uGUI。札も UI の画像として扱う | 札の移動と傾き、文字、ボタンを1つの仕組みで扱える | UI Toolkit、スプライトと物理判定 |
| 文字は uGUI の Text で表示する | TextMeshPro は追加素材の取り込み時に Unity の信頼確認で止まる。Text なら追加素材なしで同じ書体を使える | TextMeshPro |
| 画面部品は C# から組み立てる | 差分を確認しやすく、テストから同じ画面を作れる | 手作業で配置したシーン |

## データ

| 名前 | 項目 | 決まり |
|---|---|---|
| `Card` | `Id`(0〜47)、`Month`(1〜12)、`Kind`(光/タネ/短冊/カス)、`Name`、`Trait` | 48枚固定。光5・タネ9・短冊10・カス24、各月4枚 |
| `CardTrait` | 鶴、幕、月、小野道風、鳳凰、盃、猪、鹿、蝶、赤短、青短、なし | 役の判定に使う印 |
| `YakuResult` | 役の種類、点 | 光の役は最も高い1つだけ |
| `PlayerState` | 獲得札、成立した役、合計点 | 合計点＝成立した役の点の合計 |
| `Match` | 場（位置→札）、手番、段階、2人の `PlayerState` | 乱数の種を渡すと同じ並びを再現できる |
| `CpuPlayer` | 強さ、記憶（位置→札） | 表になった札だけを `Observe` で受け取る |

**`Match` の段階**：`1枚目待ち` →（めくる）→ `2枚目待ち` →（めくる）→ `判定待ち` →（`Resolve`）→
`1枚目待ち`（獲得なら同じ手番、外れなら交代）または `終了`（残り0枚）。
`判定待ち` と `終了` の間、`Flip` は `false` を返し、何も変えない。

**CPU の判断**：

| 強さ | 表になった札を覚える割合 | 組の選び方 |
|---|---|---|
| 弱 | 20% | 最初に見つけた組 |
| 中 | 50% | 最初に見つけた組 |
| 強 | 90% | 獲得後の自分の得点と、役への近さが最も高い組 |

覚えている組があればそれを取る。なければ覚えていない札を1枚めくり、同じ月の札を覚えていれば
それをめくる。なければ別の覚えていない札をめくる。割合は SC-005 のテスト結果で調整してよい。

## 画面の取り決め（基準 1920×1080）

| 場所 | 内容 |
|---|---|
| 中央 | 畳。12列×4行を基準に、位置と傾き（±5度まで）を少しずらして48枚を並べる。重なりなし |
| 上の帯・下の帯 | 各プレイヤーの名前、合計点、獲得札（光・タネ・短冊・カスに分ける）、手番の印 |
| 右の木札 | 両者の成立した役と点、「役の一覧」「やめる」ボタン |
| 重ねて出すもの | 役の成立の知らせ、役の一覧、やめる確認、結果 |

2人対戦では下が「一の席」、上が「二の席」。CPU 対戦では下が「あなた」、上が「CPU（強さ）」。
画面比が違うときは、全体が収まるように拡大・縮小する。

## Project Structure

### Documentation (this feature)

```text
specs/001-hanafuda-memory/
├── spec.md
├── plan.md
├── tasks.md
└── checklists/requirements.md
```

### Source Code (repository root)

```text
HanafudaMemory/                     # Unity プロジェクト
├── Assets/
│   ├── Scripts/
│   │   ├── Core/                   # Hanafuda.Core（UnityEngine 参照なし）
│   │   └── View/                   # Hanafuda.View
│   ├── Editor/                     # 取り込み設定、シーン作成、ビルド
│   ├── Resources/Cards, Textures, Fonts
│   ├── Scenes/Main.unity
│   ├── Tests/EditMode, PlayMode
│   └── ThirdParty/LICENSES.md
├── Packages/
└── ProjectSettings/
tools/art/                          # 札の PNG 変換と、畳などの画像生成
```

**Structure Decision**: Unity プロジェクトは1つ。ルールと画面はアセンブリ定義で分ける。

## 確認手順

| 確認 | 期待する結果 | 対応 |
|---|---|---|
| EditMode テストをすべて実行 | 全件成功 | SC-003、SC-005 |
| PlayMode テストをすべて実行 | 対戦が最後まで進み、結果が表示される | US1、US2 |
| 1920×1080 と 1280×720 で画面を撮影 | 48枚と得点が隠れず、切れない | SC-006 |
| ビルドした exe を起動し、CPU 対戦を始める | 3回以内のクリックで始まる | SC-001 |
| `LICENSES.md` と取り込んだ素材を照合 | 記録漏れなし | SC-007 |

## Complexity Tracking

違反なし。
