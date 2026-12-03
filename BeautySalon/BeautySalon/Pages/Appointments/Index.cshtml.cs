using BeautySalon.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BeautySalon.Pages.Appointments;

public class IndexModel : PageModel
{
    public List<Appointment> Appointments { get; private set; } = new();

    public void OnGet()
    {
        // Додаємо запис на СЬОГОДНІ для перевірки правила умовного виділення
        var today = DateTime.Now;

        Appointments = new List<Appointment>
        {
            new() { Id = 1, ClientName = "Коваленко Марія", Phone = "050-111-22-33", MasterName = "Мельник Олена", ServiceName = "Жіноча стрижка", VisitTime = today.AddHours(2), Price = 650 },
            new() { Id = 2, ClientName = "Бондаренко Анна", Phone = "097-444-55-66", MasterName = "Савченко Ірина", ServiceName = "Манікюр", VisitTime = today.AddDays(1), Price = 550 },
            new() { Id = 3, ClientName = "Ткаченко Вікторія", Phone = "063-777-88-99", MasterName = "Кравчук Наталія", ServiceName = "Чистка обличчя", VisitTime = today.AddDays(2), Price = 900 },
            new() { Id = 4, ClientName = "Шевченко Ігор", Phone = "099-000-11-22", MasterName = "Коваль Олександр", ServiceName = "Чоловіча стрижка", VisitTime = today.AddHours(-1), Price = 450 },
            new() { Id = 5, ClientName = "Лисенко Оксана", Phone = "067-222-33-44", MasterName = "Мельник Олена", ServiceName = "Фарбування волосся", VisitTime = today.AddDays(3), Price = 1400 },
            new() { Id = 6, ClientName = "Павленко Діана", Phone = "093-555-66-77", MasterName = "Савченко Ірина", ServiceName = "Педикюр класичний", VisitTime = today.AddDays(4), Price = 600 }
        };
    }
}