using MovieZone.Controllers;

namespace MovieZone.Services
{
    public interface IMoviesService
    {
        Task Create(CreateMovieFormViewModel Movie);
    }
}
