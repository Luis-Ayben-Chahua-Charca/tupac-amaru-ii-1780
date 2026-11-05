using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Map.Authoring
{
    /// <summary>
    /// Funciones puras del editor de mapa para los pueblos y sus zonas: dar de alta y de baja un pueblo y pintar o borrar
    /// su zona en las casillas. Una casilla pertenece a un solo pueblo (<c>TileSpec.SettlementId</c>), así que pintar
    /// la zona de un pueblo sobre la de otro se rechaza: hay que borrarla antes (decisión 23-10, TC-MAP-21 a). La ventana
    /// solo las llama. Ver 11_TDD §5.4 y §6.21.
    /// </summary>
    public static class SettlementEditing
    {
        public const string IdEmpty = "settlement.idEmpty";
        public const string IdDuplicated = "settlement.idDuplicated";
        public const string Unknown = "settlement.unknown";

        /// <summary>El id nuevo no cumple <c>[a-z0-9_]</c> (decisión 01-11: minúsculas, sin tildes ni espacios).</summary>
        public const string IdInvalid = "settlement.idInvalid";

        /// <summary>La casilla ya pertenece a la zona de otro pueblo.</summary>
        public const string Overlap = "zone.overlap";

        /// <summary>Prefijo de la clave del nombre: <c>place.&lt;id&gt;</c> (decisión 23-10).</summary>
        public const string NameKeyPrefix = "place.";

        /// <summary>
        /// Agrega un pueblo neutral, sin cupo, con la clave de nombre <c>place.id</c>. Cupo, control e indestructibilidad
        /// se editan después en el propio asset. Si el id está vacío o repetido, <paramref name="result"/> es la lista sin cambios.
        /// </summary>
        public static ValidationResult TryAdd(SettlementSpec[] settlements, string id, out SettlementSpec[] result)
        {
            result = settlements;
            if (string.IsNullOrEmpty(id)) return ValidationResult.Fail(IdEmpty);
            if (IndexOf(settlements, id) >= 0) return ValidationResult.Fail(IdDuplicated);

            result = new SettlementSpec[settlements.Length + 1];
            Array.Copy(settlements, result, settlements.Length);
            result[settlements.Length] = new SettlementSpec { Id = id, NameKey = NameKeyPrefix + id };
            return ValidationResult.Ok;
        }

        /// <summary>
        /// Quita un pueblo y limpia el pueblo y la clase de zona de todas sus casillas (<paramref name="cleared"/> las cuenta).
        /// Las posiciones iniciales no se tocan: su guarnición se deriva de la zona.
        /// </summary>
        public static ValidationResult TryRemove(
            TileSpec[] tiles, SettlementSpec[] settlements, string id, out SettlementSpec[] result, out int cleared)
        {
            result = settlements;
            cleared = 0;
            int at = IndexOf(settlements, id);
            if (at < 0) return ValidationResult.Fail(Unknown);

            var kept = new List<SettlementSpec>(settlements);
            kept.RemoveAt(at);
            result = kept.ToArray();
            for (int i = 0; i < tiles.Length; i++)
            {
                if (tiles[i].SettlementId != id) continue;
                Clear(ref tiles[i]);
                cleared++;
            }
            return ValidationResult.Ok;
        }

        /// <summary>
        /// Cambia el id de un pueblo: las casillas que lo tenían pasan al id nuevo (<paramref name="renamed"/> las cuenta) con su zona
        /// intacta, y el pueblo conserva su posición en la lista y todos sus campos salvo <c>NameKey</c>, que se regenera como
        /// <c>place.&lt;nuevoId&gt;</c> (decisión 01-11: id y clave coinciden). El id nuevo solo admite <c>[a-z0-9_]</c> y no puede
        /// repetirse (comparación ordinal: pasar de <c>Cusco</c> a <c>cusco</c> es un cambio válido). Renombrar a su propio id no
        /// hace nada. Si se rechaza, <paramref name="result"/> es la lista sin cambios y las casillas no se tocan.
        /// </summary>
        public static ValidationResult TryRename(
            TileSpec[] tiles, SettlementSpec[] settlements, string oldId, string newId, out SettlementSpec[] result, out int renamed)
        {
            result = settlements;
            renamed = 0;
            int at = IndexOf(settlements, oldId);
            if (at < 0) return ValidationResult.Fail(Unknown);
            if (string.IsNullOrEmpty(newId)) return ValidationResult.Fail(IdEmpty);
            if (newId == oldId) return ValidationResult.Ok;
            if (!IsValidId(newId)) return ValidationResult.Fail(IdInvalid);
            if (IndexOf(settlements, newId) >= 0) return ValidationResult.Fail(IdDuplicated);

            result = (SettlementSpec[])settlements.Clone();
            result[at].Id = newId;
            result[at].NameKey = NameKeyPrefix + newId;
            for (int i = 0; i < tiles.Length; i++)
            {
                if (tiles[i].SettlementId != oldId) continue;
                tiles[i].SettlementId = newId;
                renamed++;
            }
            return ValidationResult.Ok;
        }

        /// <summary>
        /// Pinta la zona de un pueblo en las casillas indicadas. Rechaza (con razón) las casillas de agua y las que ya
        /// pertenecen a otro pueblo; las del mismo pueblo solo cambian de clase de zona.
        /// </summary>
        public static BrushResult PaintZone(
            TileSpec[] tiles, SettlementSpec[] settlements, IReadOnlyList<int> indices, string settlementId, ZoneKind kind,
            TerrainLayerRules rules)
        {
            if (kind == ZoneKind.None)
                throw new ArgumentException("Para quitar una zona se usa EraseZone.", nameof(kind));
            if (IndexOf(settlements, settlementId) < 0)
                throw new ArgumentException($"No existe el pueblo '{settlementId}'.", nameof(settlementId));

            var result = new BrushResult();
            for (int i = 0; i < indices.Count; i++)
            {
                int index = indices[i];
                ValidationResult allowed = rules.CanHold(tiles[index].Terrain, MapLayer.Settlement);
                if (!allowed.IsValid)
                {
                    result.Reject(allowed.ReasonKey);
                    continue;
                }
                bool belongsToOther = !string.IsNullOrEmpty(tiles[index].SettlementId) && tiles[index].SettlementId != settlementId;
                if (belongsToOther)
                {
                    result.Reject(Overlap);
                    continue;
                }
                tiles[index].SettlementId = settlementId;
                tiles[index].Zone = kind;
                result.Painted++;
            }
            return result;
        }

        /// <summary>Quita el pueblo y la clase de zona de las casillas; devuelve cuántas tenían zona. Siempre se puede.</summary>
        public static int EraseZone(TileSpec[] tiles, IReadOnlyList<int> indices)
        {
            int cleared = 0;
            for (int i = 0; i < indices.Count; i++)
            {
                int index = indices[i];
                if (string.IsNullOrEmpty(tiles[index].SettlementId) && tiles[index].Zone == ZoneKind.None) continue;
                Clear(ref tiles[index]);
                cleared++;
            }
            return cleared;
        }

        private static void Clear(ref TileSpec tile)
        {
            tile.SettlementId = string.Empty;
            tile.Zone = ZoneKind.None;
        }

        // Solo ASCII en minúscula, dígitos y guion bajo: no se usan char.IsLower ni IsLetterOrDigit porque admiten tildes y ñ.
        private static bool IsValidId(string id)
        {
            foreach (char c in id)
            {
                bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_';
                if (!allowed) return false;
            }
            return true;
        }

        private static int IndexOf(SettlementSpec[] settlements, string id)
        {
            for (int i = 0; i < settlements.Length; i++)
                if (settlements[i].Id == id) return i;
            return -1;
        }
    }
}
