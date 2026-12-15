using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Hanafuda.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Hanafuda.View
{
    /// <summary>対戦画面。Match の状態を表示するだけで、得点や勝敗は計算しない。</summary>
    public sealed class BoardView : MonoBehaviour
    {
        private const int Columns = 12;
        private const int Rows = 4;
        private const float CellWidth = 129;
        private const float CellHeight = 184;
        private const float MaxAngle = 5;
        private const float MaxShift = 5.5f;
        private const float FieldCenterX = -160;

        private static readonly CardKind[] Kinds =
            { CardKind.Hikari, CardKind.Tane, CardKind.Tanzaku, CardKind.Kasu };

        private Match match;
        private CardView[] cards;
        private readonly SeatView[] seats = new SeatView[2];

        public IReadOnlyList<CardView> Cards => cards;

        public static BoardView Create(Transform parent, Match match, string[] names, int layoutSeed,
            Action<int> onCard, Action onYakuList, Action onQuit)
        {
            var root = WaTheme.Fill(parent, "Board");
            var view = root.gameObject.AddComponent<BoardView>();
            view.match = match;
            WaTheme.Background(root, "tatami");

            // 1920×1080 を基準に配置する
            var stage = WaTheme.Rect(root, "Stage", 0, 0, 1920, 1080);
            view.BuildSidePanel(stage, names, onYakuList, onQuit);
            view.seats[0].BuildStrip(stage, names[0], -459);
            view.seats[1].BuildStrip(stage, names[1], 459);
            view.BuildField(stage, layoutSeed, onCard);
            view.Refresh();
            return view;
        }

        /// <summary>得点、役、手番の表示を Match に合わせる。</summary>
        public void Refresh()
        {
            for (var i = 0; i < seats.Length; i++)
                seats[i].Refresh(match.Players[i], match.Phase != MatchPhase.Finished && match.CurrentPlayer == i);
        }

        public IEnumerator Capture(TurnResult result)
        {
            var seat = seats[result.Player];
            var moves = new[] { result.FirstPosition, result.SecondPosition }
                .Select(p => StartCoroutine(seat.Receive(cards[p], match.CardAt(p).Kind)))
                .ToList();
            foreach (var move in moves) yield return move;
        }

        private void BuildField(Transform stage, int layoutSeed, Action<int> onCard)
        {
            var field = WaTheme.Rect(stage, "Field", FieldCenterX, 0, Columns * CellWidth, Rows * CellHeight);
            var random = new System.Random(layoutSeed);
            float Spread(float max) => (float)(random.NextDouble() * 2 - 1) * max;

            cards = new CardView[Deck.Size];
            for (var i = 0; i < cards.Length; i++)
            {
                var at = new Vector2(
                    (i % Columns - (Columns - 1) / 2f) * CellWidth + Spread(MaxShift),
                    ((Rows - 1) / 2f - i / Columns) * CellHeight + Spread(MaxShift));
                cards[i] = CardView.Create(field, i, match.CardAt(i), at, Spread(MaxAngle), onCard);
            }
        }

        private void BuildSidePanel(Transform stage, string[] names, Action onYakuList, Action onQuit)
        {
            var panel = WaTheme.Image(stage, "SidePanel", WaTheme.Texture("wood_panel"), 795, 0, 310, 1060);
            for (var i = 0; i < seats.Length; i++)
            {
                seats[i] = new SeatView();
                seats[i].BuildYaku(panel.transform, names[i], i == 0 ? -295 : 295);
            }
            WaTheme.Button(panel.transform, "役の一覧", 0, 38, 260, 66, onYakuList, 32);
            WaTheme.Button(panel.transform, "やめる", 0, -38, 260, 66, onQuit, 32);
        }

        /// <summary>1人分の表示（帯と、右の木札の中の役）。</summary>
        private sealed class SeatView
        {
            private const float MiniScale = .55f;
            private static readonly float[] GroupLeft = { 330, 520, 775, 1050 };
            private static readonly float[] GroupStep = { 28, 22, 22, 18 };
            private static readonly string[] GroupName = { "光", "タネ", "短冊", "カス" };

            private readonly int[] counts = new int[4];
            private readonly Text[] countLabels = new Text[4];
            private RectTransform strip;
            private Text score;
            private (Text names, Text points) yaku;
            private Text total;
            private GameObject turnMark;
            private GameObject turnFrame;

            public void BuildStrip(Transform stage, string name, float y)
            {
                var frame = WaTheme.Image(stage, "TurnFrame", null, FieldCenterX, y, 1570, 152);
                frame.color = WaTheme.Gold;
                turnFrame = frame.gameObject;

                var image = WaTheme.Image(stage, "Strip " + name, WaTheme.Texture("washi_panel"),
                    FieldCenterX, y, 1560, 142, true);
                strip = image.rectTransform;

                WaTheme.ShrinkToFit(WaTheme.Text(strip, name, WaTheme.Brush, 34, WaTheme.Ink, -658, 32, 196, 50,
                    TextAnchor.MiddleLeft));
                score = WaTheme.Text(strip, "", WaTheme.Mincho, 44, WaTheme.Enji, -658, -26, 196, 60,
                    TextAnchor.MiddleLeft);

                var seal = WaTheme.Image(strip, "TurnMark", WaTheme.Texture("seal"), -508, 0, 84, 84);
                WaTheme.Text(seal.transform, "番", WaTheme.Brush, 48, WaTheme.Cream, 0, 2, 84, 84);
                turnMark = seal.gameObject;

                for (var i = 0; i < Kinds.Length; i++)
                {
                    countLabels[i] = WaTheme.Text(strip, "", WaTheme.Mincho, 19, WaTheme.FadedInk,
                        LocalX(GroupLeft[i]) + 60, 48, 130, 26, TextAnchor.MiddleLeft);
                }
            }

            public void BuildYaku(Transform panel, string name, float y)
            {
                WaTheme.Image(panel, "YakuPaper", WaTheme.Texture("washi_panel"), 0, y, 274, 430);
                WaTheme.ShrinkToFit(WaTheme.Text(panel, name + "の役", WaTheme.Brush, 28, WaTheme.Ink,
                    0, y + 180, 240, 44));
                yaku = WaTheme.YakuTable(panel, 23, 0, y, 222, 310);
                total = WaTheme.Text(panel, "", WaTheme.Mincho, 28, WaTheme.Enji, 0, y - 182, 222, 40,
                    TextAnchor.MiddleRight);
            }

            public void Refresh(PlayerState player, bool isTurn)
            {
                score.text = player.Score + "点";
                total.text = "合計 " + player.Score + "点";
                WaTheme.FillYakuTable(yaku, player.Yaku, "<color=#8b7760>まだありません</color>");
                turnMark.SetActive(isTurn);
                turnFrame.SetActive(isTurn);
                for (var i = 0; i < Kinds.Length; i++)
                    countLabels[i].text = $"{GroupName[i]} {player.Captured.Count(c => c.Kind == Kinds[i])}枚";
            }

            public IEnumerator Receive(CardView card, CardKind kind)
            {
                var group = Array.IndexOf(Kinds, kind);
                var x = LocalX(GroupLeft[group]) + CardView.Width * MiniScale / 2 + counts[group]++ * GroupStep[group];
                return card.MoveTo(strip, new Vector2(x, -11), MiniScale);
            }

            private static float LocalX(float fromLeft) => fromLeft - 780;
        }
    }
}
