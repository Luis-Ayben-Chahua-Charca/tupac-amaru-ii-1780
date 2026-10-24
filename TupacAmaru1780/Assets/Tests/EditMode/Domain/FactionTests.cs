using NUnit.Framework;
using TupacAmaru.Domain.Common;

namespace TupacAmaru.Tests.EditMode
{
    public class FactionTests
    {
        // Unity serializa el enum como entero: los MapDefinition y la tabla de MapEditorSettings ya pintados
        // guardan 0 y 1. Cambiar el orden o los valores cambiaría el bando de todo lo guardado (decisión 23-10).
        // Agregar un bando nuevo (p. ej. neutral en una campaña) es válido si recibe un valor nuevo, sin reordenar.
        [Test]
        public void Valores_EnteroSerializado_NoCambia()
        {
            Assert.AreEqual(0, (int)Faction.Rebel);
            Assert.AreEqual(1, (int)Faction.Realist);
        }
    }
}
