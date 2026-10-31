using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Core.Hud
{
    /// <summary>
    /// Lo que el panel Z4 muestra de la unidad seleccionada (13_Wireframes §4): una foto en el momento del cambio. De una unidad propia
    /// trae todo; de una enemiga visible, <b>solo estadísticas</b> (tipo, bando, PV, ataque, defensa, movimiento y alcance): el movimiento
    /// restante y la visión quedan en <c>null</c> para que la vista no pueda mostrarlos por error.
    /// </summary>
    public sealed class SelectedUnitInfo
    {
        public SelectedUnitInfo(
            UnitId id, string definitionId, Faction side, bool isOwn, int hp, int maxHp, int attack, int defense, Fixed4 movement,
            int range, Fixed4? movementLeft, int? vision)
        {
            Id = id;
            DefinitionId = definitionId;
            Side = side;
            IsOwn = isOwn;
            Hp = hp;
            MaxHp = maxHp;
            Attack = attack;
            Defense = defense;
            Movement = movement;
            Range = range;
            MovementLeft = movementLeft;
            Vision = vision;
        }

        public UnitId Id { get; }

        /// <summary>El <c>id</c> de la definición: la clave del nombre es <c>unit.&lt;id&gt;</c> (04_Guion §12.13).</summary>
        public string DefinitionId { get; }

        public Faction Side { get; }

        /// <summary>La unidad es del bando del jugador.</summary>
        public bool IsOwn { get; }

        public int Hp { get; }

        public int MaxHp { get; }

        public int Attack { get; }

        public int Defense { get; }

        /// <summary>Movimiento total por turno (base + equipo).</summary>
        public Fixed4 Movement { get; }

        public int Range { get; }

        /// <summary>Movimiento que le queda este turno; <c>null</c> en una unidad enemiga.</summary>
        public Fixed4? MovementLeft { get; }

        /// <summary>Visión en casillas; <c>null</c> en una unidad enemiga.</summary>
        public int? Vision { get; }
    }
}
