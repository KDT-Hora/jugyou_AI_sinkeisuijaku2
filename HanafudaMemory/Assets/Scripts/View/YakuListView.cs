using System;
using Hanafuda.Core;
using UnityEngine;

namespace Hanafuda.View
{
    /// <summary>12の役の名前、必要な札、点の一覧。</summary>
    public static class YakuListView
    {
        private const float CardWidth = 56;
        private const float CardHeight = CardWidth * 839 / 512;

        public static GameObject Create(Transform parent, Action onClose)
        {
            var veil = WaTheme.VeilLayer(parent, "YakuList");
            var paper = WaTheme.Image(veil, "Paper", WaTheme.Texture("washi_panel"), 0, 0, 1700, 1020, true);
            WaTheme.Text(paper.transform, "役の一覧", WaTheme.Brush, 54, WaTheme.Ink, 0, 452, 800, 76);

            for (var i = 0; i < Yaku.Catalog.Count; i++)
            {
                var x = i < 6 ? -415 : 415;
                var y = 345 - i % 6 * 132;
                BuildRow(paper.transform, Yaku.Catalog[i], x, y);
            }

            WaTheme.Image(paper.transform, "Divider", null, 0, 15, 2, 770).color = WaTheme.FadedInk;
            WaTheme.Text(paper.transform, "五光・四光・雨四光・三光は、いちばん高い役だけを数えます。",
                WaTheme.Mincho, 24, WaTheme.FadedInk, -330, -448, 900, 40, TextAnchor.MiddleLeft);
            WaTheme.Button(paper.transform, "閉じる", 640, -446, 260, 74, onClose);
            return veil.gameObject;
        }

        private static void BuildRow(Transform paper, YakuInfo info, float x, float y)
        {
            var row = WaTheme.Rect(paper, "Yaku " + info.Name, x, y, 790, 124);
            WaTheme.Text(row, info.Name, WaTheme.Brush, 36, WaTheme.Enji, -270, 32, 230, 50, TextAnchor.MiddleLeft);
            WaTheme.Text(row, info.Points + "点", WaTheme.Mincho, 32, WaTheme.Ink, -90, 32, 110, 50,
                TextAnchor.MiddleLeft);
            WaTheme.Text(row, info.Description, WaTheme.Mincho, 20, WaTheme.FadedInk, -205, -25, 360, 60,
                TextAnchor.UpperLeft);

            // 10枚の役も収まるように、枚数が多いときは重ねる
            var step = info.Cards.Count > 5 ? 36 : CardWidth + 8;
            for (var i = 0; i < info.Cards.Count; i++)
            {
                WaTheme.Image(row, info.Cards[i].Name, WaTheme.Face(info.Cards[i]),
                    15 + CardWidth / 2 + i * step, 0, CardWidth, CardHeight);
            }
        }
    }
}
