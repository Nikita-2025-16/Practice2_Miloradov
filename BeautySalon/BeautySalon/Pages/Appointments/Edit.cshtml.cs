// Підключаємо базові типи та атрибути ASP.NET Core MVC
using Microsoft.AspNetCore.Mvc;
// Підключаємо базовий клас PageModel для сторінок Razor Pages
using Microsoft.AspNetCore.Mvc.RazorPages;
// Підключаємо класи SelectList, SelectListItem та SelectListGroup для випадаючих списків
using Microsoft.AspNetCore.Mvc.Rendering;
// Підключаємо Entity Framework Core для роботи з БД та обробки DbUpdateConcurrencyException
using Microsoft.EntityFrameworkCore;
// Підключаємо простір імен контексту бази даних
using BeautySalon.Data;
// Підключаємо простір імен моделей сутностей
using BeautySalon.Models;

// Оголошуємо простір імен сторінок розділу Appointments
namespace BeautySalon.Pages.Appointments;

// Клас моделі сторінки редагування наявного запису клієнта
public class EditModel : PageModel
{
    // Приватне поле для зберігання посилання на контекст бази даних
    private readonly AppDbContext _context;

    // Конструктор моделі сторінки з впровадженням контексту бази даних
    public EditModel(AppDbContext context)
    {
        // Зберігаємо переданий екземпляр контексту у приватне поле
        _context = context;
    }

    // Властивість моделі запису, прив'язана до полів форми редагування
    [BindProperty]
    public Appointment Appointment { get; set; } = default!;

    // Властивість для передачі списку майстрів у випадаючий список
    public SelectList MasterOptions { get; set; } = default!;

    // Властивість для передачі згрупованого списку послуг у випадаючий список
    public List<SelectListItem> ServiceOptions { get; set; } = new();

    // Асинхронний обробник GET-запиту для завантаження запису за ідентифікатором
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Якщо ідентифікатор не передано, повертаємо статус 404 Not Found
        if (id == null)
        {
            // Повертаємо відповідь про відсутність ресурсу
            return NotFound();
        }

        // Шукаємо запис у базі даних без відстеження змін
        var appointment = await _context.Appointments
            // Вимикаємо відстеження об'єкта при читанні для форми
            .AsNoTracking()
            // Отримуємо перший запис із відповідним первинним ключем
            .FirstOrDefaultAsync(m => m.Id == id);

        // Якщо запис із таким ідентифікатором відсутній у БД, повертаємо 404
        if (appointment == null)
        {
            // Повертаємо відповідь про відсутність запису
            return NotFound();
        }

        // Присвоюємо знайдений запис властивості моделі сторінки
        Appointment = appointment;
        // Заповнюємо випадаючі списки майстрів і послуг із позначенням поточного майстра
        await PopulateDropDownListsAsync(Appointment.MasterId);
        // Відображаємо сторінку редагування
        return Page();
    }

    // Асинхронний обробник POST-запиту для збереження змін запису
    public async Task<IActionResult> OnPostAsync(int id)
    {
        // Завантажуємо актуальний запис із бази даних для безпечного оновлення
        var appointmentToUpdate = await _context.Appointments.FindAsync(id);
        // Якщо запис було видалено іншим користувачем, повертаємо 404
        if (appointmentToUpdate == null)
        {
            // Повертаємо відповідь про відсутність запису
            return NotFound();
        }

        // Передаємо початкове значення маркера RowVersion із форми для перевірки паралельних змін
        _context.Entry(appointmentToUpdate).Property(a => a.RowVersion).OriginalValue = Appointment.RowVersion;

        // Очищуємо ПІБ клієнта від пробілів по краях
        Appointment.ClientName = Appointment.ClientName?.Trim() ?? "";
        // Очищуємо номер телефону від пробілів по краях
        Appointment.Phone = Appointment.Phone?.Trim() ?? "";
        // Очищуємо назву послуги від пробілів по краях
        Appointment.ServiceName = Appointment.ServiceName?.Trim() ?? "";
        // Перетворюємо порожню примітку на null або обрізаємо зайві пробіли
        Appointment.Notes = string.IsNullOrWhiteSpace(Appointment.Notes) ? null : Appointment.Notes.Trim();

        // Перевіряємо зайнятість обраного майстра на новий час візиту
        if (Appointment.MasterId > 0)
        {
            // Обчислюємо початок інтервалу зайнятості (мінус 59 хвилин)
            var startWindow = Appointment.VisitTime.AddMinutes(-59);
            // Обчислюємо кінець інтервалу зайнятості (плюс 59 хвилин)
            var endWindow = Appointment.VisitTime.AddMinutes(59);

            // Перевіряємо наявність іншого запису (крім поточного Id) до цього майстра в межах години
            bool isMasterBusy = await _context.Appointments.AnyAsync(a =>
                a.Id != id &&
                a.MasterId == Appointment.MasterId &&
                a.VisitTime >= startWindow &&
                a.VisitTime <= endWindow);

            // Якщо знайдено перетин у розкладі, додаємо помилку валідації
            if (isMasterBusy)
            {
                // Додаємо повідомлення про зайнятість майстра до поля часу візиту
                ModelState.AddModelError("Appointment.VisitTime",
                    "Обраний майстер уже зайнятий на цей час (інтервал між записами — 1 год).");
            }
        }

        // Перевіряємо обмеження часу для тривалої послуги фарбування волосся
        if (Appointment.ServiceName == "Фарбування волосся" && Appointment.VisitTime.Hour >= 19)
        {
            // Додаємо загальну помилку рівня моделі
            ModelState.AddModelError(string.Empty,
                "Послуга «Фарбування волосся» триває понад годину, тому запис можливий не пізніше 18:00.");
        }

        // Якщо модель не пройшла валідацію, повертаємо форму з помилками
        if (!ModelState.IsValid)
        {
            // Повторно заповнюємо випадаючі списки майстрів і послуг
            await PopulateDropDownListsAsync(Appointment.MasterId);
            // Повертаємо поточну сторінку редагування
            return Page();
        }

        // Оновлюємо лише явно дозволені поля моделі для захисту від overposting
        if (await TryUpdateModelAsync(
            // Цільовий об'єкт із бази даних
            appointmentToUpdate,
            // Префікс імен полів у формі
            "Appointment",
            // Дозволене поле: ПІБ клієнта
            a => a.ClientName,
            // Дозволене поле: номер телефону
            a => a.Phone,
            // Дозволене поле: назва послуги
            a => a.ServiceName,
            // Дозволене поле: дата та час візиту
            a => a.VisitTime,
            // Дозволене поле: вартість послуги
            a => a.Price,
            // Дозволене поле: примітка
            a => a.Notes,
            // Дозволене поле: статус підтвердження
            a => a.IsConfirmed,
            // Дозволене поле: ідентифікатор майстра
            a => a.MasterId))
        {
            // Виконуємо збереження змін усередині блоку перехоплення конфліктів паралельності
            try
            {
                // Асинхронно зберігаємо оновлені дані в базі даних
                await _context.SaveChangesAsync();
                // Записуємо сповіщення про успішне оновлення у TempData
                TempData["Message"] = $"Запис клієнта {appointmentToUpdate.ClientName} успішно оновлено.";
                // Перенаправляємо на сторінку списку записів
                return RedirectToPage("./Index");
            }
            // Перехоплюємо виняток конфлікту паралельного редагування (невідповідність RowVersion)
            catch (DbUpdateConcurrencyException)
            {
                // Перевіряємо, чи ще існує запис у базі даних
                if (!await _context.Appointments.AnyAsync(e => e.Id == id))
                {
                    // Якщо запис уже видалено, повертаємо 404
                    return NotFound();
                }

                // Додаємо повідомлення про зміну запису іншим користувачем
                ModelState.AddModelError(string.Empty,
                    "Запис змінив інший користувач. Оновіть сторінку та повторіть редагування.");
            }
        }

        // Повторно заповнюємо списки майстрів і послуг перед поверненням форми
        await PopulateDropDownListsAsync(appointmentToUpdate.MasterId);
        // Повертаємо сторінку з повідомленням про помилку
        return Page();
    }

    // Допоміжний асинхронний метод для формування списків майстрів та категорій послуг
    private async Task PopulateDropDownListsAsync(object? selectedMaster = null)
    {
        // Завантажуємо всіх майстрів із бази даних без відстеження змін за алфавітом
        var masters = await _context.Masters
            // Вимикаємо відстеження об'єктів контекстом
            .AsNoTracking()
            // Сортуємо майстрів за ПІБ
            .OrderBy(m => m.FullName)
            // Матеріалізуємо результат у список
            .ToListAsync();

        // Формуємо проєкцію з ідентифікатором та текстом «ПІБ (Спеціалізація)»
        var masterItems = masters.Select(m => new
        {
            // Значення елемента списку — ідентифікатор майстра
            m.Id,
            // Текст елемента списку — ім'я та спеціалізація
            DisplayText = $"{m.FullName} ({m.Specialization})"
        });

        // Ініціалізуємо SelectList для випадаючого списку майстрів
        MasterOptions = new SelectList(masterItems, "Id", "DisplayText", selectedMaster);

        // Створюємо групу перукарських послуг
        var hairGroup = new SelectListGroup { Name = "Перукарські послуги" };
        // Створюємо групу послуг нігтьового сервісу
        var nailsGroup = new SelectListGroup { Name = "Манікюр та педикюр" };
        // Створюємо групу косметологічних послуг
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
            // Пункт списку: балаяж або шатуш
            new() { Value = "Балаяж / Шатуш", Text = "Балаяж / Шатуш", Group = hairGroup },
            // Пункт списку: мелірування волосся
            new() { Value = "Мелірування волосся", Text = "Мелірування волосся", Group = hairGroup },
            // Пункт списку: тонування волосся
            new() { Value = "Тонування волосся", Text = "Тонування волосся", Group = hairGroup },
            // Пункт списку: кератинове вирівнювання
            new() { Value = "Кератинове вирівнювання", Text = "Кератинове вирівнювання", Group = hairGroup },
            // Пункт списку: ботокс для волосся
            new() { Value = "Ботокс для волосся", Text = "Ботокс для волосся", Group = hairGroup },
            // Пункт списку: ламінування волосся
            new() { Value = "Ламінування волосся", Text = "Ламінування волосся", Group = hairGroup },
            // Пункт списку: відновлення та догляд за волоссям
            new() { Value = "Відновлення та догляд за волоссям", Text = "Відновлення та догляд за волоссям", Group = hairGroup },

            // Пункт списку: базовий манікюр
            new() { Value = "Манікюр", Text = "Манікюр", Group = nailsGroup },
            // Пункт списку: манікюр із покриттям гель-лаком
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
            // Пункт списку: педикюр із покриттям гель-лаком
            new() { Value = "Педикюр із покриттям гель-лаком", Text = "Педикюр із покриттям гель-лаком", Group = nailsGroup },
            // Пункт списку: парафінотерапія рук
            new() { Value = "Парафінотерапія рук", Text = "Парафінотерапія рук", Group = nailsGroup },

            // Пункт списку: чистка обличчя
            new() { Value = "Чистка обличчя", Text = "Чистка обличчя", Group = cosmetologyGroup },
            // Пункт списку: ультразвукова чистка обличчя
            new() { Value = "Ультразвукова чистка обличчя", Text = "Ультразвукова чистка обличчя", Group = cosmetologyGroup },
            // Пункт списку: комбінована чистка обличчя
            new() { Value = "Комбінована чистка обличчя", Text = "Комбінована чистка обличчя", Group = cosmetologyGroup },
            // Пункт списку: пілінг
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