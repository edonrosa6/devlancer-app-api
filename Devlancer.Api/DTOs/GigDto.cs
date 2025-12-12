namespace DevLancer.Api.DTOs;

public class GigDto
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string Seller { get; set; } = default!;
    public double Rating { get; set; }
    public int Reviews { get; set; }
    public decimal Price { get; set; }
    public string? Thumbnail { get; set; }
    public string? Tag { get; set; }
}
