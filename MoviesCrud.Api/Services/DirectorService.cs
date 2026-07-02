using Microsoft.EntityFrameworkCore;
using MoviesCrud.Api.Data;
using MoviesCrud.Api.Dtos;
using MoviesCrud.Api.Models;

namespace MoviesCrud.Api.Services;

public class DirectorService : IDirectorService
{
    private readonly MoviesCrudDbContext _context;

    public DirectorService(MoviesCrudDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DirectorDto>> GetAllAsync()
    {
        return await _context.Directors
            .Select(d => new DirectorDto(d.Id, d.Name, d.Nationality, d.Age, d.Active))
            .ToListAsync();
    }

    public async Task<DirectorDto?> GetByIdAsync(int id)
    {
        return await _context.Directors
            .Where(d => d.Id == id)
            .Select(d => new DirectorDto(d.Id, d.Name, d.Nationality, d.Age, d.Active))
            .FirstOrDefaultAsync();
    }

    public async Task<DirectorDto> CreateAsync(DirectorInputDto input)
    {
        var director = new Director
        {
            Name = input.Name,
            Nationality = input.Nationality,
            Age = input.Age,
            Active = input.Active
        };

        _context.Directors.Add(director);
        await _context.SaveChangesAsync();

        return new DirectorDto(director.Id, director.Name, director.Nationality, director.Age, director.Active);
    }

    public async Task<DirectorDto?> UpdateAsync(int id, DirectorInputDto input)
    {
        var director = await _context.Directors.FindAsync(id);
        if (director is null) return null;

        director.Name = input.Name;
        director.Nationality = input.Nationality;
        director.Age = input.Age;
        director.Active = input.Active;

        await _context.SaveChangesAsync();

        return new DirectorDto(director.Id, director.Name, director.Nationality, director.Age, director.Active);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var director = await _context.Directors.FindAsync(id);
        if (director is null) return false;

        _context.Directors.Remove(director);
        await _context.SaveChangesAsync();
        return true;
    }
}
