using Microsoft.EntityFrameworkCore;
using MoviesCrud.Api.Data;
using MoviesCrud.Api.Dtos;
using MoviesCrud.Api.Models;

namespace MoviesCrud.Api.Services;

public class MovieService : IMovieService
{
    private readonly MoviesCrudDbContext _context;

    public MovieService(MoviesCrudDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MovieWithDirectorDto>> GetAllAsync()
    {
        return await _context.Movies
            .Include(m => m.Director)
            .Select(m => new MovieWithDirectorDto(
                m.Id, m.Name, m.ReleaseYear, m.Genre, m.Duration, m.DirectorId, m.Director!.Name))
            .ToListAsync();
    }

    public async Task<MovieDto?> GetByIdAsync(int id)
    {
        return await _context.Movies
            .Where(m => m.Id == id)
            .Select(m => new MovieDto(m.Id, m.Name, m.ReleaseYear, m.Genre, m.Duration, m.DirectorId))
            .FirstOrDefaultAsync();
    }

    public async Task<MovieDto> CreateAsync(MovieInputDto input)
    {
        var movie = new Movie
        {
            Name = input.Name,
            ReleaseYear = input.ReleaseYear,
            Genre = input.Genre,
            Duration = input.Duration,
            DirectorId = input.DirectorId
        };

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        return new MovieDto(movie.Id, movie.Name, movie.ReleaseYear, movie.Genre, movie.Duration, movie.DirectorId);
    }

    public async Task<MovieDto?> UpdateAsync(int id, MovieInputDto input)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie is null) return null;

        movie.Name = input.Name;
        movie.ReleaseYear = input.ReleaseYear;
        movie.Genre = input.Genre;
        movie.Duration = input.Duration;
        movie.DirectorId = input.DirectorId;

        await _context.SaveChangesAsync();

        return new MovieDto(movie.Id, movie.Name, movie.ReleaseYear, movie.Genre, movie.Duration, movie.DirectorId);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie is null) return false;

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
        return true;
    }
}
