using Microsoft.EntityFrameworkCore;
using CinemaCoursework.Models;

namespace CinemaCoursework.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        Database.EnsureCreated(); 
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Seat> Seats { get; set; }
    public DbSet<Ticket> Tickets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        int seatId = 1;

        // 1. Створюємо 3 ряди по 7 звичайних місць
        for (int row = 1; row <= 3; row++)
        {
            for (int number = 1; number <= 7; number++)
            {
                modelBuilder.Entity<Seat>().HasData(new Seat 
                { 
                    Id = seatId++, 
                    Row = row, 
                    Number = number, 
                    Type = SeatType.Regular 
                });
            }
        }

        // 2. Створюємо 4-й ряд (останній) - 5 ВІП місць
        for (int number = 1; number <= 5; number++)
        {
            modelBuilder.Entity<Seat>().HasData(new Seat 
            { 
                Id = seatId++, 
                Row = 4, 
                Number = number, 
                Type = SeatType.Vip 
            });
        }
        
        // 2. Фільми (Спочатку створюємо їх!)
        modelBuilder.Entity<Movie>().HasData(
            new Movie { Id = 1, Title = "Dune 2", Description = "Пісок і хробаки", BasePrice = 100 },
            new Movie { Id = 2, Title = "Interstellar", Description = "Космос і час", BasePrice = 120 }
        );

        // 3. Сеанси (Тільки після фільмів, бо вони посилаються на MovieId)
        modelBuilder.Entity<Session>().HasData(
            new Session { Id = 1, MovieId = 1, StartTime = DateTime.Today.AddHours(10) },
            new Session { Id = 2, MovieId = 1, StartTime = DateTime.Today.AddHours(14) },
            new Session { Id = 3, MovieId = 1, StartTime = DateTime.Today.AddHours(18) },
            new Session { Id = 4, MovieId = 2, StartTime = DateTime.Today.AddHours(20) }
        );
    }
}