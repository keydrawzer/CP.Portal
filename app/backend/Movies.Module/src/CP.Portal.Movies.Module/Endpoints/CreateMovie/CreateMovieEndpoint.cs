
using CP.Core.Contracts.Core;
using CP.Portal.Movies.Module.Services;

namespace CP.Portal.Movies.Module.Endpoints.CreateMovie;

internal class CreateMovieEndpoint(IMovieService movieService) : ValidatedEndpoint<CreateMovieRequest>
{
    private readonly IMovieService MovieService = movieService;
    public override void Configure()
    {
        Post("/api/movies");
        AllowAnonymous();
    }

    protected override async Task OnValidatedAsync(CreateMovieRequest req, CancellationToken ct)
    {
        var movie = req.ToMovie();
        await MovieService.CreateMovieAsync(movie, ct);

        await Send.OkAsync();
    }
}


