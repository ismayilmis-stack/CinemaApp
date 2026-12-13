using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Interfaces;

namespace CinemaApp.BLL.Services;

public class ReportService
{
    private const int HallCapacity = 40;
    private readonly IMovieRepository _movieRepo;
    private readonly ISessionRepository _sessionRepo;
    private readonly ITicketRepository _ticketRepo;

    public ReportService(
        IMovieRepository movieRepo,
        ISessionRepository sessionRepo,
        ITicketRepository ticketRepo)
    {
        _movieRepo = movieRepo;
        _sessionRepo = sessionRepo;
        _ticketRepo = ticketRepo;
    }

    public List<MovieRevenueDto> GetMovieRevenueReport(out int totalTickets, out decimal totalRevenue)
    {
        var movies = _movieRepo.GetAll();
        var sessions = _sessionRepo.GetAll().ToDictionary(s => s.Id);
        var tickets = _ticketRepo.GetAll();

        var statsByMovie = tickets
            .Where(t => sessions.ContainsKey(t.SessionId))
            .GroupBy(t => sessions[t.SessionId].MovieId)
            .ToDictionary(
                g => g.Key,
                g => (Count: g.Count(), Revenue: g.Sum(t => t.Price)));

        var result = movies.Select(m =>
        {
            statsByMovie.TryGetValue(m.Id, out var stat);
            return new MovieRevenueDto
            {
                MovieId = m.Id,
                MovieTitle = m.Title,
                TicketCount = stat.Count,
                TotalRevenue = stat.Revenue
            };
        })
        .OrderByDescending(x => x.TotalRevenue)
        .ThenBy(x => x.MovieTitle)
        .ToList();

        totalTickets = result.Sum(x => x.TicketCount);
        totalRevenue = result.Sum(x => x.TotalRevenue);
        return result;
    }

    public List<SessionOccupancyDto> GetSessionOccupancyReport()
    {
        var movies = _movieRepo.GetAll().ToDictionary(m => m.Id);
        var sessions = _sessionRepo.GetAll().OrderBy(s => s.StartTime).ToList();
        var tickets = _ticketRepo.GetAll();

        return sessions.Select(s =>
        {
            int sold = tickets.Count(t => t.SessionId == s.Id);
            double percent = HallCapacity == 0 ? 0 : Math.Round(sold * 100.0 / HallCapacity, 1);
            movies.TryGetValue(s.MovieId, out var movie);

            return new SessionOccupancyDto
            {
                SessionId = s.Id,
                MovieTitle = movie?.Title ?? $"Film #{s.MovieId}",
                Hall = s.Hall,
                StartTime = s.StartTime,
                SoldCount = sold,
                Capacity = HallCapacity,
                OccupancyPercent = percent
            };
        }).ToList();
    }
}