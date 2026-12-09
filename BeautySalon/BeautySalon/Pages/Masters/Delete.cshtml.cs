// Підключаємо простір імен для результатів дій ASP.NET Core MVC
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас PageModel
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо Entity Framework Core для методів Include, FirstOrDefaultAsync та AnyAsync
using Microsoft.EntityFrameworkCore;
// Підключаємо контекст бази даних AppDbContext
using BeautySalon.Data;
// Підключаємо моделі сутностей проєкту
using BeautySalon.Models;

// Оголошуємо правильний простір імен для сторінок розділу Masters
namespace BeautySalon.Pages.Masters;

// Клас моделі сторінки підтвердження та виконання видалення майстра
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

    // Прив'язуємо дані моделі майстра при відправленні форми підтвердження видалення
    [BindProperty]
    // Властивість моделі майстра, якого планується видалити
    public Master Master { get; set; } = default!;

    // Асинхронний обробник GET-запиту для відображення сторінки підтвердження видалення
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Якщо ідентифікатор майстра не передано — повертаємо 404 Not Found
        if (id == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Асинхронно завантажуємо майстра разом із колекцією його записів клієнтів
        var master = await _context.Masters
            // Підвантажуємо пов'язані записи з таблиці Appointments
            .Include(m => m.Appointments)
            // Шукаємо майстра за первинним ключем id
            .FirstOrDefaultAsync(m => m.Id == id);

        // Якщо майстра із вказаним id не знайдено — повертаємо 404 Not Found
        if (master == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Присвоюємо знайденого майстра властивості сторінки
        Master = master;
        // Відображаємо сторінку підтвердження видалення
        return Page();
    }

    // Асинхронний обробник POST-запиту для безпечного видалення майстра
    public async Task<IActionResult> OnPostAsync(int? id)
    {
        // Якщо ідентифікатор не передано — повертаємо 404 Not Found
        if (id == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Асинхронно завантажуємо майстра разом із його записами для перевірки та повторного відображення
        var master = await _context.Masters
            // Підвантажуємо пов'язані записи клієнтів
            .Include(m => m.Appointments)
            // Шукаємо майстра за ключем id
            .FirstOrDefaultAsync(m => m.Id == id);

        // Якщо майстра не знайдено — перенаправляємо на список
        if (master == null)
        {
            // Повертаємо перенаправлення на сторінку списку майстрів
            return RedirectToPage("./Index");
        }

        // Вимога Рівня 3: перевіряємо в базі даних, чи закріплені за майстром записи клієнтів
        bool hasAppointments = await _context.Appointments.AnyAsync(a => a.MasterId == id);
        // Якщо існує хоча б один запис — забороняємо видалення майстра
        if (hasAppointments)
        {
            // Додаємо зрозуміле повідомлення про помилку в ModelState замість винятку СУБД
            ModelState.AddModelError(string.Empty,
                "Неможливо видалити майстра, оскільки за ним закріплені записи клієнтів. Спочатку видаліть або перепризначте його записи.");
            // Передаємо об'єкт майстра у модель сторінки для коректного відображення форми
            Master = master;
            // Повертаємо поточну сторінку з повідомленням про заборону видалення
            return Page();
        }

        // Позначаємо майстра для видалення з таблиці Masters
        _context.Masters.Remove(master);
        // Асинхронно виконуємо SQL-команду DELETE у базі даних
        await _context.SaveChangesAsync();

        // Записуємо сповіщення про успішне видалення у TempData
        TempData["Message"] = $"Майстра {master.FullName} успішно видалено.";
        // Перенаправляємо користувача на сторінку списку майстрів (Post-Redirect-Get)
        return RedirectToPage("./Index");
    }
}