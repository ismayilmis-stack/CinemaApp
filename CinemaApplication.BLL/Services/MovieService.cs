using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Interfaces;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories.InMemory;

namespace CinemaApp.BLL.Services;

public class MovieService
{
    private static readonly int[] AllowedAgeLimits = [0, 6, 12, 16, 18];
    private readonly IMovieRepository _movieRepo;
    private readonly ISessionRepository _sessionRepo;

    public MovieService()
        : this(new InMemoryMovieRepository(), new InMemorySessionRepository())
    {
    }

    public MovieService(IMovieRepository movieRepo, ISessionRepository sessionRepo)
    {
        _movieRepo = movieRepo;
        _sessionRepo = sessionRepo;
    }

    public List<MovieDto> GetAll() => _movieRepo.GetAll().Select(ToDto).ToList();

    public List<MovieDto> SearchByTitle(string query)
    {
        string q = (query ?? "").Trim();
        if (string.IsNullOrWhiteSpace(q))
            return GetAll();

        return _movieRepo.GetAll()
            .Where(m => m.Title.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Select(ToDto)
            .ToList();
    }

    public MovieDto GetById(int id)
    {
        var movie = _movieRepo.GetById(id)
            ?? throw new ArgumentException($"{id} nömrəli film tapılmadı");
        return ToDto(movie);
    }

    public void Add(MovieDto dto)
    {
        Validate(dto);
        EnsureUniqueTitle(dto.Title, ignoreId: null);

        var entity = new Movie
        {
            Title = dto.Title.Trim(),
            Genre = dto.Genre.Trim(),
            DurationMinutes = dto.DurationMinutes,
            AgeLimit = dto.AgeLimit
        };

        _movieRepo.Add(entity);
        dto.Id = entity.Id;
    }

    public void Update(MovieDto dto)
    {
        var existing = _movieRepo.GetById(dto.Id)
            ?? throw new ArgumentException($"{dto.Id} nömrəli film tapılmadı");

        Validate(dto);
        EnsureUniqueTitle(dto.Title, ignoreId: dto.Id);

        existing.Title = dto.Title.Trim();
        existing.Genre = dto.Genre.Trim();
        existing.DurationMinutes = dto.DurationMinutes;
        existing.AgeLimit = dto.AgeLimit;

        _movieRepo.Update(existing);
    }

    public void Delete(int id)
    {
        _ = _movieRepo.GetById(id)
            ?? throw new ArgumentException($"{id} nömrəli film tapılmadı");

        if (_sessionRepo.GetAll().Any(s => s.MovieId == id))
            throw new ArgumentException("Bu filmə bağlı seans var, əvvəl seansı silin");

        _movieRepo.Delete(id);
    }

    private void EnsureUniqueTitle(string title, int? ignoreId)
    {
        string norm = title.Trim();
        bool exists = _movieRepo.GetAll().Any(m =>
            (!ignoreId.HasValue || m.Id != ignoreId.Value) &&
            string.Equals(m.Title.Trim(), norm, StringComparison.OrdinalIgnoreCase));

        if (exists)
            throw new ArgumentException($"'{norm}' adlı film artıq mövcuddur");
    }

    private static void Validate(MovieDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Filmin adı boş ola bilməz");

        if (string.IsNullOrWhiteSpace(dto.Genre))
            throw new ArgumentException("Janr boş ola bilməz");

        if (dto.DurationMinutes < 30 || dto.DurationMinutes > 300)
            throw new ArgumentException("Müddət 30 ilə 300 dəqiqə arasında olmalıdır");

        if (!AllowedAgeLimits.Contains(dto.AgeLimit))
            throw new ArgumentException("Yaş həddi 0, 6, 12, 16 və ya 18 olmalıdır");
    }

    private static MovieDto ToDto(Movie m) => new()
    {
        Id = m.Id,
        Title = m.Title,
        Genre = m.Genre,
        DurationMinutes = m.DurationMinutes,
        AgeLimit = m.AgeLimit
    };
}