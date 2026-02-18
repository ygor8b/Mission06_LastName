using System.ComponentModel.DataAnnotations;

namespace Mission06_LastName.Models
{
    public class Movie
    {
        public int MovieId { get; set; }

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public int Year { get; set; }

        [Required]
        public string Director { get; set; } = string.Empty;

        [Required]
        public string Rating { get; set; } = string.Empty; // G, PG, PG-13, R

        public bool Edited { get; set; }  // true/false (not required) :contentReference[oaicite:1]{index=1}

        public string? LentTo { get; set; } // not required :contentReference[oaicite:2]{index=2}

        [StringLength(25)]
        public string? Notes { get; set; } // not required, max 25 chars :contentReference[oaicite:3]{index=3}
    }
}
