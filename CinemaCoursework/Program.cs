using CinemaCoursework.Data;
using Microsoft.AspNetCore.Authentication.Cookies; // Для простої авторизації
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Підключаємо MVC
builder.Services.AddControllersWithViews();

// 2. Підключаємо Базу Даних (SQLite)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Додаємо просту авторизацію через Куки
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login"; // Куди перекидати, якщо не залогінений
        options.ExpireTimeSpan = TimeSpan.FromDays(1);
    });

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // CSS/JS

app.UseRouting();

// Порядок важливий! Спочатку перевіряємо хто це, потім чи можна йому сюди
app.UseAuthentication(); 
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();