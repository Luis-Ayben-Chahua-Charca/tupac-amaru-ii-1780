using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Grid;

namespace TupacAmaru.Domain.Map.Authoring
{
    /// <summary>
    /// Funciones puras del editor de mapa para las posiciones iniciales (<see cref="SpawnSpec"/>): colocar y quitar.
    /// Una casilla admite una sola unidad (invariante I23, sin distinguir bando); los marcadores (caballo y
    /// animal de carga, <see cref="UnitIds.IsMarker"/>) no cuentan y pueden compartir casilla con una unidad o entre
    /// sí (decisión 23-10). No se coloca nada fuera del mapa ni sobre agua, ni un id que el bando no puede tener
    /// (<see cref="SpawnSideRules"/>). La ventana solo las llama.
    /// </summary>
    public static class SpawnEditing
    {
        public const string IdEmpty = "spawn.idEmpty";
        public const string OutsideMap = "spawn.outsideMap";

        /// <summary>Ya hay una unidad en la casilla (I23).</summary>
        public const string Occupied = "spawn.occupied";

        /// <summary>
        /// Agrega una posición inicial al final de la lista. Si no se puede, <paramref name="result"/> es la lista sin
        /// cambios y la razón dice por qué.
        /// </summary>
        public static ValidationResult TryPlace(
            SpawnSpec[] spawns, TileSpec[] tiles, int width, int height, SpawnSpec spawn, TerrainLayerRules rules,
            SpawnSideRules sides, out SpawnSpec[] result)
        {
            result = spawns;
            if (string.IsNullOrEmpty(spawn.UnitId)) return ValidationResult.Fail(IdEmpty);
            if (spawn.Col < 0 || spawn.Col >= width || spawn.Row < 0 || spawn.Row >= height)
                return ValidationResult.Fail(OutsideMap);

            ValidationResult side = sides.CanSpawn(spawn.Side, spawn.UnitId);
            if (!side.IsValid) return side;

            ValidationResult allowed = rules.CanHold(tiles[spawn.Row * width + spawn.Col].Terrain, MapLayer.Spawn);
            if (!allowed.IsValid) return allowed;
            if (!UnitIds.IsMarker(spawn.UnitId) && HasUnitAt(spawns, spawn.Col, spawn.Row)) return ValidationResult.Fail(Occupied);

            result = new SpawnSpec[spawns.Length + 1];
            Array.Copy(spawns, result, spawns.Length);
            result[spawns.Length] = spawn;
            return ValidationResult.Ok;
        }

        /// <summary>Quita todas las posiciones (unidades y marcadores) de la casilla; devuelve cuántas quitó.</summary>
        public static int RemoveAt(SpawnSpec[] spawns, OffsetCoord position, out SpawnSpec[] result)
        {
            var kept = new List<SpawnSpec>(spawns.Length);
            foreach (SpawnSpec spawn in spawns)
                if (spawn.Col != position.Col || spawn.Row != position.Row) kept.Add(spawn);

            result = kept.Count == spawns.Length ? spawns : kept.ToArray();
            return spawns.Length - kept.Count;
        }

        private static bool HasUnitAt(SpawnSpec[] spawns, int col, int row)
        {
            foreach (SpawnSpec existing in spawns)
                if (existing.Col == col && existing.Row == row && !UnitIds.IsMarker(existing.UnitId)) return true;
            return false;
        }
    }
}
