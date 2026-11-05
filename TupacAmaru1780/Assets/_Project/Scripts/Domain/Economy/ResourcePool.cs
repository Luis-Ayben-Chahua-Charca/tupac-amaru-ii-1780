using System;
using System.Collections.Generic;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Domain.Economy
{
    /// <summary>
    /// Reserva general de un bando: los 5 recursos en <see cref="Fixed4"/> con su tope (11_TDD §6.5, invariante I2). Nunca
    /// queda un valor negativo: gastar es atómico y lo que pasa del tope al ingresar se pierde (03_Balance §7.4).
    /// Empieza en cero; la reserva inicial se ingresa con <see cref="AddAll"/>.
    /// </summary>
    public sealed class ResourcePool
    {
        private readonly Fixed4[] _amounts = new Fixed4[ResourceTypes.Count];
        private readonly Fixed4[] _caps = new Fixed4[ResourceTypes.Count];

        /// <param name="caps">Exactamente un tope por cada recurso.</param>
        public ResourcePool(IEnumerable<ResourceCapRules> caps)
        {
            if (caps == null) throw new ArgumentNullException(nameof(caps));

            var seen = new bool[ResourceTypes.Count];
            foreach (ResourceCapRules rule in caps)
            {
                if (seen[(int)rule.Type])
                    throw new ArgumentException($"El tope de {rule.Type} está repetido.", nameof(caps));
                seen[(int)rule.Type] = true;
                _caps[(int)rule.Type] = rule.Cap;
            }

            for (int i = 0; i < ResourceTypes.Count; i++)
            {
                if (!seen[i])
                    throw new ArgumentException($"Falta el tope de {ResourceTypes.At(i)}.", nameof(caps));
            }
        }

        public Fixed4 Get(ResourceType type)
        {
            ResourceTypes.Require(type);
            return _amounts[(int)type];
        }

        public Fixed4 CapOf(ResourceType type)
        {
            ResourceTypes.Require(type);
            return _caps[(int)type];
        }

        /// <summary>
        /// Ingresa <paramref name="amount"/> de un recurso. Lo que pasa del tope se pierde, sin error.
        /// Devuelve lo que realmente entró.
        /// </summary>
        public Fixed4 Add(ResourceType type, Fixed4 amount)
        {
            ResourceTypes.Require(type);
            if (amount.IsNegative)
                throw new ArgumentException("No se puede ingresar una cantidad negativa.", nameof(amount));

            int index = (int)type;
            Fixed4 room = Fixed4.Max(Fixed4.Zero, _caps[index] - _amounts[index]);
            Fixed4 added = Fixed4.Min(amount, room);
            _amounts[index] += added;
            return added;
        }

        /// <summary>Ingresa varios recursos aplicando el tope de cada uno. Devuelve lo que realmente entró.</summary>
        public ResourceCost AddAll(ResourceCost income)
        {
            ResourceCost added = ResourceCost.None;
            for (int i = 0; i < ResourceTypes.Count; i++)
            {
                ResourceType type = ResourceTypes.At(i);
                added = added.With(type, Add(type, income.Get(type)));
            }
            return added;
        }

        /// <summary>Si hay de todos los recursos del costo (exacto cuenta: gastar todo es válido).</summary>
        public bool CanAfford(ResourceCost cost)
        {
            for (int i = 0; i < ResourceTypes.Count; i++)
            {
                ResourceType type = ResourceTypes.At(i);
                if (cost.Get(type) > _amounts[i]) return false;
            }
            return true;
        }

        /// <summary>Gasta el costo completo o no gasta nada (atómico, TC-RES-06). Devuelve si pudo.</summary>
        public bool TrySpend(ResourceCost cost)
        {
            if (!CanAfford(cost)) return false;

            for (int i = 0; i < ResourceTypes.Count; i++)
                _amounts[i] -= cost.Get(ResourceTypes.At(i));
            return true;
        }

        /// <summary>
        /// Escribe un valor tal cual, sin validar signo ni tope: solo para cargar una partida guardada. Si el archivo
        /// viene corrupto, <c>InvariantChecker</c> (I2) lo detecta; por eso este método no lo impide.
        /// </summary>
        public void Restore(ResourceType type, Fixed4 amount)
        {
            ResourceTypes.Require(type);
            _amounts[(int)type] = amount;
        }
    }
}
