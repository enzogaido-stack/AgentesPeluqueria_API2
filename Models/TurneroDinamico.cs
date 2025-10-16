using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Models;

[Table("TurneroDinamico")]
public partial class TurneroDinamico
{
    [Key]
    public int Id { get; set; }

    [Column("wpId")]
    [StringLength(500)]
    [Unicode(false)]
    public string? WpId { get; set; }

    [Column("celular")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Celular { get; set; }

    [Column("nombre")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Nombre { get; set; }

    [Column("fecha")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Fecha { get; set; }

    [Column("horarioComienzo")]
    [StringLength(500)]
    [Unicode(false)]
    public string? HorarioComienzo { get; set; }

    [Column("horarioFin")]
    [StringLength(500)]
    [Unicode(false)]
    public string? HorarioFin { get; set; }

    [Column("horarioComienzoTexto")]
    [StringLength(500)]
    [Unicode(false)]
    public string? HorarioComienzoTexto { get; set; }

    [Column("horarioFinTexto")]
    [StringLength(500)]
    [Unicode(false)]
    public string? HorarioFinTexto { get; set; }

    [Column("eventTypeId")]
    [StringLength(500)]
    [Unicode(false)]
    public string? EventTypeId { get; set; }

    [Column("duracion")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Duracion { get; set; }

    [Column("duracionTexto")]
    [StringLength(500)]
    [Unicode(false)]
    public string? DuracionTexto { get; set; }

    [Column("estado")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Estado { get; set; }

    [Column("idCal")]
    [StringLength(500)]
    [Unicode(false)]
    public string? IdCal { get; set; }

    [Column("uidCal")]
    [StringLength(500)]
    [Unicode(false)]
    public string? UidCal { get; set; }

    [Column("nombrePeluquero")]
    [StringLength(500)]
    [Unicode(false)]
    public string? NombrePeluquero { get; set; }

    [Column("apiKey")]
    [StringLength(500)]
    [Unicode(false)]
    public string? ApiKey { get; set; }

    [Column("idEmpleado")]
    [StringLength(500)]
    [Unicode(false)]
    public string? IdEmpleado { get; set; }
}
