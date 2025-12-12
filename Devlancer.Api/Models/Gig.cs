using Devlancer.Api.Models;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DevLancer.Api.Models
{
    public class Gig
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = default!;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        [Range(0, 5)]
        public double Rating { get; set; }

        [Range(0, int.MaxValue)]
        public int Reviews { get; set; }

        [MaxLength(100)]
        public string Seller { get; set; } = default!;

        [MaxLength(255)]
        public string? Thumbnail { get; set; }

        [MaxLength(50)]
        public string? Tag { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int? CategoryId { get; set; }
        public CategoryGig? Category { get; set; }
        
        // Relación con usuario
        public int? UserId { get; set; }
        public User? User { get; set; }
    }
}
