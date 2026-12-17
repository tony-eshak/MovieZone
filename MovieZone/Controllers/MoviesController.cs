using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MovieZone.Models;
using MovieZone.ViewModels;

namespace MovieZone.Controllers
{
    public class MoviesController : Controller
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly DBcontext _context;
        private readonly ICategoriesService _categoriesService;
        private readonly IWebHostEnvironment _env;

        public MoviesController(DBcontext context, ICategoriesService categoriesService, IWebHostEnvironment env)
        {
            _context = context;
            _categoriesService = categoriesService;
            _env = env;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var viewModel = new MovieZoneViewModel
            {
                Categories = _categoriesService.GetSelectLists(),
                Platforms = await GetPlatformsSelectListAsync()
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MovieZoneViewModel model)
        {
            if (model.Cover != null &&
                !AllowedExtensions.Contains(Path.GetExtension(model.Cover.FileName).ToLowerInvariant()))
            {
                ModelState.AddModelError(nameof(model.Cover), "Only .jpg, .jpeg, .png or .webp images are allowed.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    string coverPath = string.Empty;
                    if (model.Cover != null && model.Cover.Length > 0)
                    {
                        var moviesFolder = Path.Combine(_env.WebRootPath, "assets", "Images", "Movies");
                        Directory.CreateDirectory(moviesFolder);

                        string extension = Path.GetExtension(model.Cover.FileName);
                        string newFileName = $"{Guid.NewGuid()}{extension}";
                        var uploadPath = Path.Combine(moviesFolder, newFileName);

                        await using var stream = new FileStream(uploadPath, FileMode.Create);
                        await model.Cover.CopyToAsync(stream);

                        coverPath = $"/assets/Images/Movies/{newFileName}";
                    }

                    var movie = new Movie
                    {
                        Name = model.Name,
                        Description = model.Description,
                        Cover = coverPath,
                        CategoryId = model.CategoryId
                    };

                    AttachSelectedPlatforms(movie, model.SelectedPlatformIds);

                    _context.Movies.Add(movie);
                    await _context.SaveChangesAsync();

                    return RedirectToAction("Index", "Home");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, "Error saving movie: " + ex.Message);
                }
            }

            model.Categories = _categoriesService.GetSelectLists();
            model.Platforms = await GetPlatformsSelectListAsync();
            return View(model);
        }

        private async Task<IEnumerable<SelectListItem>> GetPlatformsSelectListAsync()
        {
            return await _context.Platforms
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Name
                })
                .ToListAsync();
        }

        private static void AttachSelectedPlatforms(Movie movie, IEnumerable<int>? selectedPlatformIds)
        {
            if (selectedPlatformIds == null)
            {
                return;
            }

            foreach (var platformId in selectedPlatformIds.Distinct())
            {
                movie.MoviePlatforms.Add(new MoviePlatform
                {
                    PlatformId = platformId
                });
            }
        }
    }
}