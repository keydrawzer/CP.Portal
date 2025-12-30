namespace CP.Portal.Movies.Module.Data.Domain;

internal class Person
{
    internal Person(Guid personId, string? name, DateTime birthDate, string? bio = null)
    {
        PersonId = personId;
        Name = name;
        BirthDate = birthDate;
        Bio = bio;
    }

    public Guid PersonId { get; private set; } = Guid.CreateVersion7();
    public string? Name { get; private set; }
    public DateTime BirthDate { get; private set; }
    public string? Bio { get; private set; }
    public ICollection<MovieCast> Casts { get; } = [];
    public ICollection<MovieCrew> Crewers { get; } = [];
}
