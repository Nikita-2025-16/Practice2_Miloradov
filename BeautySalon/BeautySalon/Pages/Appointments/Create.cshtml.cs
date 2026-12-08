// Підключаємо типи результатів дій (IActionResult, Page, RedirectToPage)
using BeautySalon.Models;
using Microsoft.AspNetCore.Mvc;

// Простір імен сторінок розділу записів
namespace BeautySalon.Pages.Appointments;

// Клас моделі сторінки додавання запису, успадкований від спільного AppointmentFormModel
public class CreateModel : AppointmentFormModel
{
    // Обробник GET-запиту при відкритті порожньої форми створення
    public void OnGet()
    {
        // Задаємо початкову дату візиту — завтра о 10:00 (у межах робочих годин 09:00–20:00)
        Appointment.VisitTime = DateTime.Today.AddDays(1).AddHours(10);
    }

    // Обробник POST-запиту при натисканні кнопки «Зберегти»
    public IActionResult OnPost()
    {
        // Прибираємо зайві пробіли з текстових полів
        NormalizeAppointment();
        // Виконуємо додаткові серверні перевірки (зайнятість майстра, час фарбування)
        ValidateBusinessRules();

        // Перевіряємо результат усіх атрибутів Data Annotations і бізнес-правил
        if (!ModelState.IsValid)
        {
            // Якщо є помилки — повторно відображаємо форму зі збереженням введених даних
            return Page();
        }

        // Зберігаємо новий запис у статичному сховищі
        AppointmentStore.Add(Appointment);
        // Передаємо сповіщення про успішне створення через TempData
        TempData["Message"] = $"Запис для клієнта {Appointment.ClientName} додано.";
        // Виконуємо перенаправлення на сторінку списку за шаблоном Post-Redirect-Get
        return RedirectToPage("Index");
    }
}