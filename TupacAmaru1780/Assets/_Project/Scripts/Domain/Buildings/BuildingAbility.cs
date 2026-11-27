using System;
using TupacAmaru.Domain.Economy;

namespace TupacAmaru.Domain.Buildings
{
    /// <summary>
    /// Una habilidad de un edificio con sus parámetros (11_TDD §6.8; decisión 26-11): solo <see cref="BuildingAbilityKind.Fabrication"/>
    /// (<see cref="Slots"/>, <see cref="TurnPenalty"/>) y <see cref="BuildingAbilityKind.Extraction"/> (<see cref="MaxLots"/>) llevan
    /// parámetros; en las demás valen 0. <see cref="BuildingAbilityKind.Production"/> y <see cref="BuildingAbilityKind.Extraction"/> llevan
    /// además su ciclo y rendimiento (<see cref="Work"/>, #9). Valor inmutable.
    /// </summary>
    public sealed class BuildingAbility
    {
        public BuildingAbilityKind Kind { get; }

        /// <summary>Ranuras de fabricación en paralelo (Herrería 1, Obraje 1; 03 §7.7).</summary>
        public int Slots { get; }

        /// <summary>Turnos que se suman a toda fabricación (0; la Herrería improvisada 🟡 tendría 1).</summary>
        public int TurnPenalty { get; }

        /// <summary>Lotes que se pueden extraer en toda la partida (Casa del corregidor 6; 03 §7.5).</summary>
        public int MaxLots { get; }

        /// <summary>
        /// Ciclo y rendimiento del trabajo en bucle (Production y Extraction; 03_Balance §7.5, #9); <c>null</c> si el edificio no se
        /// trabaja o en las demás habilidades.
        /// </summary>
        public WorkYield Work { get; }

        private BuildingAbility(BuildingAbilityKind kind, int slots, int turnPenalty, int maxLots, WorkYield work = null)
        {
            Kind = kind;
            Slots = slots;
            TurnPenalty = turnPenalty;
            MaxLots = maxLots;
            Work = work;
        }

        /// <summary>Habilidad sin parámetros. Para Fabricar y Desmantelar usa <see cref="Fabrication"/> y <see cref="Extraction"/>.</summary>
        public static BuildingAbility Of(BuildingAbilityKind kind)
        {
            if (kind == BuildingAbilityKind.Fabrication || kind == BuildingAbilityKind.Extraction)
                throw new ArgumentException($"La habilidad {kind} necesita sus parámetros.", nameof(kind));
            if (!Enum.IsDefined(typeof(BuildingAbilityKind), kind))
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "Habilidad de edificio desconocida.");
            return new BuildingAbility(kind, 0, 0, 0);
        }

        public static BuildingAbility Fabrication(int slots, int turnPenalty = 0)
        {
            if (slots < 1)
                throw new ArgumentOutOfRangeException(nameof(slots), slots, "Fabricar necesita al menos una ranura.");
            if (turnPenalty < 0)
                throw new ArgumentOutOfRangeException(nameof(turnPenalty), turnPenalty, "La penalización de turnos no puede ser negativa.");
            return new BuildingAbility(BuildingAbilityKind.Fabrication, slots, turnPenalty, 0);
        }

        /// <summary>Desmantelar por lotes: <paramref name="maxLots"/> ciclos en toda la partida, cada uno con <paramref name="work"/>.</summary>
        public static BuildingAbility Extraction(int maxLots, WorkYield work = null)
        {
            if (maxLots < 1)
                throw new ArgumentOutOfRangeException(nameof(maxLots), maxLots, "Desmantelar necesita al menos un lote.");
            return new BuildingAbility(BuildingAbilityKind.Extraction, 0, 0, maxLots, work);
        }

        /// <summary>Trabajo en bucle (Chacra, Corral, Obraje) con su ciclo y rendimiento (03_Balance §7.5, #9).</summary>
        public static BuildingAbility Production(WorkYield work) =>
            new BuildingAbility(BuildingAbilityKind.Production, 0, 0, 0, work ?? throw new ArgumentNullException(nameof(work)));

        public override string ToString() => Kind.ToString();
    }
}
