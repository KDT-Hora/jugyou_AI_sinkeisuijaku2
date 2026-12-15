# 外部素材の記録

新しい素材を入れるときは、利用条件を確認してからこの表に追加する（憲章の原則 V）。

| 素材 | 置き場所 | 作者 | 入手元 | 利用条件 | 確認日 |
|---|---|---|---|---|---|
| 花札48枚の絵柄（`Hanafuda … Alt.svg`） | `Assets/Resources/Cards/`（PNG）、`tools/art/cards_svg/`（元の SVG） | Louie Mantia、すけじょ | https://commons.wikimedia.org/wiki/Category:Hanafuda | CC BY-SA 4.0 https://creativecommons.org/licenses/by-sa/4.0 | 2026-12-15 |
| Yuji Syuku | `Assets/Resources/Fonts/YujiSyuku-Regular.ttf` | The Yuji Project Authors | https://github.com/google/fonts/tree/main/ofl/yujisyuku | SIL OFL 1.1（`OFL-YujiSyuku.txt`） | 2026-12-15 |
| Shippori Mincho | `Assets/Resources/Fonts/ShipporiMincho-Bold.ttf` | The Shippori Mincho Project Authors | https://github.com/google/fonts/tree/main/ofl/shipporimincho | SIL OFL 1.1（`OFL-ShipporiMincho.txt`） | 2026-12-15 |

## 札の絵柄について

- 48枚の SVG は GitHub の複製（https://github.com/ashfy/hanafuda-cards）から取得し、SHA-1 が Wikimedia Commons の
  原本と一致することを確認した。
- 変更点：SVG を PNG（512×839）に変換し、縁を 8px 透明にして角を丸めた。変換後の PNG も CC BY-SA 4.0 で提供する。
- 作者名と利用条件は、ゲームの最初の画面の「素材について」にも表示している。

## 自作の画像

`Assets/Resources/Textures/` の画像（畳、和紙、木、札の裏面など）は `tools/art/textures.js` で生成したもので、
外部の素材を含まない。
