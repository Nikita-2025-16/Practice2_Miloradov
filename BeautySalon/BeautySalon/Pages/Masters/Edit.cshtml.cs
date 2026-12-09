// Підключаємо простір імен для результатів дій ASP.NET Core MVC
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас PageModel
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо Entity Framework Core для асинхронних методів роботи з БД
using Microsoft.EntityFrameworkCore;
// Підключаємо контекст бази даних AppDbContext
using BeautySalon.Data;
// Підключаємо моделі сутностей проєкту
using BeautySalon.Models;

// Оголошуємо простір імен для сторінок розділу Masters
namespace BeautySalon.Pages.Masters;

// Клас моделі сторінки редагування даних майстра
public class EditModel : PageModel
{
    // Приватне поле для зберігання посилання на контекст бази даних
    private readonly AppDbContext _context;

    // Конструктор класу, який отримує AppDbContext через впровадження залежностей (DI)
    public EditModel(AppDbContext context)
    {
        // Зберігаємо переданий екземпляр контексту у приватне поле
        _context = context;
    }

    // Прив'язуємо дані форми до властивості Master під час відправлення POST-запиту
    [BindProperty]
    // Властивість моделі майстра, який редагується
    public Master Master { get; set; } = default!;

    // Асинхронний обробник GET-запиту для завантаження даних майстра у форму
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Якщо ідентифікатор майстра не передано — повертаємо 404 Not Found
        if (id == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Асинхронно шукаємо майстра в базі даних за первинним ключем id
        var master = await _context.Masters.FirstOrDefaultAsync(m => m.Id == id);
        // Якщо майстра з таким id не знайдено — повертаємо 404 Not Found
        if (master == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Присвоюємо знайдений об'єкт властивості сторінки для заповнення форми
        Master = master;
        // Відображаємо сторінку редагування
        return Page();
    }

    // Асинхронний обробник POST-запиту для безпечного збереження змін даних майстра
    public async Task<IActionResult> OnPostAsync(int id)
    {
        // Завантажуємо актуальний запис майстра з бази даних за первинним ключем
        var masterToUpdate = await _context.Masters.FindAsync(id);
        // Якщо майстра вже видалено — повертаємо 404 Not Found
        if (masterToUpdate == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Очищаємо зайві пробіли у текстових полях форми
        Master.FullName = Master.FullName?.Trim() ?? "";
        // Очищаємо зайві пробіли у спеціалізації
        Master.Specialization = Master.Specialization?.Trim() ?? "";
        // Очищаємо зайві пробіли у номері телефону
        Master.Phone = Master.Phone?.Trim() ?? "";

        // Перевіряємо валідність даних форми на сервері
        if (!ModelState.IsValid)
        {
            // Повертаємо сторінку з повідомленнями про помилки
            return Page();
        }

        // Захист від overposting: оновлюємо лише дозволені поля форми
        if (await TryUpdateModelAsync(
            masterToUpdate,
            "Master",
            m => m.FullName,
            m => m.Specialization,
            m => m.Phone))
        {
            // Асинхронно зберігаємо оновлені дані в таблицю Masters
            await _context.SaveChangesAsync();
            // Записуємо сповіщення про успішне оновлення у TempData
            TempData["Message"] = $"Дані майстра {masterToUpdate.FullName} успішно оновлено.";
            // Перенаправляємо користувача на сторінку списку майстрів (Post-Redirect-Get)
            return RedirectToPage("./Index");
        }

        // Повертаємо поточну сторінку у разі невдалої прив'язки моделі
        return Page();
    }
}