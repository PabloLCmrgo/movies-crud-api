namespace MoviesCrud.Api.Dtos;

public record DirectorDto(int Id, string Name, string Nationality, int? Age, bool Active);

public record DirectorInputDto(string Name, string Nationality, int? Age, bool Active);
