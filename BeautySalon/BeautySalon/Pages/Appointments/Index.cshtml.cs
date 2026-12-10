// Підключаємо атрибути та базові типи ASP.NET Core MVC
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас PageModel для сторінок Razor Pages
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо клас SelectList для формування випадаючих списків
using Microsoft.AspNetCore.Mvc.Rendering;
// Підключаємо Entity Framework Core для методів Include, AsNoTracking та ToListAsync
using Microsoft.EntityFrameworkCore;
// Підключаємо контекст бази даних AppDbContext
using BeautySalon.Data;
// Підключаємо моделі сутностей проєкту
using BeautySalon.Models;
// Підключаємо простір імен допоміжного класу посторінкового виведення PaginatedList
using BeautySalon.Helpers;

// Оголошуємо простір імен для сторінок розділу Appointments
namespace BeautySalon.Pages.Appointments;

// Клас моделі сторінки списку записів клієнтів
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

    // Властивість для текстового пошуку, яка отримує значення з параметра рядка запиту GET
    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; }

    // Властивість для фільтрації за ідентифікатором майстра з параметра рядка запиту GET
    [BindProperty(SupportsGet = true)]
    public int? SearchMasterId { get; set; }

    // Властивість для вибору кількості записів на сторінці з рядка запиту (за замовчуванням 5)
    [BindProperty(SupportsGet = true)]
    public int PageSize { get; set; } = 5;

    // Властивість для збереження поточного параметра сортування між запитами
    public string? CurrentSort { get; set; }
    // Властивість для визначення наступного напрямку сортування за датою візиту
    public string DateSort { get; set; } = "";
    // Властивість для визначення наступного напрямку сортування за ім'ям клієнта
    public string NameSort { get; set; } = "";

    // Властивість для передачі списку майстрів у випадаючий список фільтра
    public SelectList MasterOptions { get; set; } = default!;

    // Властивість для зберігання поточної сторінки записів клієнтів
    public PaginatedList<Appointment> Appointments { get; set; } = default!;

    // Асинхронний обробник GET-запиту, який приймає напрямок сортування та номер сторінки
    public async Task OnGetAsync(string? sortOrder, int? pageIndex)
    {
        // Перевіряємо, щоб розмір сторінки належав до дозволеного набору значень (5, 10 або 20)
        if (PageSize != 5 && PageSize != 10 && PageSize != 20)
        {
            // Встановлюємо розмір сторінки за замовчуванням 5, якщо передано інше число
            PageSize = 5;
        }

        // Зберігаємо поточний параметр сортування для передачі у посилання навігації
        CurrentSort = sortOrder;

        // Обчислюємо наступний напрямок сортування за датою візиту при кліку на заголовок
        DateSort = String.IsNullOrEmpty(sortOrder) ? "date_desc" : "";
        // Обчислюємо наступний напрямок сортування за ім'ям клієнта при кліку на заголовок
        NameSort = sortOrder == "name" ? "name_desc" : "name";

        // Завантажуємо список усіх майстрів без відстеження змін та сортуємо за алфавітом
        var masters = await _context.Masters.AsNoTracking().OrderBy(m => m.FullName).ToListAsync();
        // Формуємо об'єкт SelectList із полем Id як значенням та FullName як текстом
        MasterOptions = new SelectList(masters, "Id", "FullName", SearchMasterId);

        // Починаємо поетапну побудову запиту IQueryable із підвантаженням майстра
        IQueryable<Appointment> query = _context.Appointments
            // Підвантажуємо пов'язану сутність Master через SQL JOIN
            .Include(a => a.Master)
            // Вимикаємо відстеження сутностей контекстом для прискорення читання
            .AsNoTracking();

        // Перевіряємо, чи задано рядок текстового пошуку
        if (!string.IsNullOrWhiteSpace(SearchString))
        {
            // Фільтруємо записи за входженням підрядка в ім'я клієнта або номер телефону
            query = query.Where(a => a.ClientName.Contains(SearchString) || a.Phone.Contains(SearchString));
        }

        // Перевіряємо, чи обрано конкретного майстра у випадаючому списку фільтра
        if (SearchMasterId.HasValue)
        {
            // Фільтруємо записи за зовнішнім ключем MasterId
            query = query.Where(a => a.MasterId == SearchMasterId);
        }

        // Вибираємо спосіб сортування записів залежно від параметра sortOrder
        query = sortOrder switch
        {
            // Сортування за датою та часом візиту у зворотному порядку
            "date_desc" => query.OrderByDescending(a => a.VisitTime),
            // Сортування за ім'ям клієнта за алфавітом
            "name" => query.OrderBy(a => a.ClientName),
            // Сортування за ім'ям клієнта у зворотному алфавітному порядку
            "name_desc" => query.OrderByDescending(a => a.ClientName),
            // Сортування за замовчуванням: за датою та часом візиту за зростанням
            _ => query.OrderBy(a => a.VisitTime)
        };

        // Виконуємо підрахунок кількості записів та завантажуємо обрану сторінку розміром PageSize
        Appointments = await PaginatedList<Appointment>.CreateAsync(query, pageIndex ?? 1, PageSize);
    }
}