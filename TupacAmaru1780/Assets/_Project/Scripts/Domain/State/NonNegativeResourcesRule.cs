using System.Collections.Generic;
using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Economy;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// I2 (11_TDD §9): ningún recurso de la reserva es negativo. Recorre cada bando y cada recurso en orden fijo. La parte de
    /// I2 que habla de la carga de una unidad llega con la logística (#30).
    /// </summary>
    public sealed class NonNegativeResourcesRule : IInvariantRule
    {
        public string InvariantId => "I2";

        public void Check(InvariantContext context, List<InvariantViolation> violations)
        {
            foreach (KeyValuePair<Faction, FactionStockpile> pair in context.Stockpiles.All())
            {
                for (int i = 0; i < ResourceTypes.Count; i++)
                {
                    ResourceType type = ResourceTypes.At(i);
                    Fixed4 amount = pair.Value.Resources.Get(type);
                    if (amount.IsNegative)
                        violations.Add(new InvariantViolation(
                            InvariantId, $"La reserva del bando {pair.Key} tiene {type} negativo ({amount.Quarters} cuartos)."));
                }
            }
        }
    }
}
