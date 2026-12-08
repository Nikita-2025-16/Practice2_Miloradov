// Простір імен моделей проєкту
namespace BeautySalon.Models;

// Статичний клас-сховище записів клієнтів у пам'яті застосунку
public static class AppointmentStore
{
    // Початковий список тестових записів із коректними номерами (+380...) та робочими годинами
    private static readonly List<Appointment> _items = new()
    {
        new() { Id = 1, ClientName = "Коваленко Марія", Phone = "+380501112233", MasterName = "Мельник Олена", ServiceName = "Жіноча стрижка", VisitTime = DateTime.Today.AddDays(1).AddHours(10), Price = 650, IsConfirmed = true },
        new() { Id = 2, ClientName = "Бондаренко Анна", Phone = "+380974445566", MasterName = "Савченко Ірина", ServiceName = "Манікюр", VisitTime = DateTime.Today.AddDays(1).AddHours(12), Price = 550 },
        new() { Id = 3, ClientName = "Ткаченко Вікторія", Phone = "+380637778899", MasterName = "Кравчук Наталія", ServiceName = "Чистка обличчя", VisitTime = DateTime.Today.AddDays(2).AddHours(14), Price = 900 },
        new() { Id = 4, ClientName = "Шевченко Ігор", Phone = "+380990001122", MasterName = "Коваль Олександр", ServiceName = "Чоловіча стрижка", VisitTime = DateTime.Today.AddDays(2).AddHours(16), Price = 450, IsConfirmed = true },
        new() { Id = 5, ClientName = "Лисенко Оксана", Phone = "+380672223344", MasterName = "Мельник Олена", ServiceName = "Фарбування волосся", VisitTime = DateTime.Today.AddDays(3).AddHours(11), Price = 1400 },
        new() { Id = 6, ClientName = "Павленко Діана", Phone = "+380935556677", MasterName = "Савченко Ірина", ServiceName = "Педикюр класичний", VisitTime = DateTime.Today.AddDays(4).AddHours(15), Price = 600 }
    };

    // Повертає весь список записів лише для читання
    public static IReadOnlyList<Appointment> GetAll() => _items;

    // Шукає запис за ідентифікатором або повертає null, якщо його немає
    public static Appointment? Find(int id) => _items.FirstOrDefault(a => a.Id == id);

    // Додає новий запис, автоматично призначаючи йому наступний вільний Id
    public static void Add(Appointment a)
    {
        // Обчислюємо максимальний наявний Id і збільшуємо на 1
        a.Id = _items.Count == 0 ? 1 : _items.Max(x => x.Id) + 1;
        // Додаємо об'єкт до списку
        _items.Add(a);
    }

    // Оновлює поля наявного запису під час редагування
    public static bool Update(Appointment updated)
    {
        // Знаходимо запис у списку за його Id
        var existing = Find(updated.Id);
        // Якщо запис не знайдено, повертаємо false
        if (existing == null) return false;

        // Оновлюємо всі редаговані властивості запису
        existing.ClientName = updated.ClientName;
        existing.Phone = updated.Phone;
        existing.ServiceName = updated.ServiceName;
        existing.MasterName = updated.MasterName;
        existing.VisitTime = updated.VisitTime;
        existing.Price = updated.Price;
        existing.Notes = updated.Notes;
        existing.IsConfirmed = updated.IsConfirmed;
        // Повертаємо true як ознаку успішного оновлення
        return true;
    }

    // Видаляє запис за його Id і повертає true, якщо видалення відбулося
    public static bool Remove(int id) => _items.RemoveAll(a => a.Id == id) > 0;
}