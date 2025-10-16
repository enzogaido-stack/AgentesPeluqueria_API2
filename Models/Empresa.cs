using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Models;

public partial class Empresa
{
    [Key]
    public int Id { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? RazonSocial { get; set; }

    [Column("CUIT")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Cuit { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Celular { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Email { get; set; }

    public bool? Activo { get; set; }
}
