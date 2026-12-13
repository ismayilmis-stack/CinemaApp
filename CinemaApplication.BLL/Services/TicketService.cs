using CinemaApp.BLL.DTOs;
using CinemaApp.DAL.Interfaces;
using CinemaApp.DAL.Models;
using CinemaApp.DAL.Repositories.InMemory;

namespace CinemaApp.BLL.Services;

public class TicketService
{
    private const int Rows = 5;
    private const int SeatsPerRow = 8;

    private readonly ITicketRepository _ticketRepo;
    private readonly ISessionRepository _sessionRepo;
    private readonly IMovieRepository _movieRepo;

    public TicketService()
        : this(new InMemoryTicketRepository(), new InMemorySessionRepository(), new InMemoryMovieRepository())
    {
    }

    public TicketService(
        ITicketRepository ticketRepo,
        ISessionRepository sessionRepo,
        IMovieRepository movieRepo)
    {
        _ticketRepo = ticketRepo;
        _sessionRepo = sessionRepo;
        _movieRepo = movieRepo;
    }

    public SeatMapDto GetSeatMap(int sessionId)
    {
        var session = FindSessionOrThrow(sessionId);
        var movie = _movieRepo.GetById(session.MovieId);
        var sold = _ticketRepo.GetAll()
            .Where(t => t.SessionId == sessionId)
            .Select(t => new SeatPosition(t.Row, t.Seat))
            .ToList();

        return new SeatMapDto
        {
            SessionId = session.Id,
            MovieTitle = movie?.Title ?? $"Film #{session.MovieId}",
            Hall = session.Hall,
            StartTime = session.StartTime,
            Price = session.Price,
            AgeLimit = movie?.AgeLimit ?? 0,
            Rows = Rows,
            SeatsPerRow = SeatsPerRow,
            SoldSeats = sold
        };
    }

    public List<TicketDto> GetBySession(int sessionId)
    {
        var session = FindSessionOrThrow(sessionId);
        var movie = _movieRepo.GetById(session.MovieId);

        return _ticketRepo.GetAll()
            .Where(t => t.SessionId == sessionId)
            .OrderBy(t => t.Row)
            .ThenBy(t => t.Seat)
            .Select(t => ToDto(t, session, movie))
            .ToList();
    }

    public TicketDto SellTicket(int sessionId, int row, int seat, string customerName, int customerAge)
    {
        var session = FindSessionOrThrow(sessionId);
        var movie = _movieRepo.GetById(session.MovieId);

        if (row < 1 || row > Rows || seat < 1 || seat > SeatsPerRow)
            throw new ArgumentException($"Sıra 1-{Rows}, yer 1-{SeatsPerRow} aralığında olmalıdır");

        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("Müştərinin adı boş ola bilməz");

        if (customerAge <= 0)
            throw new ArgumentException("Müştərinin yaşı düzgün daxil edilməlidir");

        int ageLimit = movie?.AgeLimit ?? 0;
        if (customerAge < ageLimit)
            throw new ArgumentException($"Bu film {ageLimit}+ yaş üçündür, müştərinin yaşı uyğun deyil");

        bool taken = _ticketRepo.GetAll().Any(t =>
            t.SessionId == sessionId && t.Row == row && t.Seat == seat);

        if (taken)
            throw new ArgumentException($"Sıra {row}, yer {seat} artıq satılıb");

        var entity = new Ticket
        {
            SessionId = sessionId,
            Row = row,
            Seat = seat,
            CustomerName = customerName.Trim(),
            Price = session.Price,
            SoldAt = DateTime.Now
        };

        _ticketRepo.Add(entity);
        return ToDto(entity, session, movie);
    }

    public TicketDto RefundTicket(int ticketId)
    {
        var ticket = _ticketRepo.GetById(ticketId)
            ?? throw new ArgumentException($"{ticketId} nömrəli bilet tapılmadı");

        var session = _sessionRepo.GetById(ticket.SessionId);
        var movie = session != null ? _movieRepo.GetById(session.MovieId) : null;
        var dto = ToDto(ticket, session, movie);

        _ticketRepo.Delete(ticketId);
        return dto;
    }

    private Session FindSessionOrThrow(int sessionId)
    {
        return _sessionRepo.GetById(sessionId)
            ?? throw new ArgumentException($"{sessionId} nömrəli seans tapılmadı");
    }

    private static TicketDto ToDto(Ticket t, Session? session, Movie? movie) => new()
    {
        Id = t.Id,
        SessionId = t.SessionId,
        MovieTitle = movie?.Title ?? $"Film #{session?.MovieId ?? 0}",
        Hall = session?.Hall ?? 0,
        SessionStartTime = session?.StartTime ?? t.SoldAt,
        Row = t.Row,
        Seat = t.Seat,
        CustomerName = t.CustomerName,
        Price = t.Price,
        SoldAt = t.SoldAt
    };
}