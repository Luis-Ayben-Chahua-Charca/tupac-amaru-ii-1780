using TupacAmaru.Domain.Common;
using TupacAmaru.Domain.Turns;

namespace TupacAmaru.Domain.State
{
    /// <summary>
    /// Cambiaron los caballos de un bando (#34): montar, desmontar, ensillar, cría o captura. Las vistas vuelven a leer el
    /// <c>HorseRegistry</c>. <see cref="NoticeKey"/> trae el aviso para el jugador si lo hay (<c>horse.bred</c>, <c>horse.breedNoFood</c>,
    /// <c>horse.captured</c>; 04 §12.21) y <c>null</c> si no.
    /// </summary>
    public sealed class HorsesChanged : DomainEvent
    {
        public HorsesChanged(int turn, TurnStep step, string cause, Faction faction, string noticeKey = null) : base(turn, step, cause)
        {
            Faction = faction;
            NoticeKey = noticeKey;
        }

        public Faction Faction { get; }

        public string NoticeKey { get; }
    }
}
