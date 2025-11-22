using System;
using System.Collections.Generic;

namespace proyectoFutbol.Models;

public partial class Jugador
{
    public int IdJugador { get; set; }

    public int IdEquipo { get; set; }

    public string Nombre { get; set; } = null!;

    public int Dorsal { get; set; }

    public virtual ICollection<EventoPartido> EventoPartidos { get; set; } = new List<EventoPartido>();

    public virtual Equipo IdEquipoNavigation { get; set; } = null!;
}
