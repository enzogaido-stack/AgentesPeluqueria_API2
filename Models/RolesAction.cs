using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Models;

[Table("RolesAction")]
public partial class RolesAction
{
    [Key]
    [Column("ID_RolAction")]
    public int IdRolAction { get; set; }

    [Column("ID_Rol")]
    public int? IdRol { get; set; }

    [Column("ID_Menu")]
    public int? IdMenu { get; set; }

    [Column("ID_Action")]
    public int? IdAction { get; set; }

    public bool? Acceso { get; set; }

    public int? Estado { get; set; }
}
