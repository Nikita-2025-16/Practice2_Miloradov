// Підключаємо моделі та сховище проєкту (Appointment, AppointmentStore)
using BeautySalon.Models;
// Підключаємо атрибути прив'язки даних форми ([BindProperty])
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас сторінки Razor Pages (PageModel)
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо клас SelectList для формування випадаючих списків (<select>)
using Microsoft.AspNetCore.Mvc.Rendering;

// Оголошуємо простір імен для сторінок розділу записів
namespace BeautySalon.Pages.Appointments;

// Базовий клас моделі сторінки, який містить спільні поля, списки та перевірки для Create і Edit
public class AppointmentFormModel : PageModel
{
    // Атрибут [BindProperty] автоматично заповнює властивість Appointment даними з полів форми під час POST-запиту
    [BindProperty]
    public Appointment Appointment { get; set; } = new();

    // Список доступних послуг салону для випадаючого списку <select asp-items="Model.ServicesList">
    public SelectList ServicesList { get; } = new(new[]
    {
        // Перша послуга у списку
        "Жіноча стрижка",
        // Друга послуга у списку
        "Чоловіча стрижка",
        // Третя послуга у списку
        "Фарбування волосся",
        // Четверта послуга у списку
        "Манікюр",
        // П'ята послуга у списку
        "Педикюр класичний",
        // Шоста послуга у списку
        "Чистка обличчя"
    });

    // Список майстрів салону для випадаючого списку <select asp-items="Model.MastersList">
    public SelectList MastersList { get; } = new(new[]
    {
        // Перший майстер у списку
        "Мельник Олена",
        // Другий майстер у списку
        "Савченко Ірина",
        // Третій майстер у списку
        "Кравчук Наталія",
        // Четвертий майстер у списку
        "Коваль Олександр"
    });

    // Метод очищення зайвих пробілів по краях рядків із захистом від null (коли форму відправлено порожньою без JS)
    protected void NormalizeAppointment()
    {
        // Прибираємо зайві пробіли у ПІБ клієнта; якщо прийшов null — підставляємо порожній рядок ""
        Appointment.ClientName = Appointment.ClientName?.Trim() ?? "";
        // Прибираємо зайві пробіли у номері телефону; якщо прийшов null — підставляємо порожній рядок ""
        Appointment.Phone = Appointment.Phone?.Trim() ?? "";
        // Якщо необов'язкову примітку заповнено — обрізаємо пробіли, інакше залишаємо null
        Appointment.Notes = string.IsNullOrWhiteSpace(Appointment.Notes) ? null : Appointment.Notes.Trim();
    }

    // Метод додаткових серверних бізнес-перевірок із додаванням помилок у словник ModelState
    protected void ValidateBusinessRules()
    {
        // Перевіряємо у сховищі AppointmentStore, чи немає іншого запису (a.Id != Appointment.Id) до цього майстра в межах 60 хвилин
        bool isMasterBusy = AppointmentStore.GetAll().Any(a =>
            a.Id != Appointment.Id &&
            a.MasterName == Appointment.MasterName &&
            Math.Abs((a.VisitTime - Appointment.VisitTime).TotalMinutes) < 60);

        // Якщо обраний майстер зайнятий на цей час — прив'язуємо помилку до конкретного поля дати та часу візиту
        if (isMasterBusy)
        {
            ModelState.AddModelError("Appointment.VisitTime", "Обраний майстер уже зайнятий на цей час (інтервал між записами — 1 год).");
        }

        // Перевіряємо правило рівня всієї форми: послуга «Фарбування волосся» доступна лише до 18:00 включно
        if (Appointment.ServiceName == "Фарбування волосся" && Appointment.VisitTime.Hour >= 19)
        {
            // Порожній ключ (string.Empty) виводить помилку у верхній блок <div asp-validation-summary="ModelOnly">
            ModelState.AddModelError(string.Empty, "Послуга «Фарбування волосся» триває понад годину, тому запис можливий не пізніше 18:00.");
        }
    }
}