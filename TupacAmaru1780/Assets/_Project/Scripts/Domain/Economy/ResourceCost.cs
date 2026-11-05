using System;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Cantidad de cada recurso, para costos y rendimientos de varios recursos a la vez (11_TDD §6.5). Es inmutable:
    /// <see cref="With"/> devuelve una copia. Nunca guarda valores negativos. El valor por defecto es "sin nada".
    /// </summary>
    public readonly struct ResourceCost
    {
        private readonly Fixed4 _food;
        private readonly Fixed4 _wood;
        private readonly Fixed4 _metal;
        private readonly Fixed4 _powder;
        private readonly Fixed4 _textiles;

        private ResourceCost(Fixed4 food, Fixed4 wood, Fixed4 metal, Fixed4 powder, Fixed4 textiles)
        {
            _food = food;
            _wood = wood;
            _metal = metal;
            _powder = powder;
            _textiles = textiles;
        }

        /// <summary>Sin ningún recurso.</summary>
        public static ResourceCost None => default;

        public bool IsEmpty =>
            _food == Fixed4.Zero && _wood == Fixed4.Zero && _metal == Fixed4.Zero && _powder == Fixed4.Zero && _textiles == Fixed4.Zero;

        public Fixed4 Get(ResourceType type)
        {
            switch (type)
            {
                case ResourceType.Food: return _food;
                case ResourceType.Wood: return _wood;
                case ResourceType.Metal: return _metal;
                case ResourceType.Powder: return _powder;
                case ResourceType.Textiles: return _textiles;
                default: throw new ArgumentOutOfRangeException(nameof(type), $"El recurso {(int)type} no existe.");
            }
        }

        /// <summary>Copia con la cantidad de <paramref name="type"/> reemplazada. La cantidad no puede ser negativa.</summary>
        public ResourceCost With(ResourceType type, Fixed4 amount)
        {
            if (amount.IsNegative)
                throw new ArgumentException("La cantidad de un recurso no puede ser negativa.", nameof(amount));

            switch (type)
            {
                case ResourceType.Food: return new ResourceCost(amount, _wood, _metal, _powder, _textiles);
                case ResourceType.Wood: return new ResourceCost(_food, amount, _metal, _powder, _textiles);
                case ResourceType.Metal: return new ResourceCost(_food, _wood, amount, _powder, _textiles);
                case ResourceType.Powder: return new ResourceCost(_food, _wood, _metal, amount, _textiles);
                case ResourceType.Textiles: return new ResourceCost(_food, _wood, _metal, _powder, amount);
                default: throw new ArgumentOutOfRangeException(nameof(type), $"El recurso {(int)type} no existe.");
            }
        }
    }
}
