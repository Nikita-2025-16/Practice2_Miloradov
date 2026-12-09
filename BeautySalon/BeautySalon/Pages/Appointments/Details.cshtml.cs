// Підключаємо моделі та тимчасове сховище проєкту
using BeautySalon.Models;
// Підключаємо типи результатів дій Razor Pages (IActionResult, NotFound, Page, RedirectToPage)
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас сторінки PageModel
using Microsoft.AspNetCore.Mvc.RazorPages;

// Оголошуємо простір імен для сторінок розділу записів
namespace BeautySalon.Pages.Appointments;

// Клас моделі сторінки перегляду деталей одного запису
public class DetailsModel : PageModel
{
    // Властивість для передачі знайденого запису у розмітку Details.cshtml
    public Appointment Appointment { get; private set; } = default!;

    // Обробник GET-запиту: знаходить запис за переданим із маршруту ідентифікатором id
    public IActionResult OnGet(int id)
    {
        // Шукаємо запис у сховищі за допомогою методу GetById
        var item = AppointmentStore.GetById(id);
        // Якщо запис із таким id не знайдено — повертаємо сторінку помилки 404
        if (item == null) return NotFound();

        // Зберігаємо знайдений об'єкт у властивість моделі сторінки
        Appointment = item;
        // Відображаємо сторінку деталей запису
        return Page();
    }

    // Іменований обробник POST-запиту для підтвердження запису (викликається кнопкою з asp-page-handler="Confirm")
    public IActionResult OnPostConfirm(int id)
    {
        // Шукаємо запис у сховищі за ідентифікатором id
        var item = AppointmentStore.GetById(id);
        // Якщо запис не знайдено — повертаємо сторінку помилки 404
        if (item == null) return NotFound();

        // Змінюємо статус запису на підтверджений через метод Confirm
        AppointmentStore.Confirm(id);
        // Записуємо одноразове повідомлення про успішне підтвердження у TempData
        TempData["Message"] = $"Запис №{item.Id} для клієнта {item.ClientName} підтверджено.";
        // Перенаправляємо на цю саму сторінку деталей за шаблоном Post-Redirect-Get
        return RedirectToPage(new { id });
    }
}