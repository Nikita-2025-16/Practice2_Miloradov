// Підключаємо простір імен Entity Framework Core для роботи з DbContext, DbSet та ModelBuilder
using Microsoft.EntityFrameworkCore;
// Підключаємо простір імен моделей сутностей проєкту (Appointment, Master)
using BeautySalon.Models;

// Оголошуємо простір імен для класів доступу до бази даних
namespace BeautySalon.Data;

// Клас контексту бази даних застосунку, успадкований від DbContext
public class AppDbContext : DbContext
{
    // Конструктор класу, який приймає параметри підключення та передає їх у базовий клас DbContext
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Властивість для роботи з таблицею записів клієнтів (Appointments) у базі даних
    public DbSet<Appointment> Appointments { get; set; } = default!;
    // Властивість для роботи з таблицею майстрів салону (Masters) у базі даних
    public DbSet<Master> Masters { get; set; } = default!;

    // Перевизначаємо метод налаштування моделі бази даних та зв'язків між таблицями
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Викликаємо базову реалізацію методу OnModelCreating
        base.OnModelCreating(modelBuilder);

        // Налаштовуємо зв'язок «один-до-багатьох» між сутностями Appointment та Master
        modelBuilder.Entity<Appointment>()
            // Вказуємо, що кожен запис клієнта посилається на одного майстра
            .HasOne(a => a.Master)
            // Вказуємо, що один майстер може мати колекцію записів клієнтів
            .WithMany(m => m.Appointments)
            // Задаємо властивість MasterId як зовнішній ключ у таблиці Appointments
            .HasForeignKey(a => a.MasterId)
            // Забороняємо каскадне видалення записів клієнтів при видаленні майстра
            .OnDelete(DeleteBehavior.Restrict);
    }
}