namespace CinemaCoursework.Models;

public class Session
{
    public int Id { get; set; }
    
    public DateTime StartTime { get; set; }
    
    // Зв'язок: Сеанс належить Фільму
    public int MovieId { get; set; }
    public Movie Movie { get; set; }
}