using System;
using System.Linq;
using Hanafuda.Core;
using NUnit.Framework;

namespace Hanafuda.Tests
{
    public class DeckTests
    {
        [Test]
        public void 札は48枚で各月4枚()
        {
            Assert.That(Deck.All.Count, Is.EqualTo(48));
            Assert.That(Deck.All.Select(c => c.Id), Is.EqualTo(Enumerable.Range(0, 48)));
            foreach (var month in Enumerable.Range(1, 12))
                Assert.That(Deck.All.Count(c => c.Month == month), Is.EqualTo(4), $"{month}月");
        }

        [TestCase(CardKind.Hikari, 5)]
        [TestCase(CardKind.Tane, 9)]
        [TestCase(CardKind.Tanzaku, 10)]
        [TestCase(CardKind.Kasu, 24)]
        public void 種類ごとの枚数(CardKind kind, int expected) =>
            Assert.That(Deck.All.Count(c => c.Kind == kind), Is.EqualTo(expected));

        [Test]
        public void 画像名は重複せず実物がある()
        {
            Assert.That(Deck.All.Select(c => c.ImageName).Distinct().Count(), Is.EqualTo(48));
            foreach (var card in Deck.All)
                Assert.That(UnityEngine.Resources.Load<UnityEngine.Sprite>("Cards/" + card.ImageName) != null, card.Name);
        }

        [Test]
        public void 混ぜても48枚すべて残り_種が違えば並びが変わる()
        {
            var a = Deck.Shuffled(new Random(1));
            var b = Deck.Shuffled(new Random(2));
            Assert.That(a, Is.EquivalentTo(Deck.All));
            Assert.That(a, Is.Not.EqualTo(b));
        }
    }
}
