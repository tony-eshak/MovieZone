namespace MovieZone.Services
{
    public class MoviesService : IMoviesService
    {
        private readonly DBcontext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string _imagesPath;

        public MoviesService(DBcontext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _imagesPath = Path.Combine(_webHostEnvironment.WebRootPath, "assets", "Images", "Movies");
        }

        public IEnumerable<Movie> GetAll(string? searchTerm = null)
        {
            IQueryable<Movie> movies = _context.Movies
                .Include(m => m.MoviePlatforms)
                    .ThenInclude(mp => mp.Platform);

            if (!string.IsNullOrWhiteSpace(searchTerm))
                movies = movies.Where(movie => movie.Name.Contains(searchTerm));

            return movies
            .AsNoTracking()
            .ToList();
        }

        public Movie? GetById(int id)
        {
            return _context.Movies
                .Include(m => m.Category)
                .Include(m => m.MoviePlatforms)
                    .ThenInclude(mp => mp.Platform)
                .AsNoTracking()
                .SingleOrDefault(m => m.Id == id);
        }
        
        public async Task Create(CreateMovieFormViewModel model)
        {
            string coverName = string.Empty;

            if (model.Cover != null && model.Cover.Length > 0)
            {
                Directory.CreateDirectory(_imagesPath);
                coverName = $"{Guid.NewGuid()}{Path.GetExtension(model.Cover.FileName)}";
                var path = Path.Combine(_imagesPath, coverName);

                await using var stream = File.Create(path);
                await model.Cover.CopyToAsync(stream);
            }

            Movie movie = new()
            {
                Name = model.Name,
                Description = model.Description,
                CategoryId = model.CategoryId,
                Cover = coverName,
                MoviePlatforms = model.SelectedPlatforms
                    .Distinct()
                    .Select(p => new MoviePlatform { PlatformId = p })
                    .ToList()
            };

            await _context.Movies.AddAsync(movie);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie is null) 
                   return false;
            
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();

            if (!string.IsNullOrWhiteSpace(movie.Cover)
                && string.Equals(Path.GetFileName(movie.Cover), movie.Cover, StringComparison.Ordinal))
            {
                var coverPath = Path.Combine(_imagesPath, movie.Cover);
                if (File.Exists(coverPath))
                    File.Delete(coverPath);
            }

            return true;
        }
    }
}