using CinemaApp.DAL.Interfaces;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories.InMemory;

public class InMemorySessionRepository : ISessionRepository
{
    private static readonly List<Session> _sessions = [];

    public List<Session> GetAll() => _sessions;

    public Session? GetById(int id) => _sessions.FirstOrDefault(s => s.Id == id);

    public void Add(Session session)
    {
        session.Id = _sessions.Count == 0 ? 1 : _sessions.Max(s => s.Id) + 1;
        _sessions.Add(session);
    }

    public void Update(Session session)
    {
        var existing = GetById(session.Id);
        if (existing == null) return;

        existing.MovieId = session.MovieId;
        existing.Hall = session.Hall;
        existing.StartTime = session.StartTime;
        existing.Price = session.Price;
    }

    public void Delete(int id) => _sessions.RemoveAll(s => s.Id == id);
}