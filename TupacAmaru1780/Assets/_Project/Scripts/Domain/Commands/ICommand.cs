namespace TupacAmaru.Domain.Commands
{
    /// <summary>
    /// Una orden del jugador (o de la IA) sobre la partida. Todas pasan por <see cref="CommandValidator"/> y se aplican con
    /// <see cref="CommandExecutor"/>, así el panel, el clic derecho y la IA comparten reglas y razones (TC-CMD-09).
    /// Desde US-05 solo existe <see cref="MoveCommand"/>; el registro de órdenes (<c>CommandLog</c>, I15) llega después.
    /// Ver 11_TDD §3.2 y §6.22.
    /// </summary>
    public interface ICommand
    {
    }
}
