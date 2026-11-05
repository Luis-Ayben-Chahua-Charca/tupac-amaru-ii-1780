namespace TupacAmaru.Domain.Config
{
    /// <summary>
    /// Ranura de la unidad que ocupa un objeto: una de equipamiento, una de montura y una de animal de carga
    /// (<c>03_Balance</c> §4.2 y §4.3). Cada ranura admite como máximo un objeto (TC-UNIT-02).
    /// </summary>
    public enum EquipmentSlot
    {
        Equipment,
        Mount,
        PackAnimal
    }
}
