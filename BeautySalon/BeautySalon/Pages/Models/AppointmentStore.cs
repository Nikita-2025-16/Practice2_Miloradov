namespace BeautySalon.Models;

public static class AppointmentStore
{
    // Початковий список записів у пам'яті
    private static readonly List<Appointment> _items = new()
    {
        new() { Id = 1, ClientName = "Коваленко Марія", Phone = "050-111-22-33", MasterName = "Мельник Олена", ServiceName = "Жіноча стрижка", VisitTime = DateTime.Now.AddHours(2), Price = 650, IsConfirmed = true },
        new() { Id = 2, ClientName = "Бондаренко Анна", Phone = "097-444-55-66", MasterName = "Савченко Ірина", ServiceName = "Манікюр", VisitTime = DateTime.Now.AddDays(1), Price = 550 },
        new() { Id = 3, ClientName = "Ткаченко Вікторія", Phone = "063-777-88-99", MasterName = "Кравчук Наталія", ServiceName = "Чистка обличчя", VisitTime = DateTime.Now.AddDays(2), Price = 900 },
        new() { Id = 4, ClientName = "Шевченко Ігор", Phone = "099-000-11-22", MasterName = "Коваль Олександр", ServiceName = "Чоловіча стрижка", VisitTime = DateTime.Now.AddHours(-1), Price = 450, IsConfirmed = true },
        new() { Id = 5, ClientName = "Лисенко Оксана", Phone = "067-222-33-44", MasterName = "Мельник Олена", ServiceName = "Фарбування волосся", VisitTime = DateTime.Now.AddDays(3), Price = 1400 },
        new() { Id = 6, ClientName = "Павленко Діана", Phone = "093-555-66-77", MasterName = "Савченко Ірина", ServiceName = "Педикюр класичний", VisitTime = DateTime.Now.AddDays(4), Price = 600 }
    };

    public static IReadOnlyList<Appointment> GetAll() => _items;

    public static Appointment? Find(int id) => _items.FirstOrDefault(a => a.Id == id);

    // Додавання нового запису з автоматичною генерацією Id
    public static void Add(Appointment a)
    {
        a.Id = _items.Count == 0 ? 1 : _items.Max(x => x.Id) + 1;
        _items.Add(a);
    }

    public static bool Remove(int id) => _items.RemoveAll(a => a.Id == id) > 0;
}