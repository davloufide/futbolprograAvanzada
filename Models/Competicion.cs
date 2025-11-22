using System;
using System.Collections.Generic;

namespace proyectoFutbol.Models;

public partial class Competicion
{
    public int IdCompeticion { get; set; }

    public string Nombre { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public virtual ICollection<Partido> Partidos { get; set; } = new List<Partido>();
}
