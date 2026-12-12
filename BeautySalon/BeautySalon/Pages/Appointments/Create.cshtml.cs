// Підключаємо базові типи та атрибути ASP.NET Core MVC
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас PageModel для сторінок Razor Pages
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо класи SelectList, SelectListItem та SelectListGroup для випадаючих списків
using Microsoft.AspNetCore.Mvc.Rendering;
// Підключаємо Entity Framework Core для асинхронних запитів до БД
using Microsoft.EntityFrameworkCore;
// Підключаємо простір імен контексту бази даних
using BeautySalon.Data;
// Підключаємо простір імен моделей сутностей
using BeautySalon.Models;

// Оголошуємо простір імен сторінок розділу Appointments
namespace BeautySalon.Pages.Appointments;

// Клас моделі сторінки створення нового запису клієнта
public class CreateModel : PageModel
{
    // Приватне поле для посилання на контекст бази даних
    private readonly AppDbContext _context;

    // Конструктор моделі сторінки з впровадженням контексту бази даних
    public CreateModel(AppDbContext context)
    {
        // Зберігаємо переданий екземпляр контексту у приватне поле
        _context = context;
    }

    // Властивість моделі запису, прив'язана до полів POST-форми
    [BindProperty]
    public Appointment Appointment { get; set; } = new();

    // Властивість для передачі списку майстрів у випадаючий список форми
    public SelectList MasterOptions { get; set; } = default!;

    // Властивість для передачі згрупованого переліку послуг у випадаючий список форми
    public List<SelectListItem> ServiceOptions { get; set; } = new();

    // Асинхронний обробник GET-запиту при відкритті сторінки створення
    public async Task<IActionResult> OnGetAsync()
    {
        // Встановлюємо дату та час візиту за замовчуванням на наступний день о 10:00
        Appointment.VisitTime = DateTime.Today.AddDays(1).AddHours(10);
        // Заповнюємо випадаючі списки майстрів та послуг
        await PopulateDropDownListsAsync();
        // Повертаємо сторінку з порожньою формою
        return Page();
    }

    // Асинхронний обробник POST-запиту при відправленні форми створення запису
    public async Task<IActionResult> OnPostAsync()
    {
        // Очищуємо ПІБ клієнта від зайвих пробілів на початку та в кінці
        Appointment.ClientName = Appointment.ClientName?.Trim() ?? "";
        // Очищуємо номер телефону від зайвих пробілів
        Appointment.Phone = Appointment.Phone?.Trim() ?? "";
        // Очищуємо назву послуги від зайвих пробілів
        Appointment.ServiceName = Appointment.ServiceName?.Trim() ?? "";
        // Нормалізуємо примітку: порожній рядок перетворюємо на null
        Appointment.Notes = string.IsNullOrWhiteSpace(Appointment.Notes) ? null : Appointment.Notes.Trim();

        // Перевіряємо зайнятість обраного майстра, якщо його ідентифікатор задано коректно
        if (Appointment.MasterId > 0)
        {
            // Обчислюємо нижню межу інтервалу зайнятості (мінус 59 хвилин від часу візиту)
            var startWindow = Appointment.VisitTime.AddMinutes(-59);
            // Обчислюємо верхню межу інтервалу зайнятості (плюс 59 хвилин від часу візиту)
            var endWindow = Appointment.VisitTime.AddMinutes(59);

            // Асинхронно перевіряємо наявність іншого запису до цього майстра в межах однієї години
            bool isMasterBusy = await _context.Appointments.AnyAsync(a =>
                a.MasterId == Appointment.MasterId &&
                a.VisitTime >= startWindow &&
                a.VisitTime <= endWindow);

            // Якщо майстер уже зайнятий на цей час, додаємо помилку валідації до поля дати візиту
            if (isMasterBusy)
            {
                // Реєструємо повідомлення про конфлікт розкладу в ModelState
                ModelState.AddModelError("Appointment.VisitTime",
                    "Обраний майстер уже зайнятий на цей час (інтервал між записами — 1 год).");
            }
        }

        // Перевіряємо обмеження вечірнього часу для тривалої послуги фарбування волосся
        if (Appointment.ServiceName == "Фарбування волосся" && Appointment.VisitTime.Hour >= 19)
        {
            // Додаємо загальну помилку рівня моделі для відображення над формою
            ModelState.AddModelError(string.Empty,
                "Послуга «Фарбування волосся» триває понад годину, тому запис можливий не пізніше 18:00.");
        }

        // Якщо модель містить помилки валідації, повторно відображаємо форму
        if (!ModelState.IsValid)
        {
            // Повторно заповнюємо списки майстрів і послуг зі збереженням обраного майстра
            await PopulateDropDownListsAsync(Appointment.MasterId);
            // Повертаємо поточну сторінку з повідомленнями про помилки
            return Page();
        }

        // Фіксуємо поточну дату та час створення запису
        Appointment.CreatedAt = DateTime.Now;
        // Додаємо новий об'єкт запису до контексту Entity Framework Core
        _context.Appointments.Add(Appointment);
        // Асинхронно зберігаємо зміни в базі даних SQL Server
        await _context.SaveChangesAsync();

        // Записуємо сповіщення про успішне створення у TempData
        TempData["Message"] = $"Запис для клієнта {Appointment.ClientName} успішно створено.";
        // Виконуємо перенаправлення на список записів за шаблоном Post-Redirect-Get
        return RedirectToPage("./Index");
    }

    // Допоміжний асинхронний метод для формування списків майстрів та категорій послуг
    private async Task PopulateDropDownListsAsync(object? selectedMaster = null)
    {
        // Завантажуємо всіх майстрів із бази даних без відстеження змін за алфавітом
        var masters = await _context.Masters
            // Вимикаємо відстеження об'єктів контекстом для прискорення читання
            .AsNoTracking()
            // Сортуємо майстрів за повним ім'ям
            .OrderBy(m => m.FullName)
            // Матеріалізуємо результат запиту у список
            .ToListAsync();

        // Формуємо проєкцію з ідентифікатором та текстом «ПІБ (Спеціалізація)»
        var masterItems = masters.Select(m => new
        {
            // Значення елемента списку — ідентифікатор майстра
            m.Id,
            // Текст елемента списку — ім'я та спеціалізація в дужках
            DisplayText = $"{m.FullName} ({m.Specialization})"
        });

        // Ініціалізуємо SelectList для випадаючого списку майстрів
        MasterOptions = new SelectList(masterItems, "Id", "DisplayText", selectedMaster);

        // Створюємо групу перукарських послуг для тегу <optgroup>
        var hairGroup = new SelectListGroup { Name = "Перукарські послуги" };
        // Створюємо групу послуг нігтьового сервісу для тегу <optgroup>
        var nailsGroup = new SelectListGroup { Name = "Манікюр та педикюр" };
        // Створюємо групу косметологічних послуг для тегу <optgroup>
        var cosmetologyGroup = new SelectListGroup { Name = "Косметологія" };
        // Створюємо групу послуг бровіста, лешмейкера та візажиста
        var beautyGroup = new SelectListGroup { Name = "Брови, вії та макіяж" };

        // Формуємо повний перелік доступних послуг салону краси
        ServiceOptions = new List<SelectListItem>
        {
            // Пункт списку: жіноча стрижка
            new() { Value = "Жіноча стрижка", Text = "Жіноча стрижка", Group = hairGroup },
            // Пункт списку: чоловіча стрижка
            new() { Value = "Чоловіча стрижка", Text = "Чоловіча стрижка", Group = hairGroup },
            // Пункт списку: дитяча стрижка
            new() { Value = "Дитяча стрижка", Text = "Дитяча стрижка", Group = hairGroup },
            // Пункт списку: стрижка кінчиків
            new() { Value = "Стрижка кінчиків", Text = "Стрижка кінчиків", Group = hairGroup },
            // Пункт списку: укладка волосся
            new() { Value = "Укладка волосся", Text = "Укладка волосся", Group = hairGroup },
            // Пункт списку: вечірня зачіска
            new() { Value = "Вечірня зачіска", Text = "Вечірня зачіска", Group = hairGroup },
            // Пункт списку: фарбування волосся
            new() { Value = "Фарбування волосся", Text = "Фарбування волосся", Group = hairGroup },
            // Пункт списку: складне фарбування балаяж або шатуш
            new() { Value = "Балаяж / Шатуш", Text = "Балаяж / Шатуш", Group = hairGroup },
            // Пункт списку: мелірування волосся
            new() { Value = "Мелірування волосся", Text = "Мелірування волосся", Group = hairGroup },
            // Пункт списку: тонування волосся
            new() { Value = "Тонування волосся", Text = "Тонування волосся", Group = hairGroup },
            // Пункт списку: кератинове вирівнювання волосся
            new() { Value = "Кератинове вирівнювання", Text = "Кератинове вирівнювання", Group = hairGroup },
            // Пункт списку: ботокс для волосся
            new() { Value = "Ботокс для волосся", Text = "Ботокс для волосся", Group = hairGroup },
            // Пункт списку: ламінування волосся
            new() { Value = "Ламінування волосся", Text = "Ламінування волосся", Group = hairGroup },
            // Пункт списку: відновлювальний догляд за волоссям
            new() { Value = "Відновлення та догляд за волоссям", Text = "Відновлення та догляд за волоссям", Group = hairGroup },

            // Пункт списку: базовий манікюр
            new() { Value = "Манікюр", Text = "Манікюр", Group = nailsGroup },
            // Пункт списку: комплексний манікюр із гель-лаком
            new() { Value = "Манікюр із покриттям гель-лаком", Text = "Манікюр із покриттям гель-лаком", Group = nailsGroup },
            // Пункт списку: апаратний манікюр
            new() { Value = "Апаратний манікюр", Text = "Апаратний манікюр", Group = nailsGroup },
            // Пункт списку: зняття гель-лаку
            new() { Value = "Зняття гель-лаку", Text = "Зняття гель-лаку", Group = nailsGroup },
            // Пункт списку: укріплення нігтів гелем
            new() { Value = "Укріплення нігтів гелем", Text = "Укріплення нігтів гелем", Group = nailsGroup },
            // Пункт списку: нарощування нігтів
            new() { Value = "Нарощування нігтів", Text = "Нарощування нігтів", Group = nailsGroup },
            // Пункт списку: корекція нарощених нігтів
            new() { Value = "Корекція нарощених нігтів", Text = "Корекція нарощених нігтів", Group = nailsGroup },
            // Пункт списку: класичний педикюр
            new() { Value = "Педикюр класичний", Text = "Педикюр класичний", Group = nailsGroup },
            // Пункт списку: апаратний педикюр
            new() { Value = "Апаратний педикюр", Text = "Апаратний педикюр", Group = nailsGroup },
            // Пункт списку: педикюр із гель-лаком
            new() { Value = "Педикюр із покриттям гель-лаком", Text = "Педикюр із покриттям гель-лаком", Group = nailsGroup },
            // Пункт списку: парафінотерапія рук
            new() { Value = "Парафінотерапія рук", Text = "Парафінотерапія рук", Group = nailsGroup },

            // Пункт списку: чистка обличчя
            new() { Value = "Чистка обличчя", Text = "Чистка обличчя", Group = cosmetologyGroup },
            // Пункт списку: ультразвукова чистка обличчя
            new() { Value = "Ультразвукова чистка обличчя", Text = "Ультразвукова чистка обличчя", Group = cosmetologyGroup },
            // Пункт списку: комбінована чистка обличчя
            new() { Value = "Комбінована чистка обличчя", Text = "Комбінована чистка обличчя", Group = cosmetologyGroup },
            // Пункт списку: пілінг обличчя
            new() { Value = "Пілінг", Text = "Пілінг", Group = cosmetologyGroup },
            // Пункт списку: масаж обличчя
            new() { Value = "Масаж обличчя", Text = "Масаж обличчя", Group = cosmetologyGroup },
            // Пункт списку: доглядова маска для обличчя
            new() { Value = "Доглядова маска для обличчя", Text = "Доглядова маска для обличчя", Group = cosmetologyGroup },
            // Пункт списку: карбоксітерапія
            new() { Value = "Карбоксітерапія", Text = "Карбоксітерапія", Group = cosmetologyGroup },
            // Пункт списку: біоревіталізація
            new() { Value = "Біоревіталізація", Text = "Біоревіталізація", Group = cosmetologyGroup },
            // Пункт списку: мезотерапія
            new() { Value = "Мезотерапія", Text = "Мезотерапія", Group = cosmetologyGroup },
            // Пункт списку: антивіковий догляд
            new() { Value = "Антивіковий догляд", Text = "Антивіковий догляд", Group = cosmetologyGroup },

            // Пункт списку: корекція брів
            new() { Value = "Корекція брів", Text = "Корекція брів", Group = beautyGroup },
            // Пункт списку: фарбування брів
            new() { Value = "Фарбування брів", Text = "Фарбування брів", Group = beautyGroup },
            // Пункт списку: ламінування брів
            new() { Value = "Ламінування брів", Text = "Ламінування брів", Group = beautyGroup },
            // Пункт списку: ламінування вій
            new() { Value = "Ламінування вій", Text = "Ламінування вій", Group = beautyGroup },
            // Пункт списку: нарощування вій
            new() { Value = "Нарощування вій", Text = "Нарощування вій", Group = beautyGroup },
            // Пункт списку: денний макіяж
            new() { Value = "Денний макіяж", Text = "Денний макіяж", Group = beautyGroup },
            // Пункт списку: вечірній макіяж
            new() { Value = "Вечірній макіяж", Text = "Вечірній макіяж", Group = beautyGroup },
            // Пункт списку: весільний макіяж
            new() { Value = "Весільний макіяж", Text = "Весільний макіяж", Group = beautyGroup }
        };
    }
}