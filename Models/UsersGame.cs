using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Models;

[Table("UsersGame")]
public partial class UsersGame
{
    [Key]
    [StringLength(20)]
    public string PhoneNumber { get; set; } = null!;

    [StringLength(100)]
    public string? Name { get; set; }

    public int? Credits { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [InverseProperty("Player2PhoneNavigation")]
    public virtual ICollection<Game> Games { get; set; } = new List<Game>();
}
