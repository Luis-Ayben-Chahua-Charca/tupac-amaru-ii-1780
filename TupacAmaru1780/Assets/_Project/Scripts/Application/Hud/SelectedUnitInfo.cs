using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Units;

namespace TupacAmaru.Core.Hud
{
    /// <summary>
    /// Lo que el panel Z4 muestra de la unidad seleccionada (13_Wireframes §4): una foto en el momento del cambio. De una unidad propia
    /// trae todo; de una enemiga visible, <b>solo estadísticas</b> (tipo, bando, PV, ataque, defensa, movimiento y alcance): el movimiento
    /// restante, la visión y el equipo quedan en <c>null</c> para que la vista no pueda mostrarlos por error. El equipo (equipamiento,
    /// montura o animal y profesión) llega con #32 (decisión 26-11, P6): sus nombres son <c>item.&lt;id&gt;</c> y <c>profession.&lt;id&gt;</c>.
    /// </summary>
    public sealed class SelectedUnitInfo
    {
        public SelectedUnitInfo(
            UnitId id, string definitionId, Faction side, bool isOwn, int hp, int maxHp, int attack, int defense, Fixed4 movement,
            int range, Fixed4? movementLeft, int? vision, string equipmentId = null, string mountId = null, string professionId = null,
            SupplyInfo supply = null)
        {
            Supply = supply;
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
            EquipmentId = equipmentId;
            MountId = mountId;
            ProfessionId = professionId;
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

        /// <summary>Equipamiento que lleva (<c>item.&lt;id&gt;</c>); <c>null</c> si no lleva o si es enemiga.</summary>
        public string EquipmentId { get; }

        /// <summary>Montura o animal de carga (<c>item.&lt;id&gt;</c>); <c>null</c> si no lleva o si es enemiga.</summary>
        public string MountId { get; }

        /// <summary>Profesión (<c>profession.&lt;id&gt;</c>); <c>null</c> si no tiene o si es enemiga.</summary>
        public string ProfessionId { get; }

        /// <summary>Ración, abandono y estados (#30); <c>null</c> si es enemiga o si no consume raciones (líderes).</summary>
        public SupplyInfo Supply { get; }
    }
}
