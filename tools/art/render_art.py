"""札の SVG を PNG に変換し、畳・和紙・木などの画像を生成する。

使い方（リポジトリのルートで）: python tools/art/render_art.py
必要なもの: Python 3.9 以上、Microsoft Edge（環境変数 BROWSER_PATH で Chrome も指定できる）
"""
import base64
import json
import os
import pathlib
import re
import subprocess
import tempfile

HERE = pathlib.Path(__file__).resolve().parent
OUT = HERE.parent.parent / "HanafudaMemory" / "Assets" / "Resources"
BROWSER = os.environ.get(
    "BROWSER_PATH", r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe")
MONTHS = ("January February March April May June July August "
          "September October November December").split()


def card_name(svg_name):
    """Hanafuda_January_Kasu_1_Alt.svg -> m01_kasu_1"""
    _, month, kind, *rest = svg_name[:-len("_Alt.svg")].split("_")
    number = rest[0] if rest else "1"
    suffix = f"_{number}" if kind == "Kasu" else ""
    return f"m{MONTHS.index(month) + 1:02d}_{kind.lower()}{suffix}"


def render(html):
    with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as tmp:
        page = pathlib.Path(tmp) / "page.html"
        page.write_text(html, encoding="utf-8")
        result = subprocess.run(
            [BROWSER, "--headless=new", "--disable-gpu", f"--user-data-dir={tmp}/profile",
             "--virtual-time-budget=60000", "--dump-dom", page.as_uri()],
            capture_output=True, timeout=300)
    images = re.findall(r'<pre id="([\w]+)">data:image/png;base64,([^<]+)</pre>',
                        result.stdout.decode("utf-8", "replace"))
    return {name: base64.b64decode(data) for name, data in images}


def main():
    svgs = sorted((HERE / "cards_svg").glob("*.svg"))
    assert len(svgs) == 48, f"SVG が48枚ではありません: {len(svgs)}"
    cards = {card_name(p.name): base64.b64encode(p.read_bytes()).decode() for p in svgs}
    js = (HERE / "textures.js").read_text(encoding="utf-8")
    html = ("<!doctype html><meta charset=utf-8><body><script>const CARDS="
            + json.dumps(cards) + ";\n" + js + "</script></body>")
    images = render(html)
    textures = 0
    for name, data in images.items():
        folder = "Cards" if name in cards else "Textures"
        textures += folder == "Textures"
        (OUT / folder).mkdir(parents=True, exist_ok=True)
        (OUT / folder / f"{name}.png").write_bytes(data)
    missing = set(cards) - set(images)
    assert not missing, f"変換できなかった札: {sorted(missing)}"
    assert textures == 8, f"生成した画像の数が違います: {textures}"
    print(f"札 {len(cards)} 枚、画像 {textures} 枚を出力しました")


if __name__ == "__main__":
    main()
