using System.Security.Claims;
using Microsoft.AspNetCore.Authorization; // Щоб закривати доступ
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CinemaCoursework.Data;
using CinemaCoursework.Models;

namespace CinemaCoursework.Controllers;

// ... імпорти ті самі ...

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    // 1. Афіша (Список фільмів)
    public IActionResult Index()
    {
        var movies = _db.Movies.ToList();
        return View(movies);
    }

    // 2. Сторінка фільму (Опис + Список сеансів)
    public IActionResult Details(int id)
    {
        var movie = _db.Movies
            .Include(m => m.Sessions) // Завантажуємо сеанси
            .FirstOrDefault(m => m.Id == id);
            
        if (movie == null) return NotFound();

        return View(movie);
    }

    // 3. Сторінка вибору місць (Бронювання конкретного сеансу)
    [Authorize]
    [HttpGet] // Це те, що малює залу
    public IActionResult Booking(int sessionId)
    {
        var session = _db.Sessions
            .Include(s => s.Movie)
            .FirstOrDefault(s => s.Id == sessionId);

        if (session == null) return NotFound();

        // Які місця зайняті саме на цей сеанс?
        var takenSeatIds = _db.Tickets
            .Where(t => t.SessionId == sessionId)
            .Select(t => t.SeatId)
            .ToList();

        ViewBag.Session = session;
        ViewBag.TakenSeatIds = takenSeatIds;

        var seats = _db.Seats.ToList();
        return View(seats);
    }

    // 4. Обробка купівлі
// POST: /Home/BookTickets (Множинна купівля)
    [HttpPost]
    [Authorize]
    public IActionResult BookTickets(int sessionId, int[] seatIds)
    {
        // 1. Перевірка: чи вибрав юзер хоч щось?
        if (seatIds == null || seatIds.Length == 0)
        {
            return RedirectToAction("Booking", new { sessionId });
        }

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
    
        // Завантажуємо сеанс і місця, щоб порахувати ціну
        var session = _db.Sessions.Include(s => s.Movie).FirstOrDefault(s => s.Id == sessionId);
        if (session == null) return NotFound();

        var selectedSeats = _db.Seats.Where(s => seatIds.Contains(s.Id)).ToList();

        // 2. Перевірка: чи не зайняли ці місця, поки ми думали?
        // Шукаємо квитки на цей сеанс з цими місцями
        var alreadyTaken = _db.Tickets
            .Any(t => t.SessionId == sessionId && seatIds.Contains(t.SeatId));

        if (alreadyTaken)
        {
            // У реальному проекті тут треба гарну помилку, для курсової просто повернемо на сторінку
            return RedirectToAction("Booking", new { sessionId });
        }

        // 3. Створюємо квитки циклом
        foreach (var seat in selectedSeats)
        {
            var ticket = new Ticket
            {
                UserId = userId,
                SessionId = sessionId,
                SeatId = seat.Id,
                PaidAmount = session.Movie.BasePrice * seat.PriceMultiplier
            };
            _db.Tickets.Add(ticket);
        }

        _db.SaveChanges();

        return RedirectToAction("MyTickets");
    }

    // 5. Мої квитки
    [Authorize]
    public IActionResult MyTickets()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
        var tickets = _db.Tickets
            .Include(t => t.Session).ThenInclude(s => s.Movie) // Ланцюжок: Ticket->Session->Movie
            .Include(t => t.Seat)
            .Where(t => t.UserId == userId)
            .ToList();

        return View(tickets);
    }
}