using CinemaApp.DAL.Interfaces;
using CinemaApp.DAL.Models;
using System.Globalization;
using System.Net.Sockets;

namespace CinemaApp.DAL.Repositories.File;

public class FileTicketRepository : ITicketRepository
{
    private const char Separator = '|';
    private const string DateFormat = "yyyy-MM-dd HH:mm";
    private readonly string _filePath;

    public FileTicketRepository(string filePath)
    {
        _filePath = filePath;
        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
    }

    public List<Ticket> GetAll() => Load();

    public Ticket? GetById(int id) => Load().FirstOrDefault(t => t.Id == id);

    public void Add(Ticket ticket)
    {
        if (ticket.CustomerName.Contains(Separator))
            throw new ArgumentException($"Müştəri adında '{Separator}' simvolu ola bilməz");

        var tickets = Load();
        ticket.Id = tickets.Count == 0 ? 1 : tickets.Max(t => t.Id) + 1;
        tickets.Add(ticket);
        Save(tickets);
    }

    public void Delete(int id)
    {
        var tickets = Load();
        if (tickets.RemoveAll(t => t.Id == id) > 0)
            Save(tickets);
    }

    private List<Ticket> Load()
    {
        if (!System.IO.File.Exists(_filePath))
            return [];

        var tickets = new List<Ticket>();
        foreach (string line in System.IO.File.ReadAllLines(_filePath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            string[] parts = line.Split(Separator);
            if (parts.Length < 7) continue;

            tickets.Add(new Ticket
            {
                Id = int.Parse(parts[0], CultureInfo.InvariantCulture),
                SessionId = int.Parse(parts[1], CultureInfo.InvariantCulture),
                Row = int.Parse(parts[2], CultureInfo.InvariantCulture),
                Seat = int.Parse(parts[3], CultureInfo.InvariantCulture),
                CustomerName = parts[4],
                Price = decimal.Parse(parts[5], CultureInfo.InvariantCulture),
                SoldAt = DateTime.ParseExact(parts[6], DateFormat, CultureInfo.InvariantCulture)
            });
        }

        return tickets;
    }

    private void Save(List<Ticket> tickets)
    {
        var lines = tickets.Select(t => string.Join(Separator,
            t.Id.ToString(CultureInfo.InvariantCulture),
            t.SessionId.ToString(CultureInfo.InvariantCulture),
            t.Row.ToString(CultureInfo.InvariantCulture),
            t.Seat.ToString(CultureInfo.InvariantCulture),
            t.CustomerName,
            t.Price.ToString("0.00", CultureInfo.InvariantCulture),
            t.SoldAt.ToString(DateFormat, CultureInfo.InvariantCulture)));

        System.IO.File.WriteAllLines(_filePath, lines);
    }
}