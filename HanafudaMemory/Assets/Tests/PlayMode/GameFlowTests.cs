using System;
using System.Collections;
using System.Linq;
using Hanafuda.Core;
using Hanafuda.View;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Hanafuda.Tests
{
    public class GameFlowTests
    {
        private GameApp app;

        [SetUp]
        public void SetUp()
        {
            Tween.Speed = 100;
            app = new GameObject("GameApp").AddComponent<GameApp>();
        }

        [TearDown]
        public void TearDown()
        {
            Tween.Speed = 1;
            UnityEngine.Object.Destroy(app.gameObject);
        }

        private static void Press(string label)
        {
            var button = UnityEngine.Object.FindObjectsByType<Button>()
                .Last(b => b.name == "Button " + label);
            button.onClick.Invoke();
        }

        private void ClickCard(int position) =>
            app.Board.Cards[position].OnPointerClick(new PointerEventData(EventSystem.current));

        private static bool Shown(string name) => GameObject.Find(name) != null;

        private static IEnumerator Until(Func<bool> condition, string what)
        {
            for (var deadline = Time.realtimeSinceStartup + 60; !condition();)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "時間切れ: " + what);
                yield return null;
            }
        }

        private bool HumanCanFlip =>
            !app.IsCpuTurn && (app.Match.Phase == MatchPhase.WaitingFirst || app.Match.Phase == MatchPhase.WaitingSecond);

        private IEnumerator FlipByClick(int position)
        {
            for (var deadline = Time.realtimeSinceStartup + 10; !app.Match.IsFaceUp(position) && !app.Match.IsTaken(position);)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "札がめくれない");
                ClickCard(position);
                yield return null;
            }
        }

        private IEnumerator TakeOnePair()
        {
            var match = app.Match;
            var pair = match.FaceDownPositions().GroupBy(p => match.CardAt(p).Month).First().Take(2).ToArray();
            yield return FlipByClick(pair[0]);
            yield return FlipByClick(pair[1]);
            yield return Until(() => match.IsTaken(pair[1]), "札の獲得");
        }

        [UnityTest]
        public IEnumerator 二人対戦を最後まで遊び_結果から再戦できる()
        {
            Press("対戦を始める");
            yield return null;
            Assert.That(app.Board.Cards.Count, Is.EqualTo(48));
            Assert.That(app.Board.Cards.All(c => !c.ShowsFace), Is.True);

            var match = app.Match;
            while (match.Phase != MatchPhase.Finished) yield return TakeOnePair();
            yield return Until(() => Shown("Result"), "結果の表示");

            var texts = GameObject.Find("Result").GetComponentsInChildren<Text>().Select(t => t.text).ToList();
            Assert.That(texts, Does.Contain("61点"));
            Assert.That(texts, Does.Contain("0点"));
            Assert.That(texts, Does.Contain((match.Players[0].Score > 0 ? "一の席" : "二の席") + "の勝ち"));

            Press("もう一度");
            yield return null;
            Assert.That(app.Match, Is.Not.SameAs(match));
            Assert.That(app.Match.Remaining, Is.EqualTo(48));
            Assert.That(Shown("Result"), Is.False);
        }

        [UnityTest]
        public IEnumerator 外れたら裏に戻り手番が変わる()
        {
            app.StartMatch(null, 5);
            yield return null;
            var match = app.Match;
            var player = match.CurrentPlayer;
            var other = match.FaceDownPositions().First(p => match.CardAt(p).Month != match.CardAt(0).Month);
            yield return FlipByClick(0);
            yield return FlipByClick(other);
            yield return Until(() => match.CurrentPlayer != player, "手番の交代");
            yield return Until(() => !app.Board.Cards[0].ShowsFace && !app.Board.Cards[other].ShowsFace, "裏に戻る");
        }

        [UnityTest]
        public IEnumerator CPU対戦を最後まで遊べる([Values(CpuLevel.Weak, CpuLevel.Normal, CpuLevel.Strong)] CpuLevel level)
        {
            Press(level == CpuLevel.Weak ? "弱い" : level == CpuLevel.Normal ? "ふつう" : "強い");
            yield return null;
            var match = app.Match;
            var cpuPlayed = false;
            var random = new System.Random(1);
            for (var deadline = Time.realtimeSinceStartup + 120; match.Phase != MatchPhase.Finished;)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(deadline), "時間切れ");
                cpuPlayed |= app.IsCpuTurn;
                if (HumanCanFlip)
                {
                    var choices = match.FaceDownPositions().ToList();
                    // 最後まで進むよう、ときどき正しい組を選ぶ
                    if (match.Phase == MatchPhase.WaitingSecond && random.Next(2) == 0)
                        choices = choices.Where(p => match.CardAt(p).Month == match.CardAt(match.FirstPosition).Month).ToList();
                    ClickCard(choices[random.Next(choices.Count)]);
                }
                yield return null;
            }
            Assert.That(cpuPlayed, Is.True);
            yield return Until(() => Shown("Result"), "結果の表示");
        }

        [UnityTest]
        public IEnumerator CPUの手番では札を押しても動かない()
        {
            var seed = Enumerable.Range(0, 100).First(s => new Match(s).CurrentPlayer == 1);
            Tween.Speed = .0001f;
            app.StartMatch(CpuLevel.Normal, seed);
            yield return null;
            Assert.That(app.IsCpuTurn, Is.True);
            for (var i = 0; i < 5; i++)
            {
                ClickCard(i);
                yield return null;
            }
            Assert.That(app.Match.FaceDownPositions().Count(), Is.EqualTo(48));
        }

        [UnityTest]
        public IEnumerator 役の一覧を開いて閉じても対戦は変わらない()
        {
            app.StartMatch(null, 7);
            yield return null;
            yield return TakeOnePair();
            yield return Until(() => app.Match.Phase == MatchPhase.WaitingFirst, "次の番");
            yield return FlipByClick(app.Match.FaceDownPositions().First());

            var match = app.Match;
            var before = (match.Phase, match.CurrentPlayer, match.FirstPosition, match.Remaining);
            Press("役の一覧");
            yield return null;
            Assert.That(app.IsPaused, Is.True);
            var rows = GameObject.Find("YakuList").GetComponentsInChildren<RectTransform>()
                .Count(r => r.name.StartsWith("Yaku "));
            Assert.That(rows, Is.EqualTo(12));
            ClickCard(match.FaceDownPositions().First());
            yield return null;
            yield return null;
            Press("閉じる");
            yield return null;
            Assert.That(Shown("YakuList"), Is.False);
            Assert.That((match.Phase, match.CurrentPlayer, match.FirstPosition, match.Remaining), Is.EqualTo(before));

            yield return TakeOneMore(match);
        }

        private IEnumerator TakeOneMore(Match match)
        {
            var partner = match.FaceDownPositions()
                .First(p => match.CardAt(p).Month == match.CardAt(match.FirstPosition).Month);
            yield return FlipByClick(partner);
            yield return Until(() => match.IsTaken(partner), "一覧を閉じた後の獲得");
        }

        [UnityTest]
        public IEnumerator やめるときは確認してから最初の画面へ戻る()
        {
            app.StartMatch(null, 7);
            yield return null;
            app.ConfirmQuit();
            yield return null;
            Press("続ける");
            yield return null;
            Assert.That(app.Match, Is.Not.Null);

            app.ConfirmQuit();
            yield return null;
            GameObject.Find("ConfirmQuit").GetComponentsInChildren<Button>().First(b => b.name == "Button やめる")
                .onClick.Invoke();
            yield return null;
            Assert.That(app.Match, Is.Null);
            Assert.That(Shown("Title"), Is.True);
        }

        [UnityTest]
        public IEnumerator 場の札は重ならず画面に収まる()
        {
            app.StartMatch(null, 11);
            yield return null;
            Canvas.ForceUpdateCanvases();
            var boxes = app.Board.Cards.Select(card =>
            {
                var corners = new Vector3[4];
                card.Rect.GetWorldCorners(corners);
                return UnityEngine.Rect.MinMaxRect(corners.Min(c => c.x), corners.Min(c => c.y),
                    corners.Max(c => c.x), corners.Max(c => c.y));
            }).ToList();
            for (var i = 0; i < boxes.Count; i++)
            {
                Assert.That(boxes[i].xMin >= 0 && boxes[i].yMin >= 0 &&
                            boxes[i].xMax <= Screen.width && boxes[i].yMax <= Screen.height, $"{i}番の札が画面の外");
                for (var j = i + 1; j < boxes.Count; j++)
                    Assert.That(boxes[i].Overlaps(boxes[j]), Is.False, $"{i}番と{j}番の札が重なる");
            }
        }

        // Font.HasCharacter は代わりの書体の文字も含むため、書体ファイルの文字表を直接調べる
        private static bool FontHas(Font font, char c)
        {
            UnityEngine.TextCore.LowLevel.FontEngine.LoadFontFace(font, 32);
            return UnityEngine.TextCore.LowLevel.FontEngine.TryGetGlyphIndex(c, out var index) && index != 0;
        }

        [UnityTest]
        public IEnumerator 使う文字はすべて書体にある()
        {
            var texts = "花札神経衰弱同じ月の札を揃えて、役を作る一人で遊ぶ弱いふつう強い二人対戦を始める一覧素材について終わる" +
                        "あなたCPU（中）席番光タネ短冊カス枚点合計まだありません勝ち引き分けもう度最初画面へやめますか続閉じる" +
                        string.Concat(Yaku.Catalog.Select(y => y.Name + y.Description));
            foreach (var font in new[] { WaTheme.Brush, WaTheme.Mincho })
            {
                var missing = new string(texts.Where(c => !FontHas(font, c)).Distinct().ToArray());
                Assert.That(missing, Is.Empty, font.name);
            }
            yield return null;
        }
    }
}
