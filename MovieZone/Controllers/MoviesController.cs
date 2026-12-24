using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MovieZone.ViewModels;

namespace MovieZone.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ICategoriesService _categoriesService;
        private readonly IPlatformsService _platformsService;
        private readonly IMoviesService _moviesService;

        public MoviesController(
            ICategoriesService categoriesService,
            IPlatformsService platformsService,
            IMoviesService moviesService)
        {
            _categoriesService = categoriesService;
            _platformsService = platformsService;
            _moviesService = moviesService;
        }

        public IActionResult Index(string? searchTerm)
        {
            var movies = _moviesService.GetAll(searchTerm);
            return View(movies);
        }

        public IActionResult Details(int id)
        {
            var movie = _moviesService.GetById(id);
            if (movie is null)
                return NotFound();

            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _moviesService.Delete(id))
                return NotFound();

            return RedirectToAction(nameof(Index));
        }


        //[HttpDelete("{id}")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    if (!await _moviesService.Delete(id))
        //        return NotFound();

        //    return RedirectToAction(nameof(Index));
        //}


        [HttpGet]
        public IActionResult Create()
        {
            var viewModel = new CreateMovieFormViewModel
            {
                Categories = _categoriesService.GetSelectLists(),
                Platforms = _platformsService.GetSelectLists()
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMovieFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = _categoriesService.GetSelectLists();
                model.Platforms = _platformsService.GetSelectLists();
                return View(model);
            }

            await _moviesService.Create(model);

            return RedirectToAction(nameof(Index));
        }
    }
}
