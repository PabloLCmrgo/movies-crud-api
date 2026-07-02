namespace MoviesCrud.Api.Dtos;

public record MovieDto(int Id, string Name, DateOnly ReleaseYear, string Genre, TimeSpan Duration, int DirectorId);

public record MovieWithDirectorDto(
    int Id,
    string Name,
    DateOnly ReleaseYear,
    string Genre,
    TimeSpan Duration,
    int DirectorId,
    string DirectorName);

public record MovieInputDto(string Name, DateOnly ReleaseYear, string Genre, TimeSpan Duration, int DirectorId);
