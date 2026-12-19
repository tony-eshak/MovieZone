using MovieZone.Models;
using MovieZone.ViewModels;

namespace MovieZone.Services
{
    public interface IMoviesService
    {
        IEnumerable<Movie> GetAll();
        Task Create(CreateMovieFormViewModel model);
    }
}
