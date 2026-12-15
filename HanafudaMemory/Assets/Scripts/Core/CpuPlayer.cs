using System;
using System.Collections.Generic;
using System.Linq;

namespace Hanafuda.Core
{
    public enum CpuLevel { Weak, Normal, Strong }

    /// <summary>
    /// CPU の記憶と判断。場の絵柄は <see cref="Observe"/> で渡された札しか知らない。
    /// </summary>
    public sealed class CpuPlayer
    {
        private readonly Random random;
        private readonly Dictionary<int, Card> memory = new Dictionary<int, Card>();

        public CpuLevel Level { get; }

        public CpuPlayer(CpuLevel level, int seed)
        {
            Level = level;
            random = new Random(seed);
        }

        private double MemoryRate =>
            Level == CpuLevel.Weak ? 0.2 : Level == CpuLevel.Normal ? 0.5 : 0.9;

        /// <summary>表になった札を見る。強さに応じた割合で覚える。</summary>
        public void Observe(int position, Card card)
        {
            if (random.NextDouble() < MemoryRate) memory[position] = card;
        }

        /// <summary>獲得されて場から無くなった札を忘れる。</summary>
        public void Forget(int position) => memory.Remove(position);

        /// <summary>1枚目を選ぶ。覚えている組があれば、その片方を返す。</summary>
        public int ChooseFirst(IReadOnlyList<int> faceDown, IReadOnlyList<Card> captured)
        {
            var known = Known(faceDown);
            var pairs = (from a in known
                         from b in known
                         where a < b && memory[a].Month == memory[b].Month
                         select (a, b)).ToList();
            if (pairs.Count > 0)
            {
                return Level == CpuLevel.Strong
                    ? pairs.OrderByDescending(p => Value(captured, memory[p.a], memory[p.b])).First().a
                    : pairs[0].a;
            }
            return PickUnknown(faceDown);
        }

        /// <summary>2枚目を選ぶ。1枚目と同じ月の札を覚えていれば、それを返す。</summary>
        public int ChooseSecond(Card first, IReadOnlyList<int> faceDown, IReadOnlyList<Card> captured)
        {
            var partners = Known(faceDown).Where(p => memory[p].Month == first.Month).ToList();
            if (partners.Count > 0)
            {
                return Level == CpuLevel.Strong
                    ? partners.OrderByDescending(p => Value(captured, first, memory[p])).First()
                    : partners[0];
            }
            return PickUnknown(faceDown);
        }

        private List<int> Known(IEnumerable<int> faceDown) =>
            faceDown.Where(memory.ContainsKey).OrderBy(p => p).ToList();

        private int PickUnknown(IReadOnlyList<int> faceDown)
        {
            var unknown = faceDown.Where(p => !memory.ContainsKey(p)).ToList();
            var candidates = unknown.Count > 0 ? unknown : faceDown.ToList();
            return candidates[random.Next(candidates.Count)];
        }

        private static double Value(IReadOnlyList<Card> captured, Card a, Card b)
        {
            var gained = Yaku.Score(captured.Append(a).Append(b)) - Yaku.Score(captured);
            return gained * 10 + Closeness(a) + Closeness(b);
        }

        /// <summary>役への近さ。点の高い役に使う札ほど大きい。</summary>
        private static double Closeness(Card card)
        {
            switch (card.Trait)
            {
                case CardTrait.Sake:
                case CardTrait.Curtain:
                case CardTrait.Moon: return 4;
                case CardTrait.Crane:
                case CardTrait.Phoenix: return 3;
                case CardTrait.None: return card.Kind == CardKind.Kasu ? 0.3 : 1;
                default: return 2;
            }
        }
    }
}
