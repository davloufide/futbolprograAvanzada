using System;
using System.Collections.Generic;

namespace proyectoFutbol.Models;

public partial class Partido
{
    public int IdPartido { get; set; }

    public int IdCompeticion { get; set; }

    public int IdEquipoLocal { get; set; }

    public int IdEquipoVisitante { get; set; }

    public DateTime FechaHora { get; set; }

    public string Sede { get; set; } = null!;

    public byte MarcadorLocal { get; set; }

    public byte MarcadorVisita { get; set; }

    public virtual ICollection<EventoPartido> EventoPartidos { get; set; } = new List<EventoPartido>();

    public virtual Competicion IdCompeticionNavigation { get; set; } = null!;

    public virtual Equipo IdEquipoLocalNavigation { get; set; } = null!;

    public virtual Equipo IdEquipoVisitanteNavigation { get; set; } = null!;
}
