// Підключаємо простір імен для атрибутів та результатів дій ASP.NET Core MVC
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас PageModel для сторінок Razor Pages
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо клас SelectList для формування випадаючого списку майстрів
using Microsoft.AspNetCore.Mvc.Rendering;
// Підключаємо Entity Framework Core для асинхронних методів та винятку DbUpdateConcurrencyException
using Microsoft.EntityFrameworkCore;
// Підключаємо контекст бази даних AppDbContext
using BeautySalon.Data;
// Підключаємо моделі сутностей проєкту
using BeautySalon.Models;

// Оголошуємо простір імен для сторінок розділу Appointments
namespace BeautySalon.Pages.Appointments;

// Клас моделі сторінки редагування запису клієнта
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

    // Прив'язуємо дані форми до властивості Appointment під час відправлення POST-запиту
    [BindProperty]
    // Властивість моделі запису, який редагується
    public Appointment Appointment { get; set; } = default!;

    // Допоміжний метод для заповнення випадаючого списку майстрів із ПІБ та спеціалізацією
    private void PopulateMastersDropDownList(object? selectedMaster = null)
    {
        // Формуємо запит на отримання відсортованого списку майстрів
        var mastersQuery = _context.Masters
            // Сортуємо майстрів за алфавітом за полем FullName
            .OrderBy(m => m.FullName)
            // Проєктуємо кожен запис у об'єкт з ідентифікатором і текстом «ПІБ (Спеціалізація)»
            .Select(m => new
            {
                // Ідентифікатор майстра для атрибута value тегу <option>
                m.Id,
                // Текст відображення у випадаючому списку
                DisplayText = $"{m.FullName} ({m.Specialization})"
            });

        // Передаємо сформований список у словник ViewData для розмітки сторінки
        ViewData["MasterId"] = new SelectList(mastersQuery, "Id", "DisplayText", selectedMaster);
    }

    // Асинхронний обробник GET-запиту для завантаження даних запису у форму редагування
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Якщо ідентифікатор запису не передано в URL — повертаємо помилку 404 Not Found
        if (id == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Асинхронно шукаємо запис у базі даних за первинним ключем id
        var appointment = await _context.Appointments.FirstOrDefaultAsync(m => m.Id == id);
        // Якщо запис із таким id не знайдено — повертаємо 404 Not Found
        if (appointment == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Присвоюємо знайдений запис властивості сторінки для заповнення полів форми
        Appointment = appointment;
        // Заповнюємо випадаючий список майстрів із виділенням поточного майстра запису
        PopulateMastersDropDownList(Appointment.MasterId);
        // Відображаємо сторінку редагування
        return Page();
    }

    // Асинхронний обробник POST-запиту для безпечного збереження змін у базі даних
    public async Task<IActionResult> OnPostAsync(int id)
    {
        // Завантажуємо актуальний запис із бази даних за його ідентифікатором
        var appointmentToUpdate = await _context.Appointments.FindAsync(id);
        // Якщо запис уже видалено іншим користувачем — повертаємо 404 Not Found
        if (appointmentToUpdate == null)
        {
            // Повертаємо стандартну відповідь 404
            return NotFound();
        }

        // Встановлюємо початкове значення маркера RowVersion із прихованого поля форми для перевірки у SQL WHERE
        _context.Entry(appointmentToUpdate).Property(a => a.RowVersion).OriginalValue = Appointment.RowVersion;

        // Очищаємо зайві пробіли на початку та в кінці текстових полів форми
        Appointment.ClientName = Appointment.ClientName?.Trim() ?? "";
        // Очищаємо пробіли в номері телефону
        Appointment.Phone = Appointment.Phone?.Trim() ?? "";
        // Очищаємо пробіли у назві послуги
        Appointment.ServiceName = Appointment.ServiceName?.Trim() ?? "";
        // Якщо примітка порожня — встановлюємо null
        Appointment.Notes = string.IsNullOrWhiteSpace(Appointment.Notes) ? null : Appointment.Notes.Trim();

        // Визначаємо нижню межу інтервалу перевірки зайнятості майстра (-59 хв)
        var startWindow = Appointment.VisitTime.AddMinutes(-59);
        // Визначаємо верхню межу інтервалу перевірки зайнятості майстра (+59 хв)
        var endWindow = Appointment.VisitTime.AddMinutes(59);

        // Перевіряємо, чи немає в обраного майстра інших записів (окрім поточного id) на цей час
        bool isMasterBusy = await _context.Appointments.AnyAsync(a =>
            a.Id != id &&
            a.MasterId == Appointment.MasterId &&
            a.VisitTime >= startWindow &&
            a.VisitTime <= endWindow);

        // Якщо майстер зайнятий — додаємо помилку валідації до поля VisitTime
        if (isMasterBusy)
        {
            // Додаємо повідомлення про зайнятість майстра у словник помилок ModelState
            ModelState.AddModelError("Appointment.VisitTime", "Обраний майстер уже зайнятий на цей час (інтервал між записами — 1 год).");
        }

        // Якщо модель не пройшла валідацію — повторно показуємо форму з повідомленнями про помилки
        if (!ModelState.IsValid)
        {
            // Повторно заповнюємо список майстрів
            PopulateMastersDropDownList(Appointment.MasterId);
            // Повертаємо сторінку редагування
            return Page();
        }

        // Захист від атаки overposting: оновлюємо в сутності БД лише дозволений перелік властивостей із форми
        if (await TryUpdateModelAsync(
            appointmentToUpdate,
            "Appointment",
            a => a.ClientName,
            a => a.Phone,
            a => a.ServiceName,
            a => a.VisitTime,
            a => a.Price,
            a => a.Notes,
            a => a.IsConfirmed,
            a => a.MasterId))
        {
            // Блок try для перехоплення конфлікту паралельного редагування
            try
            {
                // Асинхронно зберігаємо оновлені поля в таблицю Appointments (із перевіркою RowVersion)
                await _context.SaveChangesAsync();
                // Записуємо повідомлення про успішне оновлення у TempData
                TempData["Message"] = $"Запис клієнта {appointmentToUpdate.ClientName} успішно оновлено.";
                // Перенаправляємо користувача на сторінку списку записів (шаблон Post-Redirect-Get)
                return RedirectToPage("./Index");
            }
            // Перехоплюємо виняток, якщо інший користувач встиг змінити цей рядок раніше
            catch (DbUpdateConcurrencyException)
            {
                // Перевіряємо, чи не видалив інший користувач цей запис повністю
                if (!await _context.Appointments.AnyAsync(e => e.Id == id))
                {
                    // Якщо запис видалено — повертаємо 404 Not Found
                    return NotFound();
                }

                // Додаємо загальне повідомлення про конфлікт паралельних змін у ModelState
                ModelState.AddModelError(string.Empty,
                    "Запис змінив інший користувач. Оновіть сторінку та повторіть редагування.");
            }
        }

        // Повторно заповнюємо випадаючий список майстрів у разі помилки оновлення або конфлікту
        PopulateMastersDropDownList(appointmentToUpdate.MasterId);
        // Повертаємо поточну сторінку з виведенням повідомлення про помилку
        return Page();
    }
}