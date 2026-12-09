// Підключаємо контекст бази даних AppDbContext
using BeautySalon.Data;
// Підключаємо базовий клас PageModel
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо асинхронний метод ToListAsync()
using Microsoft.EntityFrameworkCore;

// Простір імен для сторінок розділу майстрів
namespace BeautySalon.Pages.Masters;

// Модель сторінки списку майстрів із підрахунком кількості записів
public class IndexModel : PageModel
{
    // Поле для збереження екземпляра контексту бази даних
    private readonly AppDbContext _db;

    // Конструктор із впровадженням залежності AppDbContext
    public IndexModel(AppDbContext db) => _db = db;

    // Допоміжний тип record для передачі проєкції даних (ПІБ, спеціалізація, телефон і кількість записів)
    public record MasterRow(int Id, string FullName, string Specialization, string Phone, int AppointmentCount);

    // Список рядків для відображення в таблиці на сторінці
    public List<MasterRow> Rows { get; private set; } = new();

    // Асинхронний обробник GET-запиту
    public async Task OnGetAsync()
    {
        // Виконуємо запит до таблиці Masters із сортуванням за ПІБ та підрахунком пов'язаних записів (COUNT)
        Rows = await _db.Masters
            .OrderBy(m => m.FullName)
            .Select(m => new MasterRow(m.Id, m.FullName, m.Specialization, m.Phone, m.Appointments.Count))
            .ToListAsync();
    }
}