using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using CinemaCoursework.Data;
using CinemaCoursework.Models;

namespace CinemaCoursework.Controllers;

public class AuthController : Controller
{
    private readonly AppDbContext _db;

    // Конструктор: отримуємо доступ до БД
    public AuthController(AppDbContext db)
    {
        _db = db;
    }

    // GET: /Auth/Register (Показати форму)
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    // POST: /Auth/Register (Обробити форму)
    [HttpPost]
    public async Task<IActionResult> Register(string username, string password)
    {
        // Для курсової: перевірка на дублікат
        if (_db.Users.Any(u => u.Username == username))
        {
            ViewBag.Error = "Такий юзер вже є";
            return View();
        }

        var user = new User 
        { 
            Username = username, 
            PasswordHash = password, 
            // ХАК: Якщо логін admin - він стає адміном, всі інші - User
            Role = username.ToLower() == "admin" ? "Admin" : "User" 
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return RedirectToAction("Login");
    }

    // GET: /Auth/Login
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // POST: /Auth/Login
    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        var user = _db.Users.FirstOrDefault(u => u.Username == username && u.PasswordHash == password);

        if (user == null)
        {
            ViewBag.Error = "Невірний логін або пароль";
            return View();
        }

        // --- МАГІЯ АВТОРИЗАЦІЇ .NET ---
        // Створюємо "паспорт" користувача з даними (Claims)
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        
        // Видаємо куку (це як session[...] = ...)
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }
}