using System;
using System.ComponentModel.DataAnnotations;

namespace DevLancer.Api.DTOs;

public class CreateGigRequest
{
    [Required, StringLength(200)]
    public string Title { get; set; } = default!;

    [Required, StringLength(100)]
    public string Seller { get; set; } = default!;

    [Range(0, 5)]
    public double Rating { get; set; }

    [Range(0, int.MaxValue)]
    public int Reviews { get; set; }

    [Range(0, 999999)]
    public decimal Price { get; set; }

    [Url]
    public string? Thumbnail { get; set; }

    [StringLength(50)]
    public string? Tag { get; set; }
}

public class UpdateGigRequest : CreateGigRequest
{
    [Required]
    public int Id { get; set; }
}
