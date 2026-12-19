namespace MovieZone.Models
{
    public class MoviePlatform
    {
        public int MovieId { get; set; }
        public Movie Movie { get; set; } = default!;

        public int PlatformId { get; set; }
        public Platform Platform { get; set; } = default!;
    }
}
