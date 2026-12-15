using System;
using System.Collections.Generic;
using System.Linq;

namespace Hanafuda.Core
{
    /// <summary>花札48枚の定義。</summary>
    public static class Deck
    {
        public const int Size = 48;

        public static IReadOnlyList<Card> All { get; } = Build();

        public static Card WithTrait(CardTrait trait) => All.First(c => c.Trait == trait);

        public static Card[] Shuffled(Random random)
        {
            var cards = All.ToArray();
            for (var i = cards.Length - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                (cards[i], cards[j]) = (cards[j], cards[i]);
            }
            return cards;
        }

        private static IReadOnlyList<Card> Build()
        {
            var cards = new List<Card>(Size);

            void Add(int month, CardKind kind, string name, CardTrait trait = CardTrait.None, int number = 0)
            {
                var image = $"m{month:00}_{kind.ToString().ToLowerInvariant()}" + (number > 0 ? $"_{number}" : "");
                cards.Add(new Card(cards.Count, month, kind, trait, name, image));
            }

            void AddKasu(int month, string flower, int count)
            {
                for (var i = 1; i <= count; i++) Add(month, CardKind.Kasu, flower + "のカス", CardTrait.None, i);
            }

            Add(1, CardKind.Hikari, "松に鶴", CardTrait.Crane);
            Add(1, CardKind.Tanzaku, "松に赤短", CardTrait.RedPoem);
            AddKasu(1, "松", 2);

            Add(2, CardKind.Tane, "梅に鶯");
            Add(2, CardKind.Tanzaku, "梅に赤短", CardTrait.RedPoem);
            AddKasu(2, "梅", 2);

            Add(3, CardKind.Hikari, "桜に幕", CardTrait.Curtain);
            Add(3, CardKind.Tanzaku, "桜に赤短", CardTrait.RedPoem);
            AddKasu(3, "桜", 2);

            Add(4, CardKind.Tane, "藤に不如帰");
            Add(4, CardKind.Tanzaku, "藤に短冊");
            AddKasu(4, "藤", 2);

            Add(5, CardKind.Tane, "菖蒲に八橋");
            Add(5, CardKind.Tanzaku, "菖蒲に短冊");
            AddKasu(5, "菖蒲", 2);

            Add(6, CardKind.Tane, "牡丹に蝶", CardTrait.Butterfly);
            Add(6, CardKind.Tanzaku, "牡丹に青短", CardTrait.BluePoem);
            AddKasu(6, "牡丹", 2);

            Add(7, CardKind.Tane, "萩に猪", CardTrait.Boar);
            Add(7, CardKind.Tanzaku, "萩に短冊");
            AddKasu(7, "萩", 2);

            Add(8, CardKind.Hikari, "芒に月", CardTrait.Moon);
            Add(8, CardKind.Tane, "芒に雁");
            AddKasu(8, "芒", 2);

            Add(9, CardKind.Tane, "菊に盃", CardTrait.Sake);
            Add(9, CardKind.Tanzaku, "菊に青短", CardTrait.BluePoem);
            AddKasu(9, "菊", 2);

            Add(10, CardKind.Tane, "紅葉に鹿", CardTrait.Deer);
            Add(10, CardKind.Tanzaku, "紅葉に青短", CardTrait.BluePoem);
            AddKasu(10, "紅葉", 2);

            Add(11, CardKind.Hikari, "柳に小野道風", CardTrait.Rain);
            Add(11, CardKind.Tane, "柳に燕");
            Add(11, CardKind.Tanzaku, "柳に短冊");
            AddKasu(11, "柳", 1);

            Add(12, CardKind.Hikari, "桐に鳳凰", CardTrait.Phoenix);
            AddKasu(12, "桐", 3);

            return cards;
        }
    }
}
