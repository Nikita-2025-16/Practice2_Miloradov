// Підключаємо простір імен для результатів дій ASP.NET Core MVC
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас PageModel для сторінок Razor Pages
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо Entity Framework Core для методів Include та FirstOrDefaultAsync
using Microsoft.EntityFrameworkCore;
// Підключаємо контекст бази даних AppDbContext
using BeautySalon.Data;
// Підключаємо моделі сутностей проєкту (Master, Appointment)
using BeautySalon.Models;

// Оголошуємо правильний простір імен для сторінок розділу Masters
namespace BeautySalon.Pages.Masters;

// Клас моделі сторінки детального перегляду інформації про майстра
public class DetailsModel : PageModel
{
    // Приватне поле для зберігання посилання на контекст бази даних
    private readonly AppDbContext _context;

    // Конструктор класу, який отримує AppDbContext через впровадження залежностей (DI)
    public DetailsModel(AppDbContext context)
    {
        // Зберігаємо переданий екземпляр контексту у приватне поле
        _context = context;
    }

    // Властивість моделі обраного майстра для відображення у розмітці
    public Master Master { get; set; } = default!;

    // Асинхронний обробник GET-запиту за ідентифікатором майстра
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Якщо ідентифікатор майстра не передано в URL — повертаємо 404 Not Found
        if (id == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Асинхронно завантажуємо майстра разом із колекцією його записів клієнтів
        var master = await _context.Masters
            // Підвантажуємо пов'язані записи клієнтів із таблиці Appointments
            .Include(m => m.Appointments)
            // Шукаємо майстра за первинним ключем id
            .FirstOrDefaultAsync(m => m.Id == id);

        // Якщо майстра із вказаним id у базі даних не знайдено — повертаємо 404 Not Found
        if (master == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Присвоюємо знайденого майстра властивості сторінки
        Master = master;
        // Відображаємо сторінку деталей майстра
        return Page();
    }
}