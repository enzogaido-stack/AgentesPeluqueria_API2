using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Models;

public partial class Usuario
{
    [Key]
    [Column("ID_Usuario")]
    public int IdUsuario { get; set; }

    public Guid? UserId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Descripcion { get; set; }

    [Column("ID_Rol")]
    public int? IdRol { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Login { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Pass { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    public int? Estado { get; set; }

    [Column("DNI")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Dni { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Telefono { get; set; }

    public int? IdEmpresa { get; set; }

    public int? IdEmpleado { get; set; }
}
