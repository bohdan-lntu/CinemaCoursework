namespace CinemaCoursework.Models;

// Це як клас моделі в SQLAlchemy
public class User
{
    public int Id { get; set; } // Primary Key
    public string Username { get; set; }
    public string PasswordHash { get; set; } // Паролі зберігаємо хешованими
    public string Role { get; set; } = "User"; // "Admin" або "User"
    
    // Зв'язок one-to-many: один юзер має багато квитків
    public List<Ticket> Tickets { get; set; } = new();
}