using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CinemaCoursework.Data;
using CinemaCoursework.Models;

namespace CinemaCoursework.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    // --- МЕТОД 1: Звіт по квитках ---
    public IActionResult Index()
    {
        // Тут ми використовуємо нову структуру через Session
        var allTickets = _db.Tickets
            .Include(t => t.User)
            .Include(t => t.Session).ThenInclude(s => s.Movie) // Правильний зв'язок
            .Include(t => t.Seat)
            .ToList();

        return View(allTickets);
    }

    // --- МЕТОД 2: Показати форму додавання фільму ---
    [HttpGet]
    public IActionResult AddMovie()
    {
        return View();
    }

    // --- МЕТОД 3: Зберегти фільм ---
// POST: Admin/AddMovie
    [HttpPost]
    public IActionResult AddMovie(Movie movie, string sessionTimes)
    {
        // Валідація: чи ввів користувач хоч якісь години?
        if (string.IsNullOrWhiteSpace(sessionTimes))
        {
            ModelState.AddModelError("", "Вкажіть хоча б один час сеансу!");
        }

        if (ModelState.IsValid)
        {
            movie.Sessions = new List<Session>();

            // 1. Розбиваємо рядок "10:00, 12:00" на масив ["10:00", " 12:00"]
            var times = sessionTimes.Split(',');

            foreach (var t in times)
            {
                // 2. Пробуємо перетворити текст на час
                if (TimeSpan.TryParse(t.Trim(), out TimeSpan timePart))
                {
                    // 3. Створюємо сеанс на СЬОГОДНІ + цей час
                    // (Для курсової можна вважати, що всі фільми показують "сьогодні")
                    var sessionDate = DateTime.Today.Add(timePart);

                    movie.Sessions.Add(new Session 
                    { 
                        StartTime = sessionDate 
                    });
                }
            }

            _db.Movies.Add(movie);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
    
        return View(movie);
    }
}