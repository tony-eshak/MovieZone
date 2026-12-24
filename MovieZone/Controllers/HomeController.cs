using Microsoft.AspNetCore.Mvc;
using MovieZone.Models;
using System.Diagnostics;

namespace MovieZone.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMoviesService _moviesService;

        public HomeController(IMoviesService moviesService)
        {
            _moviesService = moviesService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Search(string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                ViewData["SearchError"] = "Enter a movie name to search.";
                return View("Index");
            }

            if (!_moviesService.GetAll(searchTerm).Any())
            {
                ViewData["SearchTerm"] = searchTerm;
                ViewData["SearchError"] = $"No movie matching \"{searchTerm}\" was found.";
                return View("Index");
            }

            return RedirectToAction("Index", "Movies", new { searchTerm });
        }
        
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}