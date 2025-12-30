


using CP.Core.Contracts.Core;

namespace CP.Portal.Movies.Module.Endpoints.CreateMovie;

internal sealed class CreateMovieRequestValidator : IValidator<CreateMovieRequest>
{
    public IEnumerable<ValidationError> Validate(CreateMovieRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Title))
        {
            yield return new ValidationError(
                nameof(req.Title),
                "Title cannot be null, empty or whitespace."
            );
        }

        if(string.IsNullOrEmpty(req.Description))
        {
            yield return new ValidationError(
                nameof(req.Description),
                "Description cannot be null or empty."
            );
        }

        if (req.DurationMinutes <= 0)
        {
            yield return new ValidationError(
                nameof(req.DurationMinutes),
                "DurationMinutes must be greater than zero."
            );
        }

        if (req.Price < 0)
        {
            yield return new ValidationError(
                nameof(req.Price),
                "Price cannot be negative."
            );
        }
    }
}
