// Підключаємо ядро Entity Framework Core
using Microsoft.EntityFrameworkCore;
// Підключаємо простори імен з нашими моделями
using BeautySalon.Models;

// Простір імен для роботи з даними
namespace BeautySalon.Data;

// Клас контексту, який успадковується від базового класу DbContext
public class AppDbContext : DbContext
{
    // Конструктор, який приймає налаштування контексту (зокрема, рядок підключення) і передає їх у базовий клас
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // DbSet представляє таблицю Masters у базі даних
    public DbSet<Master> Masters => Set<Master>();
    // DbSet представляє таблицю Appointments у базі даних
    public DbSet<Appointment> Appointments => Set<Appointment>();

    // Перевизначаємо метод налаштування моделі бази даних за допомогою Fluent API
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Викликаємо базовий метод (корисно для внутрішньої конфігурації Identity та інших механізмів)
        base.OnModelCreating(modelBuilder);

        // Налаштування унікального складеного індексу для таблиці Appointments 
        modelBuilder.Entity<Appointment>()
            // Вказуємо, що комбінація "Id майстра" + "Час візиту" має бути індексом
            .HasIndex(a => new { a.MasterId, a.VisitTime })
            // Робимо цей індекс унікальним (один майстер не може мати два записи на один і той самий час)
            .IsUnique();

        // Налаштування зв'язку "один до багатьох" та заборони видалення майстра
        modelBuilder.Entity<Appointment>()
            // Один запис (Appointment) має одного майстра (Master)
            .HasOne(a => a.Master)
            // Один майстер (Master) має багато записів (Appointments)
            .WithMany(m => m.Appointments)
            // Зв'язок будується через зовнішній ключ MasterId у таблиці Appointments
            .HasForeignKey(a => a.MasterId)
            // Забороняємо видалення майстра з БД, якщо до нього прив'язані записи (DeleteBehavior.Restrict)
            .OnDelete(DeleteBehavior.Restrict);
    }
}