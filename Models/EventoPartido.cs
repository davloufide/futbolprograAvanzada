using System;
using System.Collections.Generic;

namespace proyectoFutbol.Models;

public partial class EventoPartido
{
    public int IdEventoPartido { get; set; }

    public int IdPartido { get; set; }

    public int IdJugador { get; set; }

    public short Minuto { get; set; }

    public string TipoEvento { get; set; } = null!;

    public virtual Jugador IdJugadorNavigation { get; set; } = null!;

    public virtual Partido IdPartidoNavigation { get; set; } = null!;
}
