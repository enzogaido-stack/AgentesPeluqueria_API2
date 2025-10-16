using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace AgentesPeluqueria_API.Models;

public partial class GameQuestion
{
    [Key]
    public int GameQuestionId { get; set; }

    public Guid GameId { get; set; }

    [StringLength(1000)]
    public string QuestionText { get; set; } = null!;

    [StringLength(500)]
    public string? CorrectAnswer { get; set; }

    public int OrderNumber { get; set; }

    [StringLength(500)]
    public string? Player1Answer { get; set; }

    [StringLength(500)]
    public string? Player2Answer { get; set; }

    public bool? Player1IsCorrect { get; set; }

    public bool? Player2IsCorrect { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AnsweredAt { get; set; }
}
