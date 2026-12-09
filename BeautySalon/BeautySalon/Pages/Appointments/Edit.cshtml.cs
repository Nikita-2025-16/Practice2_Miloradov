// Підключаємо моделі та тимчасове сховище проєкту
using BeautySalon.Models;
// Підключаємо інтерфейс результатів дій сторінки (IActionResult)
using Microsoft.AspNetCore.Mvc;

// Оголошуємо простір імен для сторінок записів
namespace BeautySalon.Pages.Appointments;

// Клас моделі сторінки редагування запису, успадкований від AppointmentFormModel
public class EditModel : AppointmentFormModel
{
    // Обробник GET-запиту: завантажує наявний запис у форму за його ідентифікатором
    public IActionResult OnGet(int id)
    {
        // Шукаємо запис у сховищі за переданим id
        var existing = AppointmentStore.GetById(id);
        // Якщо запис не знайдено — повертаємо сторінку помилки 404
        if (existing is null) return NotFound();

        // Копіюємо дані знайденого запису у властивість Appointment для відображення у формі
        Appointment = new Appointment
        {
            // Переносимо ідентифікатор запису
            Id = existing.Id,
            // Переносимо ПІБ клієнта
            ClientName = existing.ClientName,
            // Переносимо номер телефону
            Phone = existing.Phone,
            // Переносимо назву послуги
            ServiceName = existing.ServiceName,
            // Переносимо числовий ідентифікатор майстра
            MasterId = existing.MasterId,
            // Переносимо дату та час візиту
            VisitTime = existing.VisitTime,
            // Переносимо вартість послуги
            Price = existing.Price,
            // Переносимо текст примітки
            Notes = existing.Notes,
            // Переносимо статус підтвердження запису
            IsConfirmed = existing.IsConfirmed
        };

        // Відображаємо сторінку редагування із заповненими полями
        return Page();
    }

    // Обробник POST-запиту: перевіряє та зберігає відредаговані дані запису
    public IActionResult OnPost()
    {
        // Очищаємо зайві пробіли по краях текстових полів
        NormalizeAppointment();
        // Виконуємо додаткові серверні бізнес-перевірки
        ValidateBusinessRules();

        // Якщо модель містить помилки валідації — повертаємо сторінку з повідомленнями
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Оновлюємо запис у сховищі; якщо його вже видалено — повертаємо 404
        if (!AppointmentStore.Update(Appointment))
        {
            return NotFound();
        }

        // Зберігаємо одноразове сповіщення про успішне оновлення
        TempData["Message"] = $"Запис №{Appointment.Id} ({Appointment.ClientName}) оновлено.";
        // Перенаправляємо користувача на сторінку списку записів
        return RedirectToPage("Index");
    }
}