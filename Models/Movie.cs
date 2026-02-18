using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Mission06_LastName.Models;

public partial class Movie
{
    public int MovieId { get; set; }

    public int? CategoryId { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Range(1888, 3000, ErrorMessage = "Year must be 1888 or later.")]
    public int Year { get; set; }

    public string? Director { get; set; }

    public string? Rating { get; set; }

    [Required]
    public int Edited { get; set; }

    public string? LentTo { get; set; }

    [Required]
    public int CopiedToPlex { get; set; }

    [MaxLength(25)]
    public string? Notes { get; set; }

    public virtual Category? Category { get; set; }
}
