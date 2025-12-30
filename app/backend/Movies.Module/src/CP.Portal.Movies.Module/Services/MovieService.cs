
using CP.Portal.Movies.Module.Data.Domain;
using CP.Portal.Movies.Module.Data.Repositories;

namespace CP.Portal.Movies.Module.Services;

internal class MovieService(IMovieRepository movieRepository) : IMovieService
{
    private readonly IMovieRepository MovieRepository = movieRepository;
    public async Task CreateMovieAsync(Movie newMovie, CancellationToken ct)
    {
        await MovieRepository.AddAsync(newMovie);
        await MovieRepository.SaveChangesAsync(ct);

    }
    public async Task DeleteMovieAsync(Guid id, CancellationToken ct)
    {
        var movieToDelete = await MovieRepository.GetByIdAsync(id, ct);

        if (movieToDelete is not null)
        {
            await MovieRepository.DeleteAsync(movieToDelete);
            await MovieRepository.SaveChangesAsync(ct);
        }
    }
    public Task<Movie?> GetMovieByIdAsync(Guid id, CancellationToken ct)
    {
        return MovieRepository.GetByIdAsync(id, ct);
    }
    public Task<List<Movie>> ListMovieAsync(CancellationToken ct)
    {
        return MovieRepository.ListAsync(ct);
    }
    public async Task UpdateMoviePriceAsync(Guid id, decimal newPrice, CancellationToken ct)
    {
        var movieToUpdate = await MovieRepository.GetByIdAsync(id, ct);

        if (movieToUpdate is not null)
        {
            movieToUpdate.UpdatePrice(newPrice);
            await MovieRepository.SaveChangesAsync(ct);
        }
    }
}
