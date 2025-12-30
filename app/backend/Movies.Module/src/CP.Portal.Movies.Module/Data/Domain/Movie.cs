using System.ComponentModel.DataAnnotations.Schema;

namespace CP.Portal.Movies.Module.Data.Domain;

internal class Movie
{
    public Guid MovieId { get; private set; } = Guid.CreateVersion7();
    public string Title { get; private set; } = string.Empty;
    public string? OriginalTitle { get; private set; }
    public string? Synopsys { get; private set; }
    public DateOnly ReleaseYear { get; private set; }
    public int DurationMinutes { get; private set; }
    public string? Language { get; private set;}
    public decimal RentalPrice { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public ICollection<MovieCast> Casts { get; } = [];
    public ICollection<MovieCrew> Crewers { get; } = [];
    public ICollection<MovieGenre> MovieGenres { get; } = [];


    //Projections
    [NotMapped]
    public IEnumerable<Genre> Genres => MovieGenres
                                        .Select(mg => mg.Genre!)
                                        .Where(g => g is not null);

    [NotMapped]
    public IEnumerable<Person> CastMembers => Casts
                                            .Select(mc => mc.Person!)
                                            .Where(p => p is not null);

    [NotMapped]
    public IEnumerable<Person> CrewPeople => Crewers
                                            .Select(mc => mc.Person!)
                                            .Where(p => p is not null);

    internal Movie(
        string title,
        DateOnly releaseYear,
        int durationMinutes,
        string language,
        decimal rentalPrice,
        string? originalTitle = null,
        string? synopsys = null
        )
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "Title cannot be null, empty or whitespace.",
                nameof(title)
            );
        }

        if (synopsys is not null && synopsys.Length > 4000) { 
            throw new ArgumentException(
                "Synopsys cannot exceed 4000 characters.",
                nameof(synopsys)
            );
        }

        if (rentalPrice < 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(rentalPrice),
                "Rental price cannot be negative."                
            );
        }

        Title = title.Trim();
        OriginalTitle = originalTitle?.Trim();
        Synopsys = synopsys?.Trim();
        ReleaseYear = releaseYear;
        DurationMinutes = durationMinutes;
        Language = language.Trim();
        RentalPrice = rentalPrice;        
    }

    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice < 0m)
        {
            throw new ArgumentOutOfRangeException(
                nameof(newPrice),
                "Rental price can not be negative."                
            );
        }

        if(newPrice == RentalPrice)
        {
            return;
        }

        RentalPrice = newPrice;

    }
}
