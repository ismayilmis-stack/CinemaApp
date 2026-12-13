namespace CinemaApp.BLL.DTOs;

public readonly record struct SeatPosition(int Row, int Seat);

public class SeatMapDto
{
    public int SessionId { get; set; }
    public string MovieTitle { get; set; } = "";
    public int Hall { get; set; }
    public DateTime StartTime { get; set; }
    public decimal Price { get; set; }
    public int AgeLimit { get; set; }
    public int Rows { get; set; } = 5;
    public int SeatsPerRow { get; set; } = 8;
    public List<SeatPosition> SoldSeats { get; set; } = [];
}

public class TicketDto
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public string MovieTitle { get; set; } = "";
    public int Hall { get; set; }
    public DateTime SessionStartTime { get; set; }
    public int Row { get; set; }
    public int Seat { get; set; }
    public string CustomerName { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime SoldAt { get; set; }
}