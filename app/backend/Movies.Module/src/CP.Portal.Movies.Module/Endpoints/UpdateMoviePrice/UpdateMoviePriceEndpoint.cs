
using CP.Core.Contracts.Core;
using CP.Portal.Movies.Module.Services;

namespace CP.Portal.Movies.Module.Endpoints.UpdateMoviePrice;

internal class UpdateMoviePriceEndpoint(IMovieService movieService) : ValidatedEndpoint<UpdateMoviePriceRequest>
{
    private readonly IMovieService MovieService = movieService;
    public override void Configure()
    {
        Put("/api/movies/{MovieId}/price");
        AllowAnonymous();
    }
    protected override async Task OnValidatedAsync(UpdateMoviePriceRequest req, CancellationToken ct)
    {
        await MovieService.UpdateMoviePriceAsync(req.MovieId, req.NewPrice, ct);
        await Send.NoContentAsync();
    }
}
