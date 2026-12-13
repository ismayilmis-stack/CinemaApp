using System.Globalization;
using CinemaApp.DAL.Interfaces;
using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Repositories.File;

public class FileSessionRepository : ISessionRepository
{
    private const char Separator = '|';
    private const string DateFormat = "yyyy-MM-dd HH:mm";
    private readonly string _filePath;

    public FileSessionRepository(string filePath)
    {
        _filePath = filePath;
        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
    }

    public List<Session> GetAll() => Load();

    public Session? GetById(int id) => Load().FirstOrDefault(s => s.Id == id);

    public void Add(Session session)
    {
        var sessions = Load();
        session.Id = sessions.Count == 0 ? 1 : sessions.Max(s => s.Id) + 1;
        sessions.Add(session);
        Save(sessions);
    }

    public void Update(Session session)
    {
        var sessions = Load();
        var existing = sessions.FirstOrDefault(s => s.Id == session.Id);
        if (existing == null) return;

        existing.MovieId = session.MovieId;
        existing.Hall = session.Hall;
        existing.StartTime = session.StartTime;
        existing.Price = session.Price;
        Save(sessions);
    }

    public void Delete(int id)
    {
        var sessions = Load();
        if (sessions.RemoveAll(s => s.Id == id) > 0)
            Save(sessions);
    }

    private List<Session> Load()
    {
        if (!System.IO.File.Exists(_filePath))
            return [];

        var sessions = new List<Session>();
        foreach (string line in System.IO.File.ReadAllLines(_filePath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split(Separator);
            if (parts.Length < 5) continue;

            sessions.Add(new Session
            {
                Id = int.Parse(parts[0], CultureInfo.InvariantCulture),
                MovieId = int.Parse(parts[1], CultureInfo.InvariantCulture),
                Hall = int.Parse(parts[2], CultureInfo.InvariantCulture),
                StartTime = DateTime.ParseExact(parts[3], DateFormat, CultureInfo.InvariantCulture),
                Price = decimal.Parse(parts[4], CultureInfo.InvariantCulture)
            });
        }

        return sessions;
    }

    private void Save(List<Session> sessions)
    {
        var lines = sessions.Select(s => string.Join(Separator,
            s.Id.ToString(CultureInfo.InvariantCulture),
            s.MovieId.ToString(CultureInfo.InvariantCulture),
            s.Hall.ToString(CultureInfo.InvariantCulture),
            s.StartTime.ToString(DateFormat, CultureInfo.InvariantCulture),
            s.Price.ToString("0.00", CultureInfo.InvariantCulture)));

        System.IO.File.WriteAllLines(_filePath, lines);
    }
}