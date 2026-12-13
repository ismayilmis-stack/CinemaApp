using System.Globalization;
using CinemaApp.DAL.Interfaces;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories.File;

public class FileMovieRepository : IMovieRepository
{
    private const char Separator = '|';
    private readonly string _filePath;

    public FileMovieRepository(string filePath)
    {
        _filePath = filePath;
        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
    }

    public List<Movie> GetAll() => Load();

    public Movie? GetById(int id) => Load().FirstOrDefault(m => m.Id == id);

    public void Add(Movie movie)
    {
        ValidateNoSeparator(movie);
        var movies = Load();
        movie.Id = movies.Count == 0 ? 1 : movies.Max(m => m.Id) + 1;
        movies.Add(movie);
        Save(movies);
    }

    public void Update(Movie movie)
    {
        ValidateNoSeparator(movie);
        var movies = Load();
        var existing = movies.FirstOrDefault(m => m.Id == movie.Id);
        if (existing == null) return;

        existing.Title = movie.Title;
        existing.Genre = movie.Genre;
        existing.DurationMinutes = movie.DurationMinutes;
        existing.AgeLimit = movie.AgeLimit;
        Save(movies);
    }

    public void Delete(int id)
    {
        var movies = Load();
        if (movies.RemoveAll(m => m.Id == id) > 0)
            Save(movies);
    }

    private List<Movie> Load()
    {
        if (!System.IO.File.Exists(_filePath))
            return [];

        var movies = new List<Movie>();
        foreach (string line in System.IO.File.ReadAllLines(_filePath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split(Separator);
            if (parts.Length < 5) continue;

            movies.Add(new Movie
            {
                Id = int.Parse(parts[0], CultureInfo.InvariantCulture),
                Title = parts[1],
                Genre = parts[2],
                DurationMinutes = int.Parse(parts[3], CultureInfo.InvariantCulture),
                AgeLimit = int.Parse(parts[4], CultureInfo.InvariantCulture)
            });
        }

        return movies;
    }

    private void Save(List<Movie> movies)
    {
        var lines = movies.Select(m => string.Join(Separator,
            m.Id.ToString(CultureInfo.InvariantCulture),
            m.Title,
            m.Genre,
            m.DurationMinutes.ToString(CultureInfo.InvariantCulture),
            m.AgeLimit.ToString(CultureInfo.InvariantCulture)));

        System.IO.File.WriteAllLines(_filePath, lines);
    }

    private static void ValidateNoSeparator(Movie movie)
    {
        if (movie.Title.Contains(Separator) || movie.Genre.Contains(Separator))
            throw new ArgumentException($"Məlumatda '{Separator}' simvolu ola bilməz");
    }
}