// Підключаємо простір імен для атрибутів та результатів дій ASP.NET Core MVC
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас PageModel
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо клас SelectList для формування випадаючих списків
using Microsoft.AspNetCore.Mvc.Rendering;
// Підключаємо Entity Framework Core для асинхронного методу AnyAsync
using Microsoft.EntityFrameworkCore;
// Підключаємо контекст бази даних AppDbContext
using BeautySalon.Data;
// Підключаємо моделі сутностей проєкту
using BeautySalon.Models;

// Оголошуємо простір імен для сторінок розділу Appointments
namespace BeautySalon.Pages.Appointments;

// Клас моделі сторінки створення нового запису клієнта
public class CreateModel : PageModel
{
    // Приватне поле для збереження посилання на контекст бази даних
    private readonly AppDbContext _context;

    // Конструктор класу, який отримує AppDbContext через DI
    public CreateModel(AppDbContext context)
    {
        // Зберігаємо контекст бази даних у приватне поле
        _context = context;
    }

    // Прив'язуємо дані форми до об'єкта Appointment при відправленні POST-запиту
    [BindProperty]
    // Властивість моделі нового запису клієнта
    public Appointment Appointment { get; set; } = default!;

    // Допоміжний приватний метод для заповнення випадаючого списку майстрів
    private void PopulateMastersDropDownList(object? selectedMaster = null)
    {
        // Формуємо відсортований список майстрів у вигляді «ПІБ (Спеціалізація)»
        var mastersQuery = _context.Masters
            // Сортуємо майстрів за алфавітом
            .OrderBy(m => m.FullName)
            // Створюємо проєкцію з ідентифікатором і комбінованим текстом
            .Select(m => new
            {
                // Ідентифікатор майстра для значення <option value="...">
                m.Id,
                // Текст відображення у випадаючому списку (ПІБ та спеціалізація)
                DisplayText = $"{m.FullName} ({m.Specialization})"
            });

        // Передаємо сформований SelectList у словник ViewData для розмітки
        ViewData["MasterId"] = new SelectList(mastersQuery, "Id", "DisplayText", selectedMaster);
    }

    // Обробник GET-запиту при відкритті порожньої форми створення запису
    public IActionResult OnGet()
    {
        // Ініціалізуємо модель зі значенням часу візиту за замовчуванням (завтра о 10:00)
        Appointment = new Appointment
        {
            // Встановлюємо дату й час на завтра о 10:00
            VisitTime = DateTime.Today.AddDays(1).AddHours(10)
        };
        // Заповнюємо випадаючий список майстрів
        PopulateMastersDropDownList();
        // Відображаємо сторінку з формою
        return Page();
    }

    // Асинхронний обробник POST-запиту при натисканні кнопки «Створити»
    public async Task<IActionResult> OnPostAsync()
    {
        // Видаляємо зайві пробіли на початку та в кінці текстових полів
        Appointment.ClientName = Appointment.ClientName?.Trim() ?? "";
        // Очищаємо пробіли в номері телефону
        Appointment.Phone = Appointment.Phone?.Trim() ?? "";
        // Очищаємо пробіли у назві послуги
        Appointment.ServiceName = Appointment.ServiceName?.Trim() ?? "";
        // Якщо примітка порожня або з пробілів — зберігаємо як null
        Appointment.Notes = string.IsNullOrWhiteSpace(Appointment.Notes) ? null : Appointment.Notes.Trim();

        // Визначаємо нижню межу інтервалу перевірки зайнятості майстра (-59 хв)
        var startWindow = Appointment.VisitTime.AddMinutes(-59);
        // Визначаємо верхню межу інтервалу перевірки зайнятості майстра (+59 хв)
        var endWindow = Appointment.VisitTime.AddMinutes(59);

        // Перевіряємо в БД, чи немає в обраного майстра іншого запису в межах години
        bool isMasterBusy = await _context.Appointments.AnyAsync(a =>
            a.MasterId == Appointment.MasterId &&
            a.VisitTime >= startWindow &&
            a.VisitTime <= endWindow);

        // Якщо майстер зайнятий — додаємо помилку валідації до поля VisitTime
        if (isMasterBusy)
        {
            // Додаємо повідомлення про конфлікт розкладу майстра у ModelState
            ModelState.AddModelError("Appointment.VisitTime", "Обраний майстер уже зайнятий на цей час (інтервал між записами — 1 год).");
        }

        // Перевіряємо, чи всі правила валідації моделі виконано без помилок
        if (!ModelState.IsValid)
        {
            // Повторно заповнюємо список майстрів зі збереженням обраного значення
            PopulateMastersDropDownList(Appointment.MasterId);
            // Повертаємо сторінку з формою для виправлення помилок
            return Page();
        }

        // Фіксуємо поточну дату та час створення запису
        Appointment.CreatedAt = DateTime.Now;
        // Додаємо новий об'єкт Appointment до контексту відстеження EF Core
        _context.Appointments.Add(Appointment);
        // Асинхронно зберігаємо новий запис у таблицю Appointments бази даних
        await _context.SaveChangesAsync();

        // Записуємо повідомлення про успішне створення у TempData для виведення в макеті
        TempData["Message"] = $"Запис для клієнта {Appointment.ClientName} успішно створено.";
        // Виконуємо перенаправлення на сторінку списку (шаблон Post-Redirect-Get)
        return RedirectToPage("./Index");
    }
}