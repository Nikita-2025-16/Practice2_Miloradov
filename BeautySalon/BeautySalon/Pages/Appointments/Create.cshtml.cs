using BeautySalon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BeautySalon.Pages.Appointments;

public class CreateModel : PageModel
{
    [BindProperty]
    public Appointment Appointment { get; set; } = new()
    {
        VisitTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0).AddHours(1)
    };

    // Список майстрів для випадаючого списку
    public SelectList MastersList { get; } = new(new[]
    {
        "Мельник Олена",
        "Савченко Ірина",
        "Кравчук Наталія",
        "Коваль Олександр"
    });

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (string.IsNullOrWhiteSpace(Appointment.ClientName))
        {
            ModelState.AddModelError("Appointment.ClientName", "Вкажіть ПІБ клієнта.");
        }

        // Перевірка, що час візиту не в минулому
        if (Appointment.VisitTime < DateTime.Now)
        {
            ModelState.AddModelError("Appointment.VisitTime", "Час візиту не може бути в минулому.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        AppointmentStore.Add(Appointment);
        TempData["Message"] = $"Запис для клієнта {Appointment.ClientName} додано.";
        return RedirectToPage("Index");
    }
}