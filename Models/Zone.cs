using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Models;

public partial class Zone
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("provinceId")]
    public int? ProvinceId { get; set; }

    [Column("name")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Name { get; set; }

    [Column("active")]
    public bool? Active { get; set; }
}
