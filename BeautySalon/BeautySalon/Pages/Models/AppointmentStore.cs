// Оголошуємо простір імен для моделей проєкту
namespace BeautySalon.Models;

// Статичний клас тимчасового сховища записів у пам'яті програми
public static class AppointmentStore
{
    // Приватний список початкових записів клієнтів із прив'язкою до числових кодів майстрів (MasterId)
    private static readonly List<Appointment> _items = new()
    {
        // Перший тестовий запис (закріплений за майстром із MasterId = 1)
        new Appointment
        {
            // Унікальний ідентифікатор запису
            Id = 1,
            // ПІБ клієнта
            ClientName = "Коваленко Марія",
            // Контактний номер телефону
            Phone = "+380501112233",
            // Назва обраної послуги
            ServiceName = "Жіноча стрижка",
            // Ідентифікатор майстра зі списку майстрів
            MasterId = 1,
            // Дата та час візиту (завтра о 10:00)
            VisitTime = DateTime.Today.AddDays(1).AddHours(10),
            // Вартість послуги у гривнях
            Price = 650m,
            // Статус підтвердження запису
            IsConfirmed = true
        },
        // Другий тестовий запис (закріплений за майстром із MasterId = 2)
        new Appointment
        {
            // Унікальний ідентифікатор запису
            Id = 2,
            // ПІБ клієнта
            ClientName = "Бондаренко Анна",
            // Контактний номер телефону
            Phone = "+380672223344",
            // Назва обраної послуги
            ServiceName = "Манікюр",
            // Ідентифікатор майстра зі списку майстрів
            MasterId = 2,
            // Дата та час візиту (завтра о 12:00)
            VisitTime = DateTime.Today.AddDays(1).AddHours(12),
            // Вартість послуги у гривнях
            Price = 550m,
            // Необов'язкова примітка до запису
            Notes = "Покриття гель-лаком",
            // Запис очікує підтвердження
            IsConfirmed = false
        },
        // Третій тестовий запис (закріплений за майстром із MasterId = 3)
        new Appointment
        {
            // Унікальний ідентифікатор запису
            Id = 3,
            // ПІБ клієнта
            ClientName = "Ткаченко Вікторія",
            // Контактний номер телефону
            Phone = "+380633334455",
            // Назва обраної послуги
            ServiceName = "Чистка обличчя",
            // Ідентифікатор майстра зі списку майстрів
            MasterId = 3,
            // Дата та час візиту (післязавтра о 14:00)
            VisitTime = DateTime.Today.AddDays(2).AddHours(14),
            // Вартість послуги у гривнях
            Price = 900m,
            // Запис підтверджено
            IsConfirmed = true
        }
    };

    // Метод повертає всі записи, відсортовані за датою та часом візиту
    public static List<Appointment> GetAll() =>
        _items.OrderBy(a => a.VisitTime).ToList();

    // Метод знаходить запис за його ідентифікатором або повертає null, якщо запис не знайдено
    public static Appointment? GetById(int id) =>
        _items.FirstOrDefault(a => a.Id == id);

    // Метод додає новий запис до списку з автоматичною генерацією наступного Id
    public static void Add(Appointment item)
    {
        // Визначаємо новий унікальний ідентифікатор на основі максимального наявного Id
        item.Id = _items.Count == 0 ? 1 : _items.Max(a => a.Id) + 1;
        // Фіксуємо поточний час створення запису
        item.CreatedAt = DateTime.Now;
        // Додаємо об'єкт до колекції
        _items.Add(item);
    }

    // Метод оновлює поля наявного запису після редагування у формі
    public static bool Update(Appointment item)
    {
        // Шукаємо запис у списку за його Id
        var existing = GetById(item.Id);
        // Якщо запис не знайдено — повертаємо false
        if (existing is null) return false;

        // Оновлюємо ПІБ клієнта
        existing.ClientName = item.ClientName;
        // Оновлюємо номер телефону
        existing.Phone = item.Phone;
        // Оновлюємо назву послуги
        existing.ServiceName = item.ServiceName;
        // Оновлюємо числовий код обраного майстра
        existing.MasterId = item.MasterId;
        // Оновлюємо дату та час візиту
        existing.VisitTime = item.VisitTime;
        // Оновлюємо вартість послуги
        existing.Price = item.Price;
        // Оновлюємо текст примітки
        existing.Notes = item.Notes;
        // Оновлюємо статус підтвердження запису
        existing.IsConfirmed = item.IsConfirmed;

        // Повертаємо true як ознаку успішного оновлення
        return true;
    }

    // Метод видаляє запис зі списку за його ідентифікатором
    public static bool Delete(int id)
    {
        // Знаходимо потрібний запис
        var existing = GetById(id);
        // Якщо запис відсутній — повертаємо false
        if (existing is null) return false;

        // Видаляємо знайдений об'єкт зі списку та повертаємо результат операції
        return _items.Remove(existing);
    }

    // Метод встановлює статус підтвердження запису (IsConfirmed = true)
    public static bool Confirm(int id)
    {
        // Знаходимо запис за ідентифікатором
        var existing = GetById(id);
        // Якщо запис не знайдено — повертаємо false
        if (existing is null) return false;

        // Позначаємо запис як підтверджений
        existing.IsConfirmed = true;
        // Повертаємо true після зміни статусу
        return true;
    }
}