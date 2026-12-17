using MovieZone.Controllers;

namespace MovieZone.Services
{
    public class MoviesService : IMoviesService
    {
        private readonly DBcontext _context;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly string _imagesPath;

        public MoviesService(DBcontext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _WebHostEnvironment = webHostEnvironment;
            _imagesPath = $"{_WebHostEnvironment.WebRootPath}/assets/Images/Movies";
        }
       
        public IEnumerable<SelectListItem> GetSelectLists()
        {
            return _context.Platforms
                .OrderBy(p => p.Name)
                .AsNoTracking()
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Name
                })
                .ToList();
        }
        public async Task Create(CreateMovieFormViewModel model)
        {
            var CoverName = $"{Guid.NewGuid()}{Path.GetExtension(model.Cover.FileName)}";

            var path = Path.Combine(_imagesPath, CoverName);

            using var stream = File.Create(path);
            await model.Cover.CopyToAsync(stream);

            Movie movie = new()
            {
                Name = model.Name,
                Description = model.Description,
                CategoryId = model.CategoryId,
                Cover = model.Cover.ToString(),
                MoviePlatforms = model.SelectedPlatforms.Select(p => new MoviePlatform { PlatformId = p }).ToList()
            };
            _context.Add(movie);
            _context.SaveChanges();
        }
    }
}
