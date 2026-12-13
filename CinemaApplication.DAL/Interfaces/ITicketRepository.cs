using CinemaApp.DAL.Models;

namespace CinemaApp.DAL.Interfaces;

public interface ITicketRepository
{
    List<Ticket> GetAll();
    Ticket? GetById(int id);
    void Add(Ticket ticket);
    void Delete(int id);
}