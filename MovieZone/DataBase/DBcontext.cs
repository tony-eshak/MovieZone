using MovieZone.Models;
using MovieZone.Services;
namespace MovieZone.DataBase
{
    public class DBcontext : DbContext
    {
        public DBcontext(DbContextOptions<DBcontext>options) : base(options)
               { 
                }

        public DbSet<Movie> Movies { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Platform> Platforms { get; set; }
        public DbSet<MoviePlatform> MoviePlatforms { get; set; }
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(new Category[]
            {
                new Category { Id=1, Name = "Action"},
                new Category { Id=2, Name = "Drama"},
                new Category { Id=3, Name = "Comedy"},
                new Category { Id=4, Name = "Romance"},
                new Category { Id=5, Name = "Cartoon"},
                new Category { Id=6, Name = "Anime"},
                new Category { Id=7, Name = "Documentary"},
                new Category { Id=8, Name = "Adventure"},
                new Category { Id=9, Name = "Family"},
                new Category { Id=10, Name = "Sports"},
                new Category { Id=11, Name = "TV-Series"}
            });

            modelBuilder.Entity<Platform>().HasData(new Platform[]
            {
                new Platform { Id=1, Name="Netflix", Icon="bi bi-netflix"},
                new Platform { Id=2, Name="Apple Tv", Icon="bi bi-apple tv"},
                new Platform { Id=3, Name="Amazon Prime", Icon="bi bi-amazon prime"},
                new Platform { Id=4, Name="HBO", Icon="bi bi-HbO"},
                new Platform { Id=5, Name="Shahid", Icon="bi bi-shahid"},
                new Platform { Id=6, Name="Disney+", Icon="bi bi-disney+"},
            });

            modelBuilder.Entity<MoviePlatform>().HasKey(e => new { e.MovieId, e.PlatformId });

            base.OnModelCreating(modelBuilder);
        }
    }
}
