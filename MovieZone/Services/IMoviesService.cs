using MovieZone.Models;
using MovieZone.ViewModels;

namespace MovieZone.Services
{
    public interface IMoviesService
    {
        IEnumerable<Movie> GetAll();
        Movie? GetById(int id);
        Task Create(CreateMovieFormViewModel model);
    }
}
