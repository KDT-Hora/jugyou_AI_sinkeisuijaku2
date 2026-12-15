# Tasks: 花札神経衰弱

**Input**: [plan.md](./plan.md)、[spec.md](./spec.md)

**Tests**: 憲章の原則 III により、役・得点・手番・終了判定のテストは必須。

`U/` は `HanafudaMemory/Assets/` を表す。

## Phase 1: Setup

- [X] T001 Unity 6000.6.4f1 で `HanafudaMemory/` にプロジェクトを作り、uGUI・Input System・Test Framework を `HanafudaMemory/Packages/manifest.json` に入れる
- [X] T002 `unity-cli setup` でブリッジを `HanafudaMemory/Packages/manifest.json` に追加し、`unity-cli system ping` の成功を確認する
- [X] T003 [P] 札48枚の SVG を PNG（512×839）に変換する `tools/art/render_art.py` を作り、`U/Resources/Cards/` に出力する
- [X] T004 [P] 畳・和紙・木・札の裏面の画像を生成する `tools/art/textures.js` を作り、`U/Resources/Textures/` に出力する
- [X] T005 [P] Yuji Syuku と Shippori Mincho を `U/Resources/Fonts/` に置き、書体と札の入手元・作者・利用条件・確認日を `U/ThirdParty/LICENSES.md` に記録する
- [X] T006 アセンブリ定義を作る：`U/Scripts/Core/Hanafuda.Core.asmdef`（`noEngineReferences: true`）、`U/Scripts/View/Hanafuda.View.asmdef`、`U/Editor/Hanafuda.Editor.asmdef`、`U/Tests/EditMode/`、`U/Tests/PlayMode/`

## Phase 2: Foundational

- [X] T007 48枚の札の定義（各月4枚、光5・タネ9・短冊10・カス24）を `U/Scripts/Core/Card.cs` と `U/Scripts/Core/Deck.cs` に作る
- [X] T008 札の枚数、月、種類の内訳のテストを `U/Tests/EditMode/DeckTests.cs` に作る
- [X] T009 [P] 画像の取り込み設定を `U/Editor/ArtImporter.cs` に作る
- [X] T010 [P] 配色、書体、共通部品（和紙の板、木のボタン、文字）を `U/Scripts/View/WaTheme.cs` に作る

## Phase 3: User Story 1 - 2人で最後まで遊ぶ (P1) 🎯 MVP

**Independent Test**: 2人対戦を始めて48枚を取り切り、得点と勝敗が正しく表示される。

- [X] T011 [P] [US1] 12の役の成立・不成立・増点・光の役の重複なしのテストを `U/Tests/EditMode/YakuTests.cs` に作る
- [X] T012 [P] [US1] 手番、獲得、外れ、判定待ち中の操作の無視、終了、勝敗と引き分けのテストを `U/Tests/EditMode/MatchTests.cs` に作る
- [X] T013 [US1] 役の判定を `U/Scripts/Core/Yaku.cs` に作る
- [X] T014 [US1] 対戦の進行を `U/Scripts/Core/Match.cs` に作る
- [X] T015 [US1] 札の表示とめくる動き・移動の動きを `U/Scripts/View/CardView.cs` に作る
- [X] T016 [US1] 対戦画面（畳、両者の帯、得点、手番の印、獲得札、成立した役）を `U/Scripts/View/BoardView.cs` に作る
- [X] T017 [US1] 役の成立の知らせと結果の画面（再戦・最初の画面へ）を `U/Scripts/View/Overlays.cs` に作る
- [X] T018 [US1] 最初の画面（2人対戦）と全体の進行を `U/Scripts/View/TitleView.cs` と `U/Scripts/View/GameApp.cs` に作る
- [X] T019 [US1] `U/Scenes/Main.unity` とビルド処理を作る `U/Editor/ProjectBuilder.cs` を作る
- [X] T020 [US1] 2人対戦を最後まで進めるテストを `U/Tests/PlayMode/GameFlowTests.cs` に作る

## Phase 4: User Story 2 - CPU と対戦 (P2)

**Independent Test**: 弱・中・強それぞれの CPU と最後まで対戦でき、CPU の手番が自動で進む。

- [X] T021 [P] [US2] めくられていない札を使わないこと、「強」が「弱」に100回中70回以上勝つことのテストを `U/Tests/EditMode/CpuTests.cs` に作る
- [X] T022 [US2] CPU の記憶と判断を `U/Scripts/Core/CpuPlayer.cs` に作る
- [X] T023 [US2] 最初の画面に CPU 対戦と強さの選択を `U/Scripts/View/TitleView.cs` に追加する
- [X] T024 [US2] CPU の手番の進行と、その間の操作の無視を `U/Scripts/View/GameApp.cs` に追加する
- [X] T025 [US2] CPU 対戦を最後まで進めるテストを `U/Tests/PlayMode/GameFlowTests.cs` に追加する

## Phase 5: User Story 3 - 役と獲得札を確かめる (P3)

**Independent Test**: 対戦中に役の一覧を開いて閉じると、元の状態から続けられる。

- [X] T026 [US3] 12の役の名前・必要な札の絵柄・点を表示する一覧を `U/Scripts/View/YakuListView.cs` に作る
- [X] T027 [US3] 「役の一覧」「やめる」ボタンと、やめる確認を `U/Scripts/View/BoardView.cs` と `U/Scripts/View/Overlays.cs` に追加する
- [X] T028 [US3] 一覧を開閉しても対戦の状態が変わらないテストを `U/Tests/PlayMode/GameFlowTests.cs` に追加する

## Phase 6: Polish

- [X] T029 素材の作者名と利用条件の表示を `U/Scripts/View/TitleView.cs` に追加する
- [X] T030 1920×1080 と 1280×720 で全画面を撮影し、隠れ・切れ・重なりを `U/Scripts/View/` で直す
- [ ] T031 Windows 用にビルドし、起動と対戦の開始を確認する（出力先 `HanafudaMemory/Builds/`、git 管理外） — ビルドと exe の起動は確認済み。残りは exe 上での対戦の開始（手で確認する）
- [X] T032 起動方法と操作を `README.md` に書き、`docs/unity-cli-setup.md` を実際の結果で更新する

## Dependencies

Phase 1 → 2 → 3 → 4 → 5 → 6。US2 と US3 は US1 の画面を使う。US2 と US3 の間に依存はない。
