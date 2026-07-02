namespace MoviesCrud.Api.Models;

public class Movie
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // DateOnly serializa a JSON como "yyyy-MM-dd", igual que <input type="date"> en Angular.
    public DateOnly ReleaseYear { get; set; }

    public string Genre { get; set; } = string.Empty;

    // TimeSpan serializa a JSON como "HH:mm:ss", igual que el formato validado en el form de Angular.
    public TimeSpan Duration { get; set; }

    public int DirectorId { get; set; }
    public Director? Director { get; set; }
}
