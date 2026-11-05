using TupacAmaru.Domain.Map;

namespace TupacAmaru.Tests.EditMode
{
    /// <summary>Regla de capas por terreno con los terrenos de 03_Balance §6.1 (la laguna es agua, 07 §6.1.8).</summary>
    public static class TestLayerRules
    {
        public static TerrainLayerRules New() => new TerrainLayerRules(TestConfigBuilder.Terrains());
    }
}
