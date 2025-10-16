using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Models;

public partial class Game
{
    [Key]
    public Guid GameId { get; set; }

    [StringLength(20)]
    public string Player1Phone { get; set; } = null!;

    [StringLength(20)]
    public string Player2Phone { get; set; } = null!;

    [StringLength(100)]
    public string Topic { get; set; } = null!;

    [StringLength(20)]
    public string? Status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FinishedAt { get; set; }

    public bool? Player1Alert { get; set; }

    public bool? Player2Alert { get; set; }

    [ForeignKey("Player2Phone")]
    [InverseProperty("Games")]
    public virtual UsersGame Player2PhoneNavigation { get; set; } = null!;
}
