using BeautySalon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BeautySalon.Pages.Appointments;

public class DetailsModel : PageModel
{
    public Appointment Appointment { get; private set; } = default!;

    public IActionResult OnGet(int id)
    {
        var item = AppointmentStore.Find(id);
        if (item == null) return NotFound();

        Appointment = item;
        return Page();
    }

    // Іменований обробник підтвердження запису
    public IActionResult OnPostConfirm(int id)
    {
        var item = AppointmentStore.Find(id);
        if (item == null) return NotFound();

        item.IsConfirmed = true;
        TempData["Message"] = $"Запис №{item.Id} для клієнта {item.ClientName} підтверджено.";
        return RedirectToPage(new { id });
    }
}