using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using proyectoFutbol.Models;



namespace proyectoFutbol.Data;

public partial class FutbolDbContext : DbContext
{
    public FutbolDbContext()
    {
    }

    public FutbolDbContext(DbContextOptions<FutbolDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Competicion> Competicions { get; set; }

    public virtual DbSet<Equipo> Equipos { get; set; }

    public virtual DbSet<EventoPartido> EventoPartidos { get; set; }

    public virtual DbSet<Jugador> Jugadors { get; set; }

    public virtual DbSet<Partido> Partidos { get; set; }

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //    => optionsBuilder.UseSqlServer("Name=ConnectionStrings:DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Competicion>(entity =>
        {
            entity.HasKey(e => e.IdCompeticion).HasName("PK__Competic__0F371777AD4B84E7");

            entity.ToTable("Competicion");

            entity.Property(e => e.IdCompeticion).HasColumnName("id_competicion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(40)
                .HasColumnName("nombre");
            entity.Property(e => e.Tipo)
                .HasMaxLength(30)
                .HasColumnName("tipo");
        });

        modelBuilder.Entity<Equipo>(entity =>
        {
            entity.HasKey(e => e.IdEquipo).HasName("PK__Equipo__EE01F88A5D72F043");

            entity.ToTable("Equipo");

            entity.Property(e => e.IdEquipo).HasColumnName("id_equipo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(30)
                .HasColumnName("nombre");
            entity.Property(e => e.Pais)
                .HasMaxLength(30)
                .HasColumnName("pais");
        });

        modelBuilder.Entity<EventoPartido>(entity =>
        {
            entity.HasKey(e => e.IdEventoPartido).HasName("PK__EventoPa__734981BA415D5180");

            entity.ToTable("EventoPartido");

            entity.Property(e => e.IdEventoPartido).HasColumnName("id_eventoPartido");
            entity.Property(e => e.IdJugador).HasColumnName("id_jugador");
            entity.Property(e => e.IdPartido).HasColumnName("id_partido");
            entity.Property(e => e.Minuto).HasColumnName("minuto");
            entity.Property(e => e.TipoEvento)
                .HasMaxLength(30)
                .HasColumnName("tipo_evento");

            entity.HasOne(d => d.IdJugadorNavigation).WithMany(p => p.EventoPartidos)
                .HasForeignKey(d => d.IdJugador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EventoPartido_Jugador");

            entity.HasOne(d => d.IdPartidoNavigation).WithMany(p => p.EventoPartidos)
                .HasForeignKey(d => d.IdPartido)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EventoPartido_Partido");
        });

        modelBuilder.Entity<Jugador>(entity =>
        {
            entity.HasKey(e => e.IdJugador).HasName("PK__Jugador__75BB83E226992852");

            entity.ToTable("Jugador");

            entity.Property(e => e.IdJugador).HasColumnName("id_jugador");
            entity.Property(e => e.Dorsal).HasColumnName("dorsal");
            entity.Property(e => e.IdEquipo).HasColumnName("id_equipo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");

            entity.HasOne(d => d.IdEquipoNavigation).WithMany(p => p.Jugadors)
                .HasForeignKey(d => d.IdEquipo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Jugador_Equipo");
        });

        modelBuilder.Entity<Partido>(entity =>
        {
            entity.HasKey(e => e.IdPartido).HasName("PK__Partido__42D83E44E2085F70");

            entity.ToTable("Partido");

            entity.Property(e => e.IdPartido).HasColumnName("id_partido");
            entity.Property(e => e.FechaHora).HasColumnName("fecha_hora");
            entity.Property(e => e.IdCompeticion).HasColumnName("id_competicion");
            entity.Property(e => e.IdEquipoLocal).HasColumnName("id_equipo_local");
            entity.Property(e => e.IdEquipoVisitante).HasColumnName("id_equipo_visitante");
            entity.Property(e => e.MarcadorLocal).HasColumnName("marcador_local");
            entity.Property(e => e.MarcadorVisita).HasColumnName("marcador_visita");
            entity.Property(e => e.Sede)
                .HasMaxLength(100)
                .HasColumnName("sede");

            entity.HasOne(d => d.IdCompeticionNavigation).WithMany(p => p.Partidos)
                .HasForeignKey(d => d.IdCompeticion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Partido_Competicion");

            entity.HasOne(d => d.IdEquipoLocalNavigation).WithMany(p => p.PartidoIdEquipoLocalNavigations)
                .HasForeignKey(d => d.IdEquipoLocal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Partido_EquipoLocal");

            entity.HasOne(d => d.IdEquipoVisitanteNavigation).WithMany(p => p.PartidoIdEquipoVisitanteNavigations)
                .HasForeignKey(d => d.IdEquipoVisitante)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Partido_EquipoVisitante");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
