// Підключаємо простір імен для результатів дій ASP.NET Core MVC
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас PageModel
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо Entity Framework Core для методів Include, FirstOrDefaultAsync та FindAsync
using Microsoft.EntityFrameworkCore;
// Підключаємо контекст бази даних AppDbContext
using BeautySalon.Data;
// Підключаємо моделі сутностей проєкту
using BeautySalon.Models;

// Оголошуємо простір імен для сторінок розділу Appointments
namespace BeautySalon.Pages.Appointments;

// Клас моделі сторінки підтвердження та виконання видалення запису
public class DeleteModel : PageModel
{
    // Приватне поле для зберігання посилання на контекст бази даних
    private readonly AppDbContext _context;

    // Конструктор класу, який отримує AppDbContext через впровадження залежностей (DI)
    public DeleteModel(AppDbContext context)
    {
        // Зберігаємо переданий екземпляр контексту у приватне поле
        _context = context;
    }

    // Прив'язуємо дані моделі запису при відправленні форми підтвердження видалення
    [BindProperty]
    // Властивість моделі запису, який планується видалити
    public Appointment Appointment { get; set; } = default!;

    // Асинхронний обробник GET-запиту для відображення сторінки підтвердження видалення
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Якщо ідентифікатор не передано — повертаємо 404 Not Found
        if (id == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Асинхронно завантажуємо запис разом із даними майстра для виведення у підтвердженні
        var appointment = await _context.Appointments
            // Підвантажуємо пов'язаний об'єкт майстра
            .Include(a => a.Master)
            // Шукаємо запис за первинним ключем id
            .FirstOrDefaultAsync(m => m.Id == id);

        // Якщо запис із вказаним id не знайдено — повертаємо 404 Not Found
        if (appointment == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Присвоюємо знайдений запис властивості сторінки
        Appointment = appointment;
        // Відображаємо сторінку підтвердження видалення
        return Page();
    }

    // Асинхронний обробник POST-запиту, який виконує фактичне видалення запису з бази даних
    public async Task<IActionResult> OnPostAsync(int? id)
    {
        // Якщо ідентифікатор не передано — повертаємо 404 Not Found
        if (id == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Асинхронно шукаємо запис у базі даних за ключем id
        var appointment = await _context.Appointments.FindAsync(id);
        // Якщо запис існує — видаляємо його з контексту та зберігаємо зміни
        if (appointment != null)
        {
            // Позначаємо сутність для видалення з таблиці Appointments
            _context.Appointments.Remove(appointment);
            // Асинхронно виконуємо SQL-команду DELETE у базі даних
            await _context.SaveChangesAsync();
            // Записуємо сповіщення про успішне видалення у TempData
            TempData["Message"] = $"Запис клієнта {appointment.ClientName} успішно видалено.";
        }

        // Перенаправляємо користувача на сторінку списку записів (шаблон Post-Redirect-Get)
        return RedirectToPage("./Index");
    }
}