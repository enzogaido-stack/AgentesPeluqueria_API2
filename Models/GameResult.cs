using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Models;

public partial class GameResult
{
    [Key]
    public int ResultId { get; set; }

    public Guid GameId { get; set; }

    public int? Player1Score { get; set; }

    public int? Player2Score { get; set; }

    [StringLength(20)]
    public string? WinnerPhone { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }
}
