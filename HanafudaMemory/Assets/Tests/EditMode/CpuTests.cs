using System;
using System.Linq;
using Hanafuda.Core;
using NUnit.Framework;

namespace Hanafuda.Tests
{
    public class CpuTests
    {
        private static Match PlayToEnd(CpuLevel first, CpuLevel second, int seed)
        {
            var match = new Match(seed);
            var cpus = new[] { new CpuPlayer(first, seed * 2 + 1), new CpuPlayer(second, seed * 2 + 2) };
            for (var turn = 0; match.Phase != MatchPhase.Finished; turn++)
            {
                Assert.That(turn, Is.LessThan(5000), "対戦が終わらない");
                var cpu = cpus[match.CurrentPlayer];
                var captured = match.Players[match.CurrentPlayer].Captured;

                var a = cpu.ChooseFirst(match.FaceDownPositions().ToList(), captured);
                Assert.That(match.Flip(a), Is.True);
                foreach (var c in cpus) c.Observe(a, match.CardAt(a));

                var b = cpu.ChooseSecond(match.CardAt(a), match.FaceDownPositions().ToList(), captured);
                Assert.That(match.Flip(b), Is.True);
                foreach (var c in cpus) c.Observe(b, match.CardAt(b));

                if (!match.Resolve().Matched) continue;
                foreach (var c in cpus) { c.Forget(a); c.Forget(b); }
            }
            return match;
        }

        // 席の有利不利を消すため、半分ずつ席を入れ替える
        private static int Wins(CpuLevel level, CpuLevel opponent, int games) =>
            Enumerable.Range(0, games).Count(i => i % 2 == 0
                ? PlayToEnd(level, opponent, i).Outcome == MatchOutcome.FirstSeatWins
                : PlayToEnd(opponent, level, i).Outcome == MatchOutcome.SecondSeatWins);

        [Test]
        public void 強は弱に100回中70回以上勝つ()
        {
            var wins = Wins(CpuLevel.Strong, CpuLevel.Weak, 100);
            TestContext.WriteLine($"強 対 弱: {wins}勝/100");
            Assert.That(wins, Is.GreaterThanOrEqualTo(70));
        }

        [Test]
        public void 強さの順に勝ちやすい()
        {
            var normal = Wins(CpuLevel.Normal, CpuLevel.Weak, 400);
            var strong = Wins(CpuLevel.Strong, CpuLevel.Normal, 400);
            TestContext.WriteLine($"中 対 弱: {normal}勝/400、強 対 中: {strong}勝/400");
            Assert.That(normal, Is.GreaterThan(200));
            Assert.That(strong, Is.GreaterThan(200));
        }

        [TestCase(CpuLevel.Weak)]
        [TestCase(CpuLevel.Normal)]
        [TestCase(CpuLevel.Strong)]
        public void めくられていない札は当てられない(CpuLevel level)
        {
            // 何も見ていない CPU が1回目で揃える割合は、偶然（3/47＝約6.4%）と同じになる
            var hits = Enumerable.Range(0, 4000).Count(seed =>
            {
                var match = new Match(seed);
                var cpu = new CpuPlayer(level, seed + 100000);
                var none = Array.Empty<Card>();
                var a = cpu.ChooseFirst(match.FaceDownPositions().ToList(), none);
                match.Flip(a);
                match.Flip(cpu.ChooseSecond(match.CardAt(a), match.FaceDownPositions().ToList(), none));
                return match.Resolve().Matched;
            });
            Assert.That(hits / 4000.0, Is.EqualTo(3 / 47.0).Within(0.02));
        }
    }
}
