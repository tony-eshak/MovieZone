using System.ComponentModel.DataAnnotations;

namespace MovieZone.Models;

public class Movie : BaseEntity
{
    [MaxLength(length: 2000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(length: 500)]
    public string Cover { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public Category Category { get; set; } = default!;

    public ICollection<MoviePlatform> MoviePlatforms { get; set; } = new List<MoviePlatform>();
}