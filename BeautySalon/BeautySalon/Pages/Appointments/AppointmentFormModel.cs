// Підключаємо моделі та тимчасове сховище проєкту
using BeautySalon.Models;
// Підключаємо атрибут прив'язки форми [BindProperty]
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас PageModel
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо класи SelectList і SelectListItem для випадаючих списків
using Microsoft.AspNetCore.Mvc.Rendering;

// Простір імен сторінок записів
namespace BeautySalon.Pages.Appointments;

// Базовий клас моделі форми для сторінок Create та Edit
public class AppointmentFormModel : PageModel
{
    // Властивість моделі запису, яка заповнюється з полів форми при POST-запиті
    [BindProperty]
    public Appointment Appointment { get; set; } = new();

    // Список послуг для випадаючого списку
    public SelectList ServicesList { get; } = new(new[]
    {
        "Жіноча стрижка",
        "Чоловіча стрижка",
        "Фарбування волосся",
        "Манікюр",
        "Педикюр класичний",
        "Чистка обличчя"
    });

    // Список майстрів для випадаючого списку (текст — ПІБ майстра, значення — його числовий Id)
    public SelectList MastersList { get; } = new(new[]
    {
        new SelectListItem("Мельник Олена", "1"),
        new SelectListItem("Савченко Ірина", "2"),
        new SelectListItem("Кравчук Наталія", "3")
    }, "Value", "Text");

    // Очищення зайвих пробілів на початку та в кінці текстових полів
    protected void NormalizeAppointment()
    {
        Appointment.ClientName = Appointment.ClientName?.Trim() ?? "";
        Appointment.Phone = Appointment.Phone?.Trim() ?? "";
        Appointment.Notes = string.IsNullOrWhiteSpace(Appointment.Notes) ? null : Appointment.Notes.Trim();
    }

    // Додаткові серверні бізнес-перевірки форми
    protected void ValidateBusinessRules()
    {
        // Перевіряємо зайнятість майстра за його числовим ідентифікатором MasterId
        bool isMasterBusy = AppointmentStore.GetAll().Any(a =>
            a.Id != Appointment.Id &&
            a.MasterId == Appointment.MasterId &&
            Math.Abs((a.VisitTime - Appointment.VisitTime).TotalMinutes) < 60);

        // Якщо майстер зайнятий у межах години — додаємо помилку до поля VisitTime
        if (isMasterBusy)
        {
            ModelState.AddModelError("Appointment.VisitTime", "Обраний майстер уже зайнятий на цей час (інтервал між записами — 1 год).");
        }

        // Якщо обрано фарбування волосся після 18:00 — додаємо загальну помилку форми
        if (Appointment.ServiceName == "Фарбування волосся" && Appointment.VisitTime.Hour >= 19)
        {
            ModelState.AddModelError(string.Empty, "Послуга «Фарбування волосся» триває понад годину, тому запис можливий не пізніше 18:00.");
        }
    }
}