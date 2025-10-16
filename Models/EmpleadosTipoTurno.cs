using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Models;

public partial class EmpleadosTipoTurno
{
    [Key]
    public int Id { get; set; }

    public int? IdEmpresa { get; set; }

    public int? IdEmpleado { get; set; }

    public int? IdTipoTurno { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Descripcion { get; set; }

    public bool? Activo { get; set; }

    [Unicode(false)]
    public string? Tratamientos { get; set; }
}
