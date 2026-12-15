using System.Collections.Generic;
using System.Linq;
using Hanafuda.Core;
using NUnit.Framework;
using T = Hanafuda.Core.CardTrait;
using Y = Hanafuda.Core.YakuType;

namespace Hanafuda.Tests
{
    public class YakuTests
    {
        private static Card[] Traits(params T[] traits) => traits.Select(Deck.WithTrait).ToArray();

        private static Card[] Poems(T trait, int count) => Deck.All.Where(c => c.Trait == trait).Take(count).ToArray();

        // ほかの役が混ざらないよう、印の無い札を優先して取る
        private static Card[] Plain(CardKind kind, int count) =>
            Deck.All.Where(c => c.Kind == kind).OrderBy(c => c.Trait == T.None ? 0 : 1).Take(count).ToArray();

        private static void AssertYaku(IEnumerable<Card> cards, params (Y type, int points)[] expected) =>
            Assert.That(Yaku.Evaluate(cards).Select(r => (r.Type, r.Points)), Is.EquivalentTo(expected));

        [Test] public void 札が無ければ役も無い() => AssertYaku(new Card[0]);

        [Test] public void 五光() => AssertYaku(Traits(T.Crane, T.Curtain, T.Moon, T.Phoenix, T.Rain), (Y.Goko, 10));

        [Test] public void 四光() => AssertYaku(Traits(T.Crane, T.Curtain, T.Moon, T.Phoenix), (Y.Shiko, 8));

        [TestCase(T.Crane, T.Curtain, T.Moon)]
        [TestCase(T.Crane, T.Curtain, T.Phoenix)]
        [TestCase(T.Crane, T.Moon, T.Phoenix)]
        [TestCase(T.Curtain, T.Moon, T.Phoenix)]
        public void 三光と雨四光(T a, T b, T c)
        {
            AssertYaku(Traits(a, b, c), (Y.Sanko, 5));
            AssertYaku(Traits(a, b, c, T.Rain), (Y.AmeShiko, 7));
        }

        [Test] public void 柳を含む光3枚は役にならない() => AssertYaku(Traits(T.Crane, T.Curtain, T.Rain));

        [Test] public void 光2枚は役にならない() => AssertYaku(Traits(T.Crane, T.Phoenix));

        [Test]
        public void 花見で一杯()
        {
            AssertYaku(Traits(T.Curtain, T.Sake), (Y.HanamiDeIppai, 5));
            AssertYaku(Traits(T.Curtain));
            AssertYaku(Traits(T.Sake, T.Crane));
        }

        [Test]
        public void 月見で一杯()
        {
            AssertYaku(Traits(T.Moon, T.Sake), (Y.TsukimiDeIppai, 5));
            AssertYaku(Traits(T.Moon));
        }

        [Test]
        public void 猪鹿蝶()
        {
            AssertYaku(Traits(T.Boar, T.Deer, T.Butterfly), (Y.InoShikaCho, 5));
            AssertYaku(Traits(T.Boar, T.Deer));
            AssertYaku(Traits(T.Boar, T.Butterfly));
            AssertYaku(Traits(T.Deer, T.Butterfly));
        }

        [Test]
        public void 赤短()
        {
            AssertYaku(Poems(T.RedPoem, 3), (Y.Akatan, 5));
            AssertYaku(Poems(T.RedPoem, 2));
            AssertYaku(Poems(T.RedPoem, 2).Concat(Poems(T.BluePoem, 1)));
        }

        [Test]
        public void 青短()
        {
            AssertYaku(Poems(T.BluePoem, 3), (Y.Aotan, 5));
            AssertYaku(Poems(T.BluePoem, 2));
            AssertYaku(Poems(T.BluePoem, 2).Concat(Poems(T.RedPoem, 1)));
        }

        [Test]
        public void タネ()
        {
            AssertYaku(Plain(CardKind.Tane, 4));
            AssertYaku(Plain(CardKind.Tane, 5), (Y.Tane, 1));
            AssertYaku(Plain(CardKind.Tane, 6), (Y.Tane, 2));
            AssertYaku(Plain(CardKind.Tane, 9), (Y.Tane, 5), (Y.InoShikaCho, 5));
        }

        [Test]
        public void タン()
        {
            AssertYaku(Plain(CardKind.Tanzaku, 4));
            AssertYaku(Plain(CardKind.Tanzaku, 5), (Y.Tan, 1));
            AssertYaku(Plain(CardKind.Tanzaku, 6), (Y.Tan, 2));
            AssertYaku(Plain(CardKind.Tanzaku, 10), (Y.Tan, 6), (Y.Akatan, 5), (Y.Aotan, 5));
        }

        [Test]
        public void カス()
        {
            AssertYaku(Plain(CardKind.Kasu, 9));
            AssertYaku(Plain(CardKind.Kasu, 10), (Y.Kasu, 1));
            AssertYaku(Plain(CardKind.Kasu, 11), (Y.Kasu, 2));
            AssertYaku(Plain(CardKind.Kasu, 24), (Y.Kasu, 15));
        }

        [Test]
        public void 菊に盃はカスに数えない() =>
            AssertYaku(Plain(CardKind.Kasu, 9).Concat(Traits(T.Sake)));

        [Test]
        public void 全札なら光は五光だけを数え_ほかは重ねる()
        {
            AssertYaku(Deck.All, (Y.Goko, 10), (Y.HanamiDeIppai, 5), (Y.TsukimiDeIppai, 5), (Y.InoShikaCho, 5),
                (Y.Akatan, 5), (Y.Aotan, 5), (Y.Tane, 5), (Y.Tan, 6), (Y.Kasu, 15));
            Assert.That(Yaku.Score(Deck.All), Is.EqualTo(61));
        }

        [Test]
        public void 一覧の見本の札で_その役が一覧どおりの点で成立する()
        {
            Assert.That(Yaku.Catalog.Count, Is.EqualTo(12));
            foreach (var info in Yaku.Catalog)
            {
                Assert.That(Yaku.Info(info.Type), Is.SameAs(info));
                Assert.That(Yaku.Evaluate(info.Cards).Select(r => (r.Type, r.Points)),
                    Does.Contain((info.Type, info.Points)), info.Name);
            }
        }
    }
}
