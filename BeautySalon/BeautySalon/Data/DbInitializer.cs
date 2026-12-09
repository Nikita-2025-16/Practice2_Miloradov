// Підключаємо наші моделі
using BeautySalon.Models;
// Підключаємо функціонал EF Core для автоматичного застосування міграцій
using Microsoft.EntityFrameworkCore;

// Простір імен для роботи з даними
namespace BeautySalon.Data;

// Статичний клас для початкового заповнення бази даних тестовими даними (Seed)
public static class DbInitializer
{
    // Метод Seed отримує на вхід екземпляр нашого контексту БД
    public static void Seed(AppDbContext context)
    {
        // Автоматично застосовує всі не застосовані міграції і створює БД, якщо її ще немає
        context.Database.Migrate();

        // Перевіряємо, чи є вже майстри в таблиці. Якщо база не порожня — перериваємо заповнення
        if (context.Masters.Any()) return;

        // Створюємо список із трьох майстрів для довідкової таблиці
        var masters = new List<Master>
        {
            // Створення першого майстра
            new() { FullName = "Мельник Олена", Specialization = "Перукар-стиліст", Phone = "+380501112233" },
            // Створення другого майстра
            new() { FullName = "Савченко Ірина", Specialization = "Майстер манікюру", Phone = "+380674445566" },
            // Створення третього майстра
            new() { FullName = "Кравчук Наталія", Specialization = "Косметолог", Phone = "+380637778899" }
        };
        // Додаємо всіх майстрів у DbSet
        context.Masters.AddRange(masters);
        // Зберігаємо зміни до БД, щоб майстри отримали свої Id
        context.SaveChanges();

        // Створюємо список із 10 записів, прив'язуючи їх до Id щойно збережених майстрів
        var appointments = new List<Appointment>
        {
            // Запис 1 (до майстра 0)
            new() { ClientName = "Коваленко Марія", Phone = "+380501234567", ServiceName = "Жіноча стрижка", VisitTime = DateTime.Today.AddDays(1).AddHours(10), Price = 650, MasterId = masters[0].Id, IsConfirmed = true },
            // Запис 2 (до майстра 1)
            new() { ClientName = "Бондаренко Анна", Phone = "+380974445566", ServiceName = "Манікюр", VisitTime = DateTime.Today.AddDays(1).AddHours(12), Price = 550, MasterId = masters[1].Id },
            // Запис 3 (до майстра 2)
            new() { ClientName = "Ткаченко Вікторія", Phone = "+380637778899", ServiceName = "Чистка обличчя", VisitTime = DateTime.Today.AddDays(2).AddHours(14), Price = 900, MasterId = masters[2].Id },
            // Запис 4 (до майстра 0)
            new() { ClientName = "Шевченко Ігор", Phone = "+380990001122", ServiceName = "Чоловіча стрижка", VisitTime = DateTime.Today.AddDays(2).AddHours(16), Price = 450, MasterId = masters[0].Id, IsConfirmed = true },
            // Запис 5 (до майстра 0)
            new() { ClientName = "Лисенко Оксана", Phone = "+380672223344", ServiceName = "Фарбування волосся", VisitTime = DateTime.Today.AddDays(3).AddHours(11), Price = 1400, MasterId = masters[0].Id },
            // Запис 6 (до майстра 1)
            new() { ClientName = "Павленко Діана", Phone = "+380935556677", ServiceName = "Педикюр класичний", VisitTime = DateTime.Today.AddDays(4).AddHours(15), Price = 600, MasterId = masters[1].Id },
            // Запис 7 (до майстра 2)
            new() { ClientName = "Іванова Світлана", Phone = "+380501112244", ServiceName = "Пілінг", VisitTime = DateTime.Today.AddDays(5).AddHours(10), Price = 800, MasterId = masters[2].Id },
            // Запис 8 (до майстра 0)
            new() { ClientName = "Сидоренко Петро", Phone = "+380671112255", ServiceName = "Чоловіча стрижка", VisitTime = DateTime.Today.AddDays(5).AddHours(12), Price = 450, MasterId = masters[0].Id },
            // Запис 9 (до майстра 1)
            new() { ClientName = "Григоренко Яна", Phone = "+380631112266", ServiceName = "Зняття гель-лаку", VisitTime = DateTime.Today.AddDays(6).AddHours(14), Price = 150, MasterId = masters[1].Id },
            // Запис 10 (до майстра 0)
            new() { ClientName = "Романенко Юлія", Phone = "+380991112277", ServiceName = "Фарбування волосся", VisitTime = DateTime.Today.AddDays(6).AddHours(16), Price = 1500, MasterId = masters[0].Id }
        };
        // Додаємо всі 10 записів у DbSet
        context.Appointments.AddRange(appointments);
        // Фіксуємо транзакцію в базу даних
        context.SaveChanges();
    }
}