namespace TupacAmaru.Core.Messages
{
    /// <summary>Qué clase de mensaje es (11_TDD §6.23): la vista puede darle otro aspecto a cada una.</summary>
    public enum MessageKind
    {
        /// <summary>Aviso previo de un hito (las cartas de Micaela, T16 y T18).</summary>
        Warning,

        /// <summary>Un hito del calendario que llegó.</summary>
        Milestone,

        /// <summary>Información suelta (futuros: una unidad que se retira…).</summary>
        Info
    }
}
