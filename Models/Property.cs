using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Models;

public partial class Property
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Name { get; set; }

    [Column("detail")]
    [Unicode(false)]
    public string? Detail { get; set; }

    [Column("typePropertyId")]
    public int? TypePropertyId { get; set; }

    [Column("typeProperty")]
    [StringLength(500)]
    [Unicode(false)]
    public string? TypeProperty { get; set; }

    [Column("operationPropertyId")]
    public int? OperationPropertyId { get; set; }

    [Column("operationProperty")]
    [StringLength(500)]
    [Unicode(false)]
    public string? OperationProperty { get; set; }

    [Column("zoneId")]
    public int? ZoneId { get; set; }

    [Column("zone")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Zone { get; set; }

    [Column("address")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Address { get; set; }

    [Column("lat")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Lat { get; set; }

    [Column("lng")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Lng { get; set; }

    [Column("currencyId")]
    public int? CurrencyId { get; set; }

    [Column("currency")]
    [StringLength(500)]
    [Unicode(false)]
    public string? Currency { get; set; }

    [Column("price", TypeName = "money")]
    public decimal? Price { get; set; }

    [Column("room")]
    public int? Room { get; set; }

    [Column("size", TypeName = "money")]
    public decimal? Size { get; set; }

    [Column("furnished")]
    public bool? Furnished { get; set; }

    [Column("pet")]
    public bool? Pet { get; set; }

    [Column("parking")]
    public bool? Parking { get; set; }

    [Column("terrace")]
    public bool? Terrace { get; set; }
}
