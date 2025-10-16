using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Models;

public partial class Parametro
{
    [Key]
    [Column("Id_Parametro")]
    public int IdParametro { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Categoria { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Nombre { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Valor { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Descripcion { get; set; }

    public int? Orden { get; set; }

    public bool? Activo { get; set; }
}
