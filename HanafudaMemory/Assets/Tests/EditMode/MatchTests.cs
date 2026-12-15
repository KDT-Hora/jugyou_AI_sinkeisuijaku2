using System;
using System.Linq;
using Hanafuda.Core;
using NUnit.Framework;

namespace Hanafuda.Tests
{
    public class MatchTests
    {
        private static (int a, int b) FindPair(Match match)
        {
            var group = match.FaceDownPositions().GroupBy(p => match.CardAt(p).Month).First();
            return (group.First(), group.Skip(1).First());
        }

        private static (int a, int b) FindMismatch(Match match)
        {
            var positions = match.FaceDownPositions().ToList();
            var a = positions[0];
            return (a, positions.First(p => match.CardAt(p).Month != match.CardAt(a).Month));
        }

        private static TurnResult Play(Match match, (int a, int b) positions)
        {
            Assert.That(match.Flip(positions.a), Is.True);
            Assert.That(match.Flip(positions.b), Is.True);
            return match.Resolve();
        }

        [Test]
        public void 開始時は48枚すべて裏向き()
        {
            var match = new Match(1);
            Assert.That(match.FaceDownPositions().Count(), Is.EqualTo(48));
            Assert.That(match.Remaining, Is.EqualTo(48));
        }

        [Test]
        public void 最初の手番は両方の席になりうる() =>
            Assert.That(Enumerable.Range(0, 50).Select(s => new Match(s).CurrentPlayer).Distinct(),
                Is.EquivalentTo(new[] { 0, 1 }));

        [Test]
        public void 同じ月なら獲得して続ける()
        {
            var match = new Match(1);
            var player = match.CurrentPlayer;
            var pair = FindPair(match);
            var result = Play(match, pair);
            Assert.That(result.Matched, Is.True);
            Assert.That(match.CurrentPlayer, Is.EqualTo(player));
            Assert.That(match.Players[player].Captured.Count, Is.EqualTo(2));
            Assert.That(match.IsTaken(pair.a) && match.IsTaken(pair.b), Is.True);
            Assert.That(match.Remaining, Is.EqualTo(46));
        }

        [Test]
        public void 違う月なら裏に戻って交代する()
        {
            var match = new Match(1);
            var player = match.CurrentPlayer;
            var result = Play(match, FindMismatch(match));
            Assert.That(result.Matched, Is.False);
            Assert.That(match.CurrentPlayer, Is.EqualTo(1 - player));
            Assert.That(match.FaceDownPositions().Count(), Is.EqualTo(48));
            Assert.That(match.Players.Sum(p => p.Captured.Count), Is.Zero);
        }

        [Test]
        public void 同じ札_獲得済みの札_範囲外はめくれない()
        {
            var match = new Match(1);
            var pair = FindPair(match);
            Assert.That(match.Flip(-1), Is.False);
            Assert.That(match.Flip(48), Is.False);
            match.Flip(pair.a);
            Assert.That(match.Flip(pair.a), Is.False);
            Assert.That(match.Phase, Is.EqualTo(MatchPhase.WaitingSecond));
            match.Flip(pair.b);
            match.Resolve();
            Assert.That(match.Flip(pair.a), Is.False);
        }

        [Test]
        public void 判定待ちの間は3枚目をめくれない()
        {
            var match = new Match(1);
            var (a, b) = FindMismatch(match);
            match.Flip(a);
            match.Flip(b);
            Assert.That(match.Flip(match.FaceDownPositions().First()), Is.False);
            Assert.That(match.Phase, Is.EqualTo(MatchPhase.Resolving));
        }

        [Test]
        public void 二枚めくる前に判定はできない() =>
            Assert.Throws<InvalidOperationException>(() => new Match(1).Resolve());

        [Test]
        public void すべて取ると終了し_得点は役の合計と一致する()
        {
            var match = new Match(3);
            var player = match.CurrentPlayer;
            while (match.Phase != MatchPhase.Finished)
            {
                Assert.That(match.Outcome, Is.EqualTo(MatchOutcome.Undecided));
                Play(match, FindPair(match));
            }
            Assert.That(match.Remaining, Is.Zero);
            Assert.That(match.Players[player].Score, Is.EqualTo(61));
            Assert.That(match.Players[1 - player].Score, Is.Zero);
            Assert.That(match.Outcome,
                Is.EqualTo(player == 0 ? MatchOutcome.FirstSeatWins : MatchOutcome.SecondSeatWins));
            Assert.That(match.Flip(0), Is.False);
        }

        [Test]
        public void 新しい役だけが知らされる()
        {
            var state = new PlayerState();
            var crane = Deck.WithTrait(CardTrait.Crane);
            var curtain = Deck.WithTrait(CardTrait.Curtain);
            var moon = Deck.WithTrait(CardTrait.Moon);
            var phoenix = Deck.WithTrait(CardTrait.Phoenix);
            var sake = Deck.WithTrait(CardTrait.Sake);

            Assert.That(state.Capture(crane, curtain), Is.Empty);
            Assert.That(state.Capture(moon, sake).Select(y => y.Type), Is.EquivalentTo(
                new[] { YakuType.Sanko, YakuType.HanamiDeIppai, YakuType.TsukimiDeIppai }));
            Assert.That(state.Score, Is.EqualTo(15));

            // 三光（5点）は四光（8点）に置き換わる
            Assert.That(state.Capture(phoenix).Select(y => y.Type), Is.EqualTo(new[] { YakuType.Shiko }));
            Assert.That(state.Score, Is.EqualTo(18));
        }

        [TestCase(5, 3, MatchOutcome.FirstSeatWins)]
        [TestCase(3, 5, MatchOutcome.SecondSeatWins)]
        [TestCase(5, 5, MatchOutcome.Draw)]
        [TestCase(0, 0, MatchOutcome.Draw)]
        public void 勝敗(int first, int second, MatchOutcome expected) =>
            Assert.That(Match.Judge(first, second), Is.EqualTo(expected));
    }
}
