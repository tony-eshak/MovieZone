namespace MovieZone.Services
{
    public interface IMoviesService
    {
        IEnumerable<Movie> GetAll(string? searchTerm = null);
        Movie? GetById(int id);
        Task Create(CreateMovieFormViewModel model);
        Task<bool> Delete(int id);

       // Task<bool> Edit(int id);

    }
}
