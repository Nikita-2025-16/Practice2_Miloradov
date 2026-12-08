// Підключаємо моделі та сховище даних
using BeautySalon.Models;
// Підключаємо типи результатів дій (IActionResult, NotFound, Page, RedirectToPage)
using Microsoft.AspNetCore.Mvc;

// Простір імен сторінок розділу записів
namespace BeautySalon.Pages.Appointments;

// Клас моделі сторінки редагування, який успадковує спільну логіку від AppointmentFormModel
public class EditModel : AppointmentFormModel
{
    // Обробник GET-запиту, який отримує ідентифікатор запису з маршруту
    public IActionResult OnGet(int id)
    {
        // Шукаємо запис у сховищі за переданим id
        var item = AppointmentStore.Find(id);
        // Якщо запис не знайдено, повертаємо сторінку помилки 404
        if (item == null) return NotFound();

        // Створюємо копію об'єкта для форми, щоб помилки редагування не змінили запис у пам'яті до збереження
        Appointment = new Appointment
        {
            Id = item.Id,
            ClientName = item.ClientName,
            Phone = item.Phone,
            ServiceName = item.ServiceName,
            MasterName = item.MasterName,
            VisitTime = item.VisitTime,
            Price = item.Price,
            Notes = item.Notes,
            IsConfirmed = item.IsConfirmed
        };

        // Відображаємо сторінку з заповненою формою
        return Page();
    }

    // Обробник POST-запиту для збереження відредагованого запису
    public IActionResult OnPost(int id)
    {
        // Перевіряємо, чи існує запис із таким id у сховищі
        if (AppointmentStore.Find(id) == null) return NotFound();

        // Жорстко задаємо Id із маршруту для захисту від підміни ідентифікатора (overposting)
        Appointment.Id = id;
        // Очищаємо зайві пробіли у текстових полях
        NormalizeAppointment();
        // Виконуємо додаткові бізнес-перевірки (зайнятість майстра, час фарбування)
        ValidateBusinessRules();

        // Якщо є помилки валідації атрибутів або бізнес-правил — повертаємо форму з помилками
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Оновлюємо запис у статичному сховищі
        AppointmentStore.Update(Appointment);
        // Записуємо повідомлення про успішне оновлення у TempData
        TempData["Message"] = $"Запис №{Appointment.Id} для клієнта {Appointment.ClientName} оновлено.";
        // Перенаправляємо на сторінку списку за шаблоном Post-Redirect-Get
        return RedirectToPage("Index");
    }
}