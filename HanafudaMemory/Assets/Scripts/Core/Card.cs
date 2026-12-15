namespace Hanafuda.Core
{
    public enum CardKind { Hikari, Tane, Tanzaku, Kasu }

    /// <summary>役の判定に使う印。</summary>
    public enum CardTrait
    {
        None, Crane, Curtain, Moon, Rain, Phoenix, Sake, Boar, Deer, Butterfly, RedPoem, BluePoem
    }

    public sealed class Card
    {
        public int Id { get; }
        public int Month { get; }
        public CardKind Kind { get; }
        public CardTrait Trait { get; }
        public string Name { get; }
        public string ImageName { get; }

        internal Card(int id, int month, CardKind kind, CardTrait trait, string name, string imageName)
        {
            Id = id;
            Month = month;
            Kind = kind;
            Trait = trait;
            Name = name;
            ImageName = imageName;
        }

        public override string ToString() => Name;
    }
}
