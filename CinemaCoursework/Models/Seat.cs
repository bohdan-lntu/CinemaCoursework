namespace CinemaCoursework.Models;

public enum SeatType
{
    Regular, // Звичайне
    Vip      // ВІП (+ до ціни)
}

public class Seat
{
    public int Id { get; set; }
    public int Row { get; set; }
    public int Number { get; set; }
    public SeatType Type { get; set; }
    
    // Додаткова властивість (не пишеться в БД, просто логіка), як @property в Python
    public decimal PriceMultiplier => Type == SeatType.Vip ? 1.5m : 1.0m;
}