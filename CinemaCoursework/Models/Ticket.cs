namespace CinemaCoursework.Models;

public class Ticket
{
    public int Id { get; set; }
    
    // Юзер
    public int UserId { get; set; }
    public User User { get; set; }

    // ВАЖЛИВО: Тут має бути SessionId, а MovieId треба СТЕРТИ
    public int SessionId { get; set; }      
    public Session Session { get; set; }

    // Місце
    public int SeatId { get; set; }
    public Seat Seat { get; set; }
    
    public decimal PaidAmount { get; set; }
}