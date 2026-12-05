using System.Text;
using BeautySalon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BeautySalon.Pages.Appointments;

public class IndexModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public IReadOnlyList<Appointment> Appointments { get; private set; } = new List<Appointment>();

    public void OnGet()
    {
        var allItems = AppointmentStore.GetAll();

        // Фільтрація списку за клієнтом, послугою або телефоном
        if (!string.IsNullOrWhiteSpace(Search))
        {
            Appointments = allItems.Where(a =>
                a.ClientName.Contains(Search, StringComparison.OrdinalIgnoreCase) ||
                a.ServiceName.Contains(Search, StringComparison.OrdinalIgnoreCase) ||
                a.Phone.Contains(Search)).ToList();
        }
        else
        {
            Appointments = allItems;
        }
    }

    // Видалення запису за ідентифікатором
    public IActionResult OnPostDelete(int id)
    {
        TempData["Message"] = AppointmentStore.Remove(id) ? "Запис видалено." : "Запис не знайдено.";
        return RedirectToPage();
    }

    // Експорт списку записів у CSV-файл (UTF-8 з BOM)
    public IActionResult OnGetExport()
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id;Клієнт;Телефон;Послуга;Майстер;Час візиту;Вартість;Статус");

        foreach (var a in AppointmentStore.GetAll())
        {
            string status = a.IsConfirmed ? "Підтверджено" : "Очікує";
            sb.AppendLine($"{a.Id};{a.ClientName};{a.Phone};{a.ServiceName};{a.MasterName};{a.VisitTime:dd.MM.yyyy HH:mm};{a.Price:F2};{status}");
        }

        var preamble = Encoding.UTF8.GetPreamble();
        var body = Encoding.UTF8.GetBytes(sb.ToString());
        var bytes = preamble.Concat(body).ToArray();

        return File(bytes, "text/csv; charset=utf-8", "appointments.csv");
    }
}