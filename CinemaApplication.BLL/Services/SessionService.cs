using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Interfaces;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories.InMemory;

namespace CinemaApp.BLL.Services;

public class SessionService
{
    private const int CleanupMinutes = 15;
    private const int HallCapacity = 40;
    private static readonly int[] AllowedHalls = [1, 2, 3];

    private readonly ISessionRepository _sessionRepo;
    private readonly IMovieRepository _movieRepo;
    private readonly ITicketRepository _ticketRepo;

    public SessionService()
        : this(new InMemorySessionRepository(), new InMemoryMovieRepository(), new InMemoryTicketRepository())
    {
    }

    public SessionService(ISessionRepository sessionRepo, IMovieRepository movieRepo)
        : this(sessionRepo, movieRepo, new InMemoryTicketRepository())
    {
    }

    public SessionService(
        ISessionRepository sessionRepo,
        IMovieRepository movieRepo,
        ITicketRepository ticketRepo)
    {
        _sessionRepo = sessionRepo;
        _movieRepo = movieRepo;
        _ticketRepo = ticketRepo;
    }

    public List<SessionDto> GetAllSorted()
    {
        return _sessionRepo.GetAll()
            .OrderBy(s => s.StartTime)
            .Select(ToDto)
            .ToList();
    }

    public List<SessionDto> GetTodaySorted()
    {
        DateTime today = DateTime.Today;
        return _sessionRepo.GetAll()
            .Where(s => s.StartTime.Date == today)
            .OrderBy(s => s.StartTime)
            .Select(ToDto)
            .ToList();
    }

    public SessionDto GetById(int id) => ToDto(FindOrThrow(id));

    public void Add(SessionDto dto)
    {
        var movie = FindMovieOrThrow(dto.MovieId);
        ValidateCommon(dto, checkPastTime: true);
        EnsureNoOverlap(dto.Hall, dto.StartTime, movie.DurationMinutes, ignoreSessionId: null);

        var entity = new Session
        {
            MovieId = dto.MovieId,
            Hall = dto.Hall,
            StartTime = dto.StartTime,
            Price = dto.Price
        };

        _sessionRepo.Add(entity);
        dto.Id = entity.Id;
    }

    public void Update(SessionDto dto)
    {
        var existing = FindOrThrow(dto.Id);
        int soldCount = GetSoldCount(dto.Id);

        // Q10: Bileti satılmış seansın filmi və ya zalı dəyişdirilə bilməz
        if (soldCount > 0 && (existing.MovieId != dto.MovieId || existing.Hall != dto.Hall))
            throw new ArgumentException($"Bu seansa {soldCount} bilet satılıb, filmi və ya zalı dəyişdirilə bilməz");

        var movie = FindMovieOrThrow(dto.MovieId);
        bool startChanged = existing.StartTime != dto.StartTime;
        ValidateCommon(dto, checkPastTime: startChanged);
        EnsureNoOverlap(dto.Hall, dto.StartTime, movie.DurationMinutes, ignoreSessionId: dto.Id);

        existing.MovieId = dto.MovieId;
        existing.Hall = dto.Hall;
        existing.StartTime = dto.StartTime;
        existing.Price = dto.Price;

        _sessionRepo.Update(existing);
    }

    public void Delete(int id)
    {
        FindOrThrow(id);

        // Q10: Bileti satılmış seans silinə bilməz
        int soldCount = GetSoldCount(id);
        if (soldCount > 0)
            throw new ArgumentException($"Bu seansa {soldCount} bilet satılıb");

        _sessionRepo.Delete(id);
    }

    private Session FindOrThrow(int id)
    {
        return _sessionRepo.GetById(id)
            ?? throw new ArgumentException($"{id} nömrəli seans tapılmadı");
    }

    private Movie FindMovieOrThrow(int movieId)
    {
        return _movieRepo.GetById(movieId)
            ?? throw new ArgumentException($"{movieId} nömrəli film tapılmadı");
    }

    private int GetSoldCount(int sessionId) =>
        _ticketRepo.GetAll().Count(t => t.SessionId == sessionId);

    private static void ValidateCommon(SessionDto dto, bool checkPastTime)
    {
        if (!AllowedHalls.Contains(dto.Hall))
            throw new ArgumentException("Belə zal yoxdur");

        if (dto.Price <= 0)
            throw new ArgumentException("Qiymət 0-dan böyük olmalıdır");

        if (checkPastTime && dto.StartTime < DateTime.Now)
            throw new ArgumentException("Seans keçmiş vaxtda ola bilməz");
    }

    private void EnsureNoOverlap(int hall, DateTime start, int durationMinutes, int? ignoreSessionId)
    {
        DateTime end = start.AddMinutes(durationMinutes + CleanupMinutes);

        foreach (var other in _sessionRepo.GetAll())
        {
            if (ignoreSessionId.HasValue && other.Id == ignoreSessionId.Value)
                continue;

            if (other.Hall != hall)
                continue;

            var otherMovie = _movieRepo.GetById(other.MovieId);
            int otherDuration = otherMovie?.DurationMinutes ?? 0;
            DateTime otherStart = other.StartTime;
            DateTime otherEnd = otherStart.AddMinutes(otherDuration + CleanupMinutes);

            if (start < otherEnd && otherStart < end)
            {
                string title = otherMovie?.Title ?? "Seans";
                throw new ArgumentException(
                    $"Zal {hall} bu vaxtda məşğuldur: {otherStart:HH:mm}–{otherEnd:HH:mm} '{title}'");
            }
        }
    }

    private SessionDto ToDto(Session s)
    {
        var movie = _movieRepo.GetById(s.MovieId);
        int duration = movie?.DurationMinutes ?? 0;

        return new SessionDto
        {
            Id = s.Id,
            MovieId = s.MovieId,
            MovieTitle = movie?.Title ?? $"Film #{s.MovieId}",
            Hall = s.Hall,
            StartTime = s.StartTime,
            EndTime = s.StartTime.AddMinutes(duration + CleanupMinutes),
            Price = s.Price,
            SoldCount = GetSoldCount(s.Id),
            Capacity = HallCapacity
        };
    }
}