namespace CinemaCoursework.Models;

public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal BasePrice { get; set; }
    
    // Один фільм має багато сеансів
    public List<Session> Sessions { get; set; } = new();
}