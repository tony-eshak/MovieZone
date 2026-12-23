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
            var Movies = _moviesService.GetAll();
            return View(Movies);
        }
        
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
//