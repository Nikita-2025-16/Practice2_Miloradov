// Підключаємо простір імен для атрибутів та класів ASP.NET Core MVC
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас PageModel для роботи зі сторінками Razor Pages
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо Entity Framework Core для методів Include, OrderBy та ToListAsync
using Microsoft.EntityFrameworkCore;
// Підключаємо простір імен контексту бази даних AppDbContext
using BeautySalon.Data;
// Підключаємо простір імен моделей сутностей (Appointment, Master)
using BeautySalon.Models;

// Оголошуємо простір імен для сторінок розділу Appointments
namespace BeautySalon.Pages.Appointments;

// Клас моделі сторінки списку записів клієнтів
public class IndexModel : PageModel
{
    // Приватне поле для зберігання посилання на контекст бази даних
    private readonly AppDbContext _context;

    // Конструктор класу, який отримує AppDbContext через впровадження залежностей (DI)
    public IndexModel(AppDbContext context)
    {
        // Зберігаємо переданий екземпляр контексту у приватне поле
        _context = context;
    }

    // Властивість-список записів у множині (вимога Рівня 2) для відображення в таблиці
    public IList<Appointment> Appointments { get; set; } = default!;

    // Асинхронний обробник GET-запиту при відкритті сторінки /Appointments
    public async Task OnGetAsync()
    {
        // Завантажуємо всі записи з таблиці Appointments у список
        Appointments = await _context.Appointments
            // Підвантажуємо пов'язані дані майстра (ПІБ та спеціалізацію) з таблиці Masters
            .Include(a => a.Master)
            // Сортуємо записи за датою та часом візиту від найближчих
            .OrderBy(a => a.VisitTime)
            // Асинхронно виконуємо SQL-запит і повертаємо результат у вигляді списку
            .ToListAsync();
    }
}