using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Models;

public partial class Empleado
{
    [Key]
    public int Id { get; set; }

    public int? IdEmpresa { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Nombre { get; set; }

    [Column("userNameCal")]
    [StringLength(500)]
    [Unicode(false)]
    public string? UserNameCal { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ApiKey { get; set; }

    public bool? Activo { get; set; }

    public int? ScheduleId { get; set; }
}
