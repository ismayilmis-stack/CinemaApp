using CinemaApp.BLL.Services;
using CinemaApp.DAL.Interfaces;
using CinemaApp.DAL.Repositories.File;
using CinemaApp.DAL.Repositories.InMemory;
namespace CinemaApp.BLL.Services;

public sealed class CinemaServices
{
    public MovieService Movies { get; }
    public SessionService Sessions { get; }
    public TicketService Tickets { get; }
    public ReportService Reports { get; }

    public CinemaServices(StorageType storageType)
    {
        IMovieRepository movieRepo;
        ISessionRepository sessionRepo;
        ITicketRepository ticketRepo;

        switch (storageType)
        {
            case StorageType.InMemory:
                movieRepo = new InMemoryMovieRepository();
                sessionRepo = new InMemorySessionRepository();
                ticketRepo = new InMemoryTicketRepository();
                break;

            case StorageType.File:
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "CinemaApp");
                movieRepo = new FileMovieRepository(Path.Combine(folder, "movies.txt"));
                sessionRepo = new FileSessionRepository(Path.Combine(folder, "sessions.txt"));
                ticketRepo = new FileTicketRepository(Path.Combine(folder, "tickets.txt"));
                break;

            default:
                throw new ArgumentException($"Naməlum saxlama növü: {storageType}");
        }

        Movies = new MovieService(movieRepo, sessionRepo);
        Sessions = new SessionService(sessionRepo, movieRepo, ticketRepo);
        Tickets = new TicketService(ticketRepo, sessionRepo, movieRepo);
        Reports = new ReportService(movieRepo, sessionRepo, ticketRepo);
    }
}