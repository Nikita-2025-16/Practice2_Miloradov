// Підключаємо базовий клас PageModel для сторінок Razor Pages
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо Entity Framework Core для методів AsNoTracking, GroupBy та ToListAsync
using Microsoft.EntityFrameworkCore;
// Підключаємо простір імен контексту бази даних AppDbContext
using BeautySalon.Data;

// Оголошуємо простір імен для сторінок розділу звітів і статистики
namespace BeautySalon.Pages.Reports;

// Клас моделі сторінки агрегованої статистики за майстрами салону
public class IndexModel : PageModel
{
    // Приватне поле для зберігання посилання на контекст бази даних
    private readonly AppDbContext _context;

    // Конструктор класу, який отримує AppDbContext через впровадження залежностей (DI)
    public IndexModel(AppDbContext context)
    {
        // Зберігаємо переданий екземпляр контексту у приватне поле
        _context = context;
    }

    // Клас моделі представлення для зберігання підсумкових показників кожного майстра
    public class MasterStat
    {
        // Повне ім'я майстра
        public string MasterName { get; set; } = "";
        // Спеціалізація майстра
        public string Specialization { get; set; } = "";
        // Кількість закріплених записів клієнтів
        public int AppointmentsCount { get; set; }
        // Середня вартість однієї послуги
        public decimal AveragePrice { get; set; }
        // Загальна сума вартості всіх послуг майстра
        public decimal TotalRevenue { get; set; }
    }

    // Властивість для передачі списку розрахованої статистики у розмітку сторінки
    public IList<MasterStat> Stats { get; set; } = new List<MasterStat>();

    // Асинхронний обробник GET-запиту при відкритті сторінки /Reports
    public async Task OnGetAsync()
    {
        // Формуємо запит із групуванням записів за майстрами на стороні SQL Server
        Stats = await _context.Appointments
            // Вимикаємо відстеження змін об'єктів контекстом для швидшого читання даних
            .AsNoTracking()
            // Групуємо записи за ідентифікатором, ПІБ та спеціалізацією майстра
            .GroupBy(a => new { a.MasterId, a.Master!.FullName, a.Master.Specialization })
            // Проєктуємо кожну групу в об'єкт MasterStat з обчисленням агрегатних функцій COUNT, AVG та SUM
            .Select(g => new MasterStat
            {
                // Передаємо ПІБ майстра з ключа групування
                MasterName = g.Key.FullName,
                // Передаємо спеціалізацію майстра з ключа групування
                Specialization = g.Key.Specialization,
                // Обчислюємо кількість записів у групі (SQL COUNT)
                AppointmentsCount = g.Count(),
                // Обчислюємо середню ціну послуги у групі (SQL AVG)
                AveragePrice = g.Average(a => a.Price),
                // Обчислюємо загальну суму вартості послуг у групі (SQL SUM)
                TotalRevenue = g.Sum(a => a.Price)
            })
            // Сортуємо результати за спаданням кількості записів
            .OrderByDescending(s => s.AppointmentsCount)
            // Асинхронно виконуємо сформований SQL-запит у базі даних
            .ToListAsync();
    }
}