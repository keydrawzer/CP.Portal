using CP.Portal.Movies.Module.Data.Domain;

namespace CP.Portal.Movies.Module.Data.Repositories;

internal interface IMovieRepository : IReadOnlyMovieRepository
{
    public Task AddAsync(Movie movie);
    public Task DeleteAsync(Movie movie);
    public Task SaveChangesAsync(CancellationToken ct);
}
