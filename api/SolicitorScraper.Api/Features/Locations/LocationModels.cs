using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SolicitorScraper.Api.Features.Locations;

public record Location
{
    [JsonConstructor]
    public Location(Guid id, string name)
    {
        Id = ValidateId(id);
        Name = ValidateName(name).Trim();
    }

    public Guid Id { get; }
    public string Name { get; }

    public static bool IsValidId(Guid id) => id != Guid.Empty;
    private static Guid ValidateId(Guid id) => IsValidId(id) ? id : throw new ArgumentException("Id cannot be empty.", nameof(Id));
    public static bool IsValidName(string name) => !string.IsNullOrWhiteSpace(name);
    private static string ValidateName(string name) => IsValidName(name) ? name : throw new ArgumentException("Name cannot be null or whitespace.", nameof(Name));
}

public record AddLocationCommand(
    [Required]
    [StringLength(100, MinimumLength = 1)]
    string Name
);