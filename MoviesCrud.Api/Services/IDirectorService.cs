using MoviesCrud.Api.Dtos;

namespace MoviesCrud.Api.Services;

public interface IDirectorService
{
    Task<IEnumerable<DirectorDto>> GetAllAsync();
    Task<DirectorDto?> GetByIdAsync(int id);
    Task<DirectorDto> CreateAsync(DirectorInputDto input);
    Task<DirectorDto?> UpdateAsync(int id, DirectorInputDto input);
    Task<bool> DeleteAsync(int id);
}
