// Підключаємо контекст бази даних AppDbContext
using BeautySalon.Data;
// Підключаємо модель Appointment
using BeautySalon.Models;
// Підключаємо атрибути прив'язки даних ([BindProperty])
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас сторінки Razor Pages
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо методи EF Core для асинхронних запитів (Include, ToListAsync)
using Microsoft.EntityFrameworkCore;

// Оголошуємо простір імен для сторінок записів
namespace BeautySalon.Pages.Appointments;

// Клас моделі головної сторінки списку записів
public class IndexModel : PageModel
{
    // Приватне поле для збереження посилання на контекст бази даних
    private readonly AppDbContext _db;

    // Конструктор сторінки: ASP.NET Core автоматично передає сюди AppDbContext через DI
    public IndexModel(AppDbContext db)
    {
        // Зберігаємо отриманий контекст у поле класу
        _db = db;
    }

    // Властивість для рядка пошуку, яка зчитується з параметрів GET-запиту (?Search=...)
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    // Список записів, який передається у розмітку Index.cshtml для відображення
    public List<Appointment> Appointments { get; private set; } = new();

    // Асинхронний обробник GET-запиту (викликається під час відкриття сторінки)
    public async Task OnGetAsync()
    {
        // Формуємо початковий запит до таблиці Appointments і підвантажуємо пов'язані дані з таблиці Masters (JOIN)
        var query = _db.Appointments
            .Include(a => a.Master)
            .AsQueryable();

        // Перевіряємо, чи ввів користувач текст у поле пошуку
        if (!string.IsNullOrWhiteSpace(Search))
        {
            // Фільтруємо записи за ПІБ клієнта, назвою послуги, телефоном або ПІБ майстра
            query = query.Where(a =>
                a.ClientName.Contains(Search) ||
                a.ServiceName.Contains(Search) ||
                a.Phone.Contains(Search) ||
                (a.Master != null && a.Master.FullName.Contains(Search)));
        }

        // Сортуємо записи за часом візиту та асинхронно завантажуємо результат із БД у список
        Appointments = await query
            .OrderBy(a => a.VisitTime)
            .ToListAsync();
    }
}