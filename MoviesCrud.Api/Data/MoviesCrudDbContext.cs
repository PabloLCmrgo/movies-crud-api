using Microsoft.EntityFrameworkCore;
using MoviesCrud.Api.Models;

namespace MoviesCrud.Api.Data;

public class MoviesCrudDbContext : DbContext
{
    public MoviesCrudDbContext(DbContextOptions<MoviesCrudDbContext> options) : base(options) { }

    public DbSet<Director> Directors => Set<Director>();
    public DbSet<Movie> Movies => Set<Movie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Director>(entity =>
        {
            entity.Property(d => d.Name).IsRequired().HasMaxLength(200);
            entity.Property(d => d.Nationality).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.Property(m => m.Name).IsRequired().HasMaxLength(200);
            entity.Property(m => m.Genre).IsRequired().HasMaxLength(100);

            entity.HasOne(m => m.Director)
                .WithMany(d => d.Movies)
                .HasForeignKey(m => m.DirectorId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Director>().HasData(
            new Director { Id = 1, Name = "Christopher Nolan", Nationality = "British-American", Age = 54, Active = true },
            new Director { Id = 2, Name = "Greta Gerwig", Nationality = "American", Age = 41, Active = true }
        );

        modelBuilder.Entity<Movie>().HasData(
            new Movie { Id = 1, Name = "Oppenheimer", ReleaseYear = new DateOnly(2023, 7, 21), Genre = "Drama", Duration = new TimeSpan(3, 0, 0), DirectorId = 1 },
            new Movie { Id = 2, Name = "Barbie", ReleaseYear = new DateOnly(2023, 7, 21), Genre = "Comedy", Duration = new TimeSpan(1, 54, 0), DirectorId = 2 }
        );
    }
}
