using System;
using System.Collections;
using System.Collections.Generic;
using Hanafuda.Core;
using UnityEngine;

namespace Hanafuda.View
{
    /// <summary>対戦画面に重ねて出す表示：役の知らせ、確認、結果。</summary>
    public static class Overlays
    {
        /// <summary>成立した役を知らせる。少し経つと消える。</summary>
        public static RectTransform YakuNotice(Transform parent, string playerName, IReadOnlyList<YakuResult> yaku)
        {
            var height = 150 + yaku.Count * 96;
            var paper = WaTheme.Image(parent, "YakuNotice", WaTheme.Texture("washi_panel"), -160, 0, 760, height);
            WaTheme.Text(paper.transform, playerName + "の役", WaTheme.Brush, 32, WaTheme.FadedInk,
                0, height / 2f - 52, 700, 44);
            for (var i = 0; i < yaku.Count; i++)
            {
                var y = height / 2f - 128 - i * 96;
                WaTheme.Text(paper.transform, Yaku.Info(yaku[i].Type).Name, WaTheme.Brush, 72, WaTheme.Enji,
                    -90, y, 480, 92);
                WaTheme.Text(paper.transform, yaku[i].Points + "点", WaTheme.Mincho, 50, WaTheme.Ink, 240, y, 180, 80);
            }
            return paper.rectTransform;
        }

        public static IEnumerator PopIn(RectTransform target) =>
            Tween.Run(.18f, t => target.localScale = Vector3.one * Mathf.Lerp(1.35f, 1, t));

        public static GameObject ConfirmQuit(Transform parent, Action onYes, Action onNo)
        {
            var veil = WaTheme.VeilLayer(parent, "ConfirmQuit");
            var paper = WaTheme.Image(veil, "Paper", WaTheme.Texture("washi_panel"), 0, 0, 780, 360, true);
            WaTheme.Text(paper.transform, "対戦をやめますか", WaTheme.Brush, 50, WaTheme.Ink, 0, 98, 700, 70);
            WaTheme.Text(paper.transform, "いまの対戦は残りません。", WaTheme.Mincho, 28, WaTheme.FadedInk,
                0, 30, 700, 44);
            WaTheme.Button(paper.transform, "やめる", -170, -90, 290, 84, onYes);
            WaTheme.Button(paper.transform, "続ける", 170, -90, 290, 84, onNo);
            return veil.gameObject;
        }

        public static GameObject Result(Transform parent, Match match, string[] names, Action onAgain, Action onTitle)
        {
            var veil = WaTheme.VeilLayer(parent, "Result");
            var paper = WaTheme.Image(veil, "Paper", WaTheme.Texture("washi_panel"), 0, 0, 1240, 940, true);
            var headline = match.Outcome == MatchOutcome.Draw
                ? "引き分け"
                : names[match.Outcome == MatchOutcome.FirstSeatWins ? 0 : 1] + "の勝ち";
            WaTheme.Text(paper.transform, headline, WaTheme.Brush, 84, WaTheme.Enji, 0, 375, 1140, 120);

            for (var i = 0; i < 2; i++)
            {
                var x = i == 0 ? -295 : 295;
                var player = match.Players[i];
                WaTheme.Text(paper.transform, names[i], WaTheme.Brush, 40, WaTheme.Ink, x, 280, 520, 56);
                WaTheme.Text(paper.transform, player.Score + "点", WaTheme.Mincho, 66, WaTheme.Enji, x, 210, 520, 84);
                WaTheme.FillYakuTable(WaTheme.YakuTable(paper.transform, 30, x, -55, 360, 430), player.Yaku,
                    "役はありません");
            }

            WaTheme.Image(paper.transform, "Divider", null, 0, 40, 2, 560).color = WaTheme.FadedInk;
            WaTheme.Button(paper.transform, "もう一度", -200, -385, 340, 90, onAgain);
            WaTheme.Button(paper.transform, "最初の画面へ", 200, -385, 340, 90, onTitle);
            return veil.gameObject;
        }
    }
}
