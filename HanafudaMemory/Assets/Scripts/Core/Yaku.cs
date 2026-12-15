using System.Collections.Generic;
using System.Linq;

namespace Hanafuda.Core
{
    public enum YakuType
    {
        Goko, Shiko, AmeShiko, Sanko, HanamiDeIppai, TsukimiDeIppai,
        InoShikaCho, Akatan, Aotan, Tane, Tan, Kasu
    }

    public readonly struct YakuResult
    {
        public YakuType Type { get; }
        public int Points { get; }

        public YakuResult(YakuType type, int points)
        {
            Type = type;
            Points = points;
        }
    }

    /// <summary>役の名前、点、成立条件と見本の札。</summary>
    public sealed class YakuInfo
    {
        public YakuType Type { get; }
        public string Name { get; }
        public int Points { get; }
        public string Description { get; }
        public IReadOnlyList<Card> Cards { get; }

        internal YakuInfo(YakuType type, string name, int points, string description, IEnumerable<Card> cards)
        {
            Type = type;
            Name = name;
            Points = points;
            Description = description;
            Cards = cards.ToArray();
        }
    }

    public static class Yaku
    {
        public const int TaneCount = 5;
        public const int TanCount = 5;
        public const int KasuCount = 10;

        private static readonly CardTrait[] DryLights =
            { CardTrait.Crane, CardTrait.Curtain, CardTrait.Moon, CardTrait.Phoenix };

        private static readonly CardTrait[] InoShikaCho =
            { CardTrait.Boar, CardTrait.Deer, CardTrait.Butterfly };

        /// <summary>すべての役。並びは <see cref="YakuType"/> と同じ。</summary>
        public static IReadOnlyList<YakuInfo> Catalog { get; } = new[]
        {
            new YakuInfo(YakuType.Goko, "五光", 10, "光の札5枚すべて", OfKind(CardKind.Hikari)),
            new YakuInfo(YakuType.Shiko, "四光", 8, "柳を除く光の札4枚", OfTraits(DryLights)),
            new YakuInfo(YakuType.AmeShiko, "雨四光", 7, "柳を含む光の札4枚",
                OfTraits(CardTrait.Rain, CardTrait.Crane, CardTrait.Curtain, CardTrait.Moon)),
            new YakuInfo(YakuType.Sanko, "三光", 5, "柳を除く光の札3枚",
                OfTraits(CardTrait.Crane, CardTrait.Curtain, CardTrait.Moon)),
            new YakuInfo(YakuType.HanamiDeIppai, "花見で一杯", 5, "桜に幕、菊に盃",
                OfTraits(CardTrait.Curtain, CardTrait.Sake)),
            new YakuInfo(YakuType.TsukimiDeIppai, "月見で一杯", 5, "芒に月、菊に盃",
                OfTraits(CardTrait.Moon, CardTrait.Sake)),
            new YakuInfo(YakuType.InoShikaCho, "猪鹿蝶", 5, "萩に猪、紅葉に鹿、牡丹に蝶", OfTraits(InoShikaCho)),
            new YakuInfo(YakuType.Akatan, "赤短", 5, "松・梅・桜の短冊", OfTrait(CardTrait.RedPoem)),
            new YakuInfo(YakuType.Aotan, "青短", 5, "牡丹・菊・紅葉の短冊", OfTrait(CardTrait.BluePoem)),
            new YakuInfo(YakuType.Tane, "タネ", 1, "タネの札5枚。1枚増えるごとに＋1点",
                OfKind(CardKind.Tane).Take(TaneCount)),
            new YakuInfo(YakuType.Tan, "タン", 1, "短冊の札5枚。1枚増えるごとに＋1点",
                OfKind(CardKind.Tanzaku).Take(TanCount)),
            new YakuInfo(YakuType.Kasu, "カス", 1, "カスの札10枚。1枚増えるごとに＋1点",
                OfKind(CardKind.Kasu).Take(KasuCount)),
        };

        public static YakuInfo Info(YakuType type) => Catalog[(int)type];

        /// <summary>獲得札で成立している役をすべて返す。光の役は最も高い1つだけ。</summary>
        public static List<YakuResult> Evaluate(IEnumerable<Card> captured)
        {
            var cards = captured.ToList();
            var traits = new HashSet<CardTrait>(cards.Select(c => c.Trait));
            var results = new List<YakuResult>();

            void Add(YakuType type, int bonus = 0) => results.Add(new YakuResult(type, Info(type).Points + bonus));

            void AddCounted(YakuType type, CardKind kind, int required)
            {
                var count = cards.Count(c => c.Kind == kind);
                if (count >= required) Add(type, count - required);
            }

            var dry = DryLights.Count(traits.Contains);
            var rain = traits.Contains(CardTrait.Rain);
            if (dry == 4 && rain) Add(YakuType.Goko);
            else if (dry == 4) Add(YakuType.Shiko);
            else if (dry == 3 && rain) Add(YakuType.AmeShiko);
            else if (dry == 3) Add(YakuType.Sanko);

            var sake = traits.Contains(CardTrait.Sake);
            if (sake && traits.Contains(CardTrait.Curtain)) Add(YakuType.HanamiDeIppai);
            if (sake && traits.Contains(CardTrait.Moon)) Add(YakuType.TsukimiDeIppai);
            if (InoShikaCho.All(traits.Contains)) Add(YakuType.InoShikaCho);
            if (cards.Count(c => c.Trait == CardTrait.RedPoem) == 3) Add(YakuType.Akatan);
            if (cards.Count(c => c.Trait == CardTrait.BluePoem) == 3) Add(YakuType.Aotan);

            AddCounted(YakuType.Tane, CardKind.Tane, TaneCount);
            AddCounted(YakuType.Tan, CardKind.Tanzaku, TanCount);
            AddCounted(YakuType.Kasu, CardKind.Kasu, KasuCount);
            return results;
        }

        public static int Score(IEnumerable<Card> captured) => Evaluate(captured).Sum(r => r.Points);

        private static IEnumerable<Card> OfKind(CardKind kind) => Deck.All.Where(c => c.Kind == kind);
        private static IEnumerable<Card> OfTrait(CardTrait trait) => Deck.All.Where(c => c.Trait == trait);
        private static IEnumerable<Card> OfTraits(params CardTrait[] traits) => traits.Select(Deck.WithTrait);
    }
}
