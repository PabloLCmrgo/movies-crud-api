using MoviesCrud.Api.Dtos;

namespace MoviesCrud.Api.Services;

public interface IMovieService
{
    Task<IEnumerable<MovieWithDirectorDto>> GetAllAsync();
    Task<MovieDto?> GetByIdAsync(int id);
    Task<MovieDto> CreateAsync(MovieInputDto input);
    Task<MovieDto?> UpdateAsync(int id, MovieInputDto input);
    Task<bool> DeleteAsync(int id);
}
