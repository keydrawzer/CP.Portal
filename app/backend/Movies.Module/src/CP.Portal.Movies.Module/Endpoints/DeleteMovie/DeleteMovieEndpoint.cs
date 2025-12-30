using CP.Portal.Movies.Module.Services;

using FastEndpoints;

namespace CP.Portal.Movies.Module.Endpoints.DeleteMovie;

internal class DeleteMovieEndpoint(IMovieService movieService) : Endpoint<DeleteMovieRequest>
{
    private readonly IMovieService MovieService = movieService;

    public override void Configure()
    {
        Delete("/api/movies/{MovieId}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(DeleteMovieRequest req, CancellationToken ct)
    {
        await MovieService.DeleteMovieAsync(req.MovieId, ct);
        await Send.NoContentAsync();
    }
}
