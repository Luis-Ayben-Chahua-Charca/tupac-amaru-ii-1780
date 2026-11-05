using System;

namespace TupacAmaru.Domain.Economy
{
    /// <summary>Utilidades sobre <see cref="ResourceType"/>: cuántos hay y cómo recorrerlos en un orden fijo.</summary>
    public static class ResourceTypes
    {
        /// <summary>Cantidad de recursos de la reserva.</summary>
        public const int Count = 5;

        private static readonly ResourceType[] AllTypes =
        {
            ResourceType.Food, ResourceType.Wood, ResourceType.Metal, ResourceType.Powder, ResourceType.Textiles
        };

        /// <summary>Los recursos en el orden de la enumeración (el orden de la barra del HUD).</summary>
        public static ResourceType At(int index)
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index), "No existe un recurso en esa posición.");
            return AllTypes[index];
        }

        /// <summary>Falla si el valor no es uno de los 5 recursos (por ejemplo, un entero serializado a mano).</summary>
        public static void Require(ResourceType type)
        {
            if ((int)type < 0 || (int)type >= Count)
                throw new ArgumentOutOfRangeException(nameof(type), $"El recurso {(int)type} no existe.");
        }
    }
}
