using CP.Core.Contracts.Core;

namespace CP.Portal.Movies.Module.Endpoints.UpdateMoviePrice;

internal sealed class UpdateMoviePriceRequestValidator : IValidator<UpdateMoviePriceRequest>
{
    public IEnumerable<ValidationError> Validate(UpdateMoviePriceRequest req)
    {
       if (req.NewPrice <= 0)
       {
            yield return new ValidationError(
                                            nameof(req.NewPrice),
                                            "The new price must be greater than zero."
                                        );
       }
    }
}