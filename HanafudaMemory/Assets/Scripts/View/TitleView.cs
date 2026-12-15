using System;
using Hanafuda.Core;
using UnityEngine;

namespace Hanafuda.View
{
    /// <summary>最初の画面。対戦の種類を選ぶ。</summary>
    public static class TitleView
    {
        private static readonly CardTrait[] FanCards =
            { CardTrait.Crane, CardTrait.Curtain, CardTrait.Moon, CardTrait.Rain, CardTrait.Phoenix };

        /// <param name="onStart">CPU 対戦なら強さ、2人対戦なら null を渡す。</param>
        public static GameObject Create(Transform parent, Action<CpuLevel?> onStart, Action onYakuList,
            Action onCredits, Action onExit)
        {
            var root = WaTheme.Fill(parent, "Title");
            WaTheme.Background(root, "indigo");
            var stage = WaTheme.Rect(root, "Stage", 0, 0, 1920, 1080);

            BuildFan(stage);
            WaTheme.Text(stage, "花札神経衰弱", WaTheme.Brush, 150, WaTheme.Cream, 0, 72, 1500, 190);
            WaTheme.Text(stage, "同じ月の札を揃えて、役を作る", WaTheme.Mincho, 34, WaTheme.Gold, 0, -38, 1200, 54);

            var paper = WaTheme.Image(stage, "Menu", WaTheme.Texture("washi_panel"), 0, -250, 1180, 320, true).transform;
            WaTheme.Text(paper, "一人で遊ぶ", WaTheme.Brush, 38, WaTheme.Ink, -410, 75, 280, 60, TextAnchor.MiddleLeft);
            WaTheme.Button(paper, "弱い", -120, 75, 220, 90, () => onStart(CpuLevel.Weak));
            WaTheme.Button(paper, "ふつう", 130, 75, 220, 90, () => onStart(CpuLevel.Normal));
            WaTheme.Button(paper, "強い", 380, 75, 220, 90, () => onStart(CpuLevel.Strong));
            WaTheme.Text(paper, "二人で遊ぶ", WaTheme.Brush, 38, WaTheme.Ink, -410, -70, 280, 60, TextAnchor.MiddleLeft);
            WaTheme.Button(paper, "対戦を始める", 130, -70, 720, 90, () => onStart(null));

            WaTheme.Button(stage, "役の一覧", -300, -478, 270, 70, onYakuList, 30);
            WaTheme.Button(stage, "素材について", 0, -478, 270, 70, onCredits, 30);
            WaTheme.Button(stage, "終わる", 300, -478, 270, 70, onExit, 30);
            return root.gameObject;
        }

        /// <summary>使った素材の作者と利用条件。</summary>
        public static GameObject Credits(Transform parent, Action onClose)
        {
            var veil = WaTheme.VeilLayer(parent, "Credits");
            var paper = WaTheme.Image(veil, "Paper", WaTheme.Texture("washi_panel"), 0, 0, 1300, 780, true).transform;
            WaTheme.Text(paper, "素材について", WaTheme.Brush, 54, WaTheme.Ink, 0, 315, 1100, 76);
            WaTheme.Text(paper,
                "<b>札の絵柄</b>\n" +
                "作者：Louie Mantia、すけじょ（Wikimedia Commons）\n" +
                "CC BY-SA 4.0　https://creativecommons.org/licenses/by-sa/4.0\n" +
                "SVG から PNG に変換しています。変換した画像も同じ条件で利用できます。\n\n" +
                "<b>書体</b>\n" +
                "Yuji Syuku（The Yuji Project Authors）\n" +
                "Shippori Mincho（The Shippori Mincho Project Authors）\n" +
                "SIL Open Font License 1.1　https://openfontlicense.org",
                WaTheme.Mincho, 27, WaTheme.Ink, 0, 10, 1140, 470, TextAnchor.UpperLeft);
            WaTheme.Button(paper, "閉じる", 0, -310, 260, 80, onClose);
            return veil.gameObject;
        }

        private static void BuildFan(Transform stage)
        {
            for (var i = 0; i < FanCards.Length; i++)
            {
                var offset = i - (FanCards.Length - 1) / 2f;
                var card = WaTheme.Image(stage, "Fan " + i, WaTheme.Face(Deck.WithTrait(FanCards[i])),
                    offset * 165, 372 - offset * offset * 14, 168, 275);
                card.transform.localRotation = Quaternion.Euler(0, 0, -offset * 8);
            }
        }
    }
}
