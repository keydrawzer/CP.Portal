using System;
using System.Collections.Generic;
using System.Text;

using CP.Portal.Movies.Module.Services;

using FastEndpoints;

namespace CP.Portal.Movies.Module.Endpoints.GetMovieById;

internal class GetMovieByIdEndoint(IMovieService movieService)
    : Endpoint<GetMovieByIdRequest, MovieResponse>
{
    private readonly IMovieService MovieService = movieService;

    public override void Configure()
    {
        Get("api/movies/{MovieId}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetMovieByIdRequest req, CancellationToken ct)
    {
        var movie = await MovieService.GetMovieByIdAsync(req.MovieId, ct);

        if (movie is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(movie!.ToMovieResponse(), ct);
    }
}
