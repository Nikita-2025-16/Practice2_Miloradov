// Підключаємо простір імен для базових класів ASP.NET Core MVC
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас PageModel для сторінок Razor Pages
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо Entity Framework Core для методів Include, OrderBy та ToListAsync
using Microsoft.EntityFrameworkCore;
// Підключаємо контекст бази даних AppDbContext
using BeautySalon.Data;
// Підключаємо моделі сутностей проєкту (Master, Appointment)
using BeautySalon.Models;

// Оголошуємо правильний простір імен для сторінок розділу Masters
namespace BeautySalon.Pages.Masters;

// Клас моделі сторінки списку майстрів салону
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

    // Властивість-список майстрів у множині (вимога Рівня 2) для відображення в таблиці
    public IList<Master> Masters { get; set; } = default!;

    // Асинхронний обробник GET-запиту при відкритті сторінки /Masters
    public async Task OnGetAsync()
    {
        // Завантажуємо всіх майстрів із таблиці Masters у список
        Masters = await _context.Masters
            // Підвантажуємо колекцію пов'язаних записів клієнтів для підрахунку їх кількості
            .Include(m => m.Appointments)
            // Сортуємо майстрів за алфавітом за полем FullName
            .OrderBy(m => m.FullName)
            // Асинхронно виконуємо SQL-запит і повертаємо результат у вигляді списку
            .ToListAsync();
    }
}