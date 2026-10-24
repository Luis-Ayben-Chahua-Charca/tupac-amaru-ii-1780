using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Units
{
    /// <summary>
    /// Estadísticas finales de una unidad compuesta: base + equipamiento + montura + profesión. Es el resultado de
    /// <see cref="UnitStatsCalculator"/>, el único lugar donde se suman (11_TDD §6.3). Ninguna es negativa.
    /// </summary>
    public readonly struct UnitStats : IEquatable<UnitStats>
    {
        public int Hp { get; }
        public int Attack { get; }
        public int Defense { get; }
        public Fixed4 Movement { get; }
        public int Vision { get; }
        public int Range { get; }

        public UnitStats(int hp, int attack, int defense, Fixed4 movement, int vision, int range)
        {
            Hp = hp;
            Attack = attack;
            Defense = defense;
            Movement = movement;
            Vision = vision;
            Range = range;
        }

        public bool Equals(UnitStats other) =>
            Hp == other.Hp && Attack == other.Attack && Defense == other.Defense &&
            Movement == other.Movement && Vision == other.Vision && Range == other.Range;

        public override bool Equals(object obj) => obj is UnitStats other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = Hp;
                hash = (hash * 397) ^ Attack;
                hash = (hash * 397) ^ Defense;
                hash = (hash * 397) ^ Movement.Quarters;
                hash = (hash * 397) ^ Vision;
                return (hash * 397) ^ Range;
            }
        }

        public override string ToString() =>
            $"PV {Hp} · Atq {Attack} · Def {Defense} · Mov {Movement} · Vis {Vision} · Rango {Range}";
    }
}
