namespace CinemaApp.DAL.Models;

// Yalnız film məlumatlarını saxlayan model
public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public int DurationMinutes { get; set; }
    public int AgeLimit { get; set; }
}