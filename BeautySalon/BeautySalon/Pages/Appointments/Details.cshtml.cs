// Підключаємо простір імен для результатів дій ASP.NET Core MVC
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас PageModel
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо Entity Framework Core для методів Include та FirstOrDefaultAsync
using Microsoft.EntityFrameworkCore;
// Підключаємо контекст бази даних AppDbContext
using BeautySalon.Data;
// Підключаємо моделі сутностей проєкту
using BeautySalon.Models;

// Оголошуємо простір імен для сторінок розділу Appointments
namespace BeautySalon.Pages.Appointments;

// Клас моделі сторінки детального перегляду одного запису
public class DetailsModel : PageModel
{
    // Приватне поле для зберігання посилання на контекст бази даних
    private readonly AppDbContext _context;

    // Конструктор класу, який отримує AppDbContext через впровадження залежностей (DI)
    public DetailsModel(AppDbContext context)
    {
        // Зберігаємо екземпляр контексту у приватне поле
        _context = context;
    }

    // Властивість моделі обраного запису для відображення у розмітці
    public Appointment Appointment { get; set; } = default!;

    // Асинхронний обробник GET-запиту за ідентифікатором запису
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Якщо ідентифікатор не передано — повертаємо 404 Not Found
        if (id == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Асинхронно завантажуємо запис разом із пов'язаними даними майстра (Include)
        var appointment = await _context.Appointments
            // Підвантажуємо об'єкт майстра з таблиці Masters
            .Include(a => a.Master)
            // Шукаємо запис із відповідним первинним ключем id
            .FirstOrDefaultAsync(m => m.Id == id);

        // Якщо запис із вказаним id у базі даних відсутній — повертаємо 404 Not Found
        if (appointment == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Присвоюємо знайдений запис властивості сторінки
        Appointment = appointment;
        // Відображаємо сторінку деталей запису
        return Page();
    }
}