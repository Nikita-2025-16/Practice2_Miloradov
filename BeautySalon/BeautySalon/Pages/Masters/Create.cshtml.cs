// Підключаємо простір імен для результатів дій ASP.NET Core MVC
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас PageModel
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо контекст бази даних AppDbContext
using BeautySalon.Data;
// Підключаємо моделі сутностей проєкту
using BeautySalon.Models;

// Оголошуємо простір імен для сторінок розділу Masters
namespace BeautySalon.Pages.Masters;

// Клас моделі сторінки додавання нового майстра
public class CreateModel : PageModel
{
    // Приватне поле для зберігання посилання на контекст бази даних
    private readonly AppDbContext _context;

    // Конструктор класу, який отримує AppDbContext через впровадження залежностей (DI)
    public CreateModel(AppDbContext context)
    {
        // Зберігаємо екземпляр контексту у приватне поле
        _context = context;
    }

    // Прив'язуємо дані форми до властивості Master під час відправлення POST-запиту
    [BindProperty]
    // Властивість моделі нового майстра
    public Master Master { get; set; } = default!;

    // Обробник GET-запиту при відкритті порожньої форми додавання майстра
    public IActionResult OnGet()
    {
        // Відображаємо сторінку з формою
        return Page();
    }

    // Асинхронний обробник POST-запиту при натисканні кнопки «Створити»
    public async Task<IActionResult> OnPostAsync()
    {
        // Видаляємо зайві пробіли на початку та в кінці ПІБ майстра
        Master.FullName = Master.FullName?.Trim() ?? "";
        // Видаляємо зайві пробіли у назві спеціалізації
        Master.Specialization = Master.Specialization?.Trim() ?? "";
        // Видаляємо зайві пробіли у номері телефону
        Master.Phone = Master.Phone?.Trim() ?? "";

        // Перевіряємо, чи всі правила валідації моделі виконано без помилок
        if (!ModelState.IsValid)
        {
            // Повертаємо сторінку з формою для виправлення помилок валідації
            return Page();
        }

        // Додаємо новий об'єкт Master до контексту відстеження EF Core
        _context.Masters.Add(Master);
        // Асинхронно зберігаємо нового майстра в таблицю Masters бази даних
        await _context.SaveChangesAsync();

        // Записуємо сповіщення про успішне додавання у TempData для виведення в макеті
        TempData["Message"] = $"Майстра {Master.FullName} успішно додано.";
        // Перенаправляємо користувача на сторінку списку майстрів (шаблон Post-Redirect-Get)
        return RedirectToPage("./Index");
    }
}