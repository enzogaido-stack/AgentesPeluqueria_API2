using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Models;

public partial class PropertiesImage
{
    [Key]
    public int Id { get; set; }

    [Column("idProperty")]
    public int? IdProperty { get; set; }

    [Column("url")]
    [StringLength(1500)]
    [Unicode(false)]
    public string? Url { get; set; }

    [Column("active")]
    public bool? Active { get; set; }
}
