namespace MovieZone.Models
{
    public class Category : BaseEntity
    {
        public ICollection<Movie> Movies = new List<Movie>();
    }
}
