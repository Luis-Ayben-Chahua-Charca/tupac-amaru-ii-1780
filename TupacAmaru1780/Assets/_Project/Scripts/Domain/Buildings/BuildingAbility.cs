using System;

namespace TupacAmaru.Domain.Buildings
{
    /// <summary>
    /// Una habilidad de un edificio con sus parámetros (11_TDD §6.8; decisión 26-11): solo <see cref="BuildingAbilityKind.Fabrication"/>
    /// (<see cref="Slots"/>, <see cref="TurnPenalty"/>) y <see cref="BuildingAbilityKind.Extraction"/> (<see cref="MaxLots"/>) llevan
    /// parámetros; en las demás valen 0. Valor inmutable.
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

        private BuildingAbility(BuildingAbilityKind kind, int slots, int turnPenalty, int maxLots)
        {
            Kind = kind;
            Slots = slots;
            TurnPenalty = turnPenalty;
            MaxLots = maxLots;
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

        public static BuildingAbility Extraction(int maxLots)
        {
            if (maxLots < 1)
                throw new ArgumentOutOfRangeException(nameof(maxLots), maxLots, "Desmantelar necesita al menos un lote.");
            return new BuildingAbility(BuildingAbilityKind.Extraction, 0, 0, maxLots);
        }

        public override string ToString() => Kind.ToString();
    }
}
