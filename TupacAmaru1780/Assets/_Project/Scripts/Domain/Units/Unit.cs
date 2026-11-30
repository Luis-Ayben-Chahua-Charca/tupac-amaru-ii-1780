using System;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Config;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Units
{
    /// <summary>
    /// Unidad mínima de la partida (US-04): quién es, de qué bando, dónde está, cómo está compuesta y si ya tiene
    /// órdenes este turno. El estado completo de 11_TDD §6.3 (actividad, suministro, ocultación, banderas del turno)
    /// llega con US-05 (movimiento restante) y US-08. La casilla la cambia solo <see cref="UnitRoster"/>, que mantiene el índice por casilla
    /// (I23); la composición solo cambia por <see cref="TryEquip"/> y <see cref="TryAssignProfession"/>, que la validan.
    /// </summary>
    public sealed class Unit
    {
        private readonly UnitCatalog _catalog;

        public UnitId Id { get; }

        /// <summary>Id de datos de la <c>UnitDefinition</c>: comunero, soldado de línea…</summary>
        public string DefinitionId { get; }

        public Faction Side { get; }

        public HexCoord Position { get; internal set; }

        public UnitLoadout Loadout { get; private set; }

        public int Hp { get; }

        /// <summary>Ya recibió una orden este turno. Lo activa el sistema de órdenes (US-05) y se limpia al empezar el turno.</summary>
        public bool HasOrders { get; set; }

        /// <summary>
        /// Movimiento que le queda este turno (11_TDD §6.3). Lo gasta <c>CommandExecutor</c> al mover; se restaura con
        /// <see cref="ResetTurnState"/>. Una unidad puede mover varias veces mientras le quede (decisión 25-10).
        /// </summary>
        public Fixed4 MovementLeft { get; internal set; }

        /// <summary>
        /// Ocupada: trabaja o fabrica (11_TDD §6.6). Una unidad Ocupada no puede equipar ni desequipar: primero deja el trabajo
        /// (03_Balance §4, decisión 26-11). La marcan la orden de fabricación (#32) y el trabajo en bucle (#9).
        /// </summary>
        public bool IsBusy { get; set; }

        /// <summary>Razón con la que se rechaza cualquier orden de una unidad Ocupada (parte «Ocupada» de TC-CMD-02; 04 §12.18).</summary>
        public const string BusyReason = "unit.busy";

        /// <summary>Cambios de equipo hechos este turno (03_Balance §4: <c>equipChangesPerTurn</c>); vuelve a 0 al empezar el turno.</summary>
        public int EquipChangesThisTurn { get; private set; }

        /// <summary>
        /// Raciones que lleva consigo (su carga), con tope <c>rationCapacity</c> (8, 03_Balance §7.1). La llenan la caza, la recolección, el
        /// forrajeo y el abastecimiento del mando; la gastan el consumo Desplegado (paso 1e) y la marcha forzada (#30).
        /// </summary>
        public Fixed4 Rations { get; internal set; }

        /// <summary>Abandono acumulado (03_Balance §7.2): sube en el paso 1f y vuelve a 0 solo con raciones del mando (#30).</summary>
        public int Abandonment { get; internal set; }

        /// <summary>Pueblo de origen: pierde cupo si la unidad se retira (I8, TC-ACT-07). <c>null</c> = se retira sin tocar ningún cupo.</summary>
        public SettlementId? OriginSettlement { get; set; }

        /// <summary>Forrajeando este turno (11_TDD §6.3): no puede moverse; se resuelve en el paso 3 y se limpia en 1h.</summary>
        public bool IsForaging { get; internal set; }

        /// <summary>Terminó el turno anterior forrajeando: +1 de abandono en el paso 1f (11_TDD §6.1).</summary>
        public bool ForagedLastTurn { get; internal set; }

        /// <summary>Terminó el turno anterior Sin víveres: +1 de abandono en el paso 1f.</summary>
        public bool StarvedLastTurn { get; internal set; }

        /// <summary>Ya se abasteció en el Depósito este turno (1 vez por turno, 03_Balance §7.1).</summary>
        public bool ResuppliedThisTurn { get; internal set; }

        /// <summary>Ya hizo marcha forzada este turno.</summary>
        public bool ForcedMarchThisTurn { get; internal set; }

        /// <summary>Montó este turno: no puede desmontar hasta el turno siguiente (decisión del humano, 29-11, Q16; #34).</summary>
        public bool MountedThisTurn { get; internal set; }

        /// <summary>
        /// En el paso 1e la reserva no alcanzó para alimentarla aunque estaba en la base (TC-RAT-11): este turno cuenta como Sin víveres.
        /// </summary>
        public bool ShortOfReserve { get; internal set; }

        /// <summary>
        /// Empezó el turno Sin víveres (se fija en el paso 1e): solo entonces se mueve 1 casilla por turno. No se recalcula a mitad de turno,
        /// salvo al Abastecerse (03_Balance §6.2, decisión del humano, 28-11, Q13).
        /// </summary>
        public bool StartedTurnStarving { get; internal set; }

        /// <summary>Si conserva todo su movimiento: es la condición de <c>minOneTileMove</c> (decisión 22-10).</summary>
        public bool HasFullMovement => MovementLeft == Stats.Movement;

        internal Unit(UnitId id, UnitRules rules, HexCoord position, UnitLoadout loadout, UnitCatalog catalog)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            Id = id;
            DefinitionId = rules.Id;
            Side = rules.Side;
            Position = position;
            Loadout = loadout;
            Hp = rules.Hp;
            MovementLeft = Stats.Movement;
        }

        /// <summary>
        /// Restaura el movimiento y limpia «tiene órdenes» para el turno que empieza. Lo llama el sistema de turnos (US-08);
        /// la interfaz no.
        /// </summary>
        public void ResetTurnState()
        {
            MovementLeft = Stats.Movement;
            HasOrders = false;
            EquipChangesThisTurn = 0;
            IsForaging = false;
            ResuppliedThisTurn = false;
            ForcedMarchThisTurn = false;
            MountedThisTurn = false;
        }

        public UnitStats Stats => UnitStatsCalculator.Compute(_catalog.GetUnit(DefinitionId), Loadout, _catalog);

        /// <summary>Equipa el objeto si la ranura está libre; si no, no cambia nada y devuelve la razón.</summary>
        public ValidationResult TryEquip(string itemId)
        {
            ValidationResult result = LoadoutValidator.CanEquip(Loadout, itemId, _catalog);
            if (!result.IsValid) return result;

            bool isMount = _catalog.GetEquipment(itemId).Slot != EquipmentSlot.Equipment;
            Loadout = isMount ? Loadout.WithMount(itemId) : Loadout.WithEquipment(itemId);
            return result;
        }

        /// <summary>
        /// Cambia el equipo como resultado de equipar o desequipar en el Depósito y cuenta un cambio del turno. Las reglas (Depósito,
        /// rango, límite por turno, Ocupada) las comprueba <see cref="DepotEquipping"/>; aquí no se valida.
        /// </summary>
        internal void ApplyEquipChange(UnitLoadout loadout)
        {
            Loadout = loadout;
            EquipChangesThisTurn++;
        }

        /// <summary>
        /// Monta o desmonta (#34): cambia solo la montura, sin contar un cambio de equipo. Las reglas (caballo cerca, Establo, Ocupada) las
        /// comprueba <c>HorseRiding</c>; aquí no se valida.
        /// </summary>
        internal void SetMount(string mountId) => Loadout = Loadout.WithMount(mountId);

        /// <summary>Asigna la profesión si no tiene otra y es de su bando; si no, no cambia nada y devuelve la razón.</summary>
        public ValidationResult TryAssignProfession(string professionId)
        {
            ValidationResult result =
                LoadoutValidator.CanAssignProfession(_catalog.GetUnit(DefinitionId), Loadout, professionId, _catalog);
            if (result.IsValid) Loadout = Loadout.WithProfession(professionId);
            return result;
        }
    }
}
