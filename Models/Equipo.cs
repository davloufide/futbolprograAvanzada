using System;
using System.Collections.Generic;

namespace proyectoFutbol.Models;

public partial class Equipo
{
    public int IdEquipo { get; set; }

    public string Nombre { get; set; } = null!;

    public string Pais { get; set; } = null!;

    public virtual ICollection<Jugador> Jugadors { get; set; } = new List<Jugador>();

    public virtual ICollection<Partido> PartidoIdEquipoLocalNavigations { get; set; } = new List<Partido>();

    public virtual ICollection<Partido> PartidoIdEquipoVisitanteNavigations { get; set; } = new List<Partido>();
}
