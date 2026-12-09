// Підключаємо атрибути перевірки (Required, StringLength тощо)
using System.ComponentModel.DataAnnotations;
// Підключаємо атрибути налаштування схеми БД (наприклад, Column для типа decimal)
using System.ComponentModel.DataAnnotations.Schema;
// Підключаємо власні правила валідації (WorkingHours, NotInPast)
using BeautySalon.Validation;

// Простір імен моделей
namespace BeautySalon.Models;

// Клас основної сутності "Запис"
public class Appointment
{
    // Ідентифікатор запису (первинний ключ)
    public int Id { get; set; }

    // Підпис поля ПІБ
    [Display(Name = "ПІБ клієнта")]
    // Обов'язкове поле
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    // Довжина від 2 до 100 символів
    [StringLength(100, MinimumLength = 2)]
    // Лише українські літери
    [RegularExpression(@"^[А-ЯІЇЄҐа-яіїєґ'’\-\s]+$", ErrorMessage = "Лише українські літери.")]
    // Властивість ПІБ клієнта
    public string ClientName { get; set; } = "";

    // Підпис поля Телефон
    [Display(Name = "Телефон")]
    // Обов'язкове поле
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    // Перевірка формату номера
    [RegularExpression(@"^\+380\d{9}$", ErrorMessage = "Формат: +380XXXXXXXXX")]
    // Властивість телефону клієнта
    public string Phone { get; set; } = "";

    // Підпис поля Послуга
    [Display(Name = "Послуга")]
    // Обов'язкове поле
    [Required(ErrorMessage = "Оберіть послугу.")]
    // Назва послуги
    public string ServiceName { get; set; } = "";

    // Підпис поля часу візиту
    [Display(Name = "Дата та час візиту")]
    // Обов'язкове поле
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    // Наш власний атрибут: перевірка на дату в минулому
    [NotInPast]
    // Наш власний атрибут: перевірка робочих годин (з 9 до 20)
    [WorkingHours(9, 20)]
    // Властивість дати/часу (за замовчуванням — завтра о 10:00)
    public DateTime VisitTime { get; set; } = DateTime.Today.AddDays(1).AddHours(10);

    // Підпис поля Вартості
    [Display(Name = "Вартість (грн)")]
    // Допустимий діапазон ціни
    [Range(typeof(decimal), "50", "20000")]
    // Вказуємо EF Core використовувати в базі точний тип decimal з двома знаками після коми
    [Column(TypeName = "decimal(18,2)")]
    // Властивість ціни
    public decimal Price { get; set; }

    // Підпис поля примітки
    [Display(Name = "Примітка")]
    // Обмеження у 200 символів
    [StringLength(200)]
    // Необов'язкове поле (string?) для приміток
    public string? Notes { get; set; }

    // Підпис статусу підтвердження
    [Display(Name = "Запис підтверджено")]
    // Булева властивість статусу
    public bool IsConfirmed { get; set; }

    // Підпис поля дати створення запису
    [Display(Name = "Дата створення")]
    // Властивість, що автоматично зберігає час створення запису
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // ЗВ'ЯЗОК ІЗ ТАБЛИЦЕЮ МАЙСТРІВ
    [Display(Name = "Майстер")]
    // Зовнішній ключ, який вказує на Id майстра (обов'язковий)
    public int MasterId { get; set; }
    // Навігаційна властивість (зі знаком ? щоб не заважала валідації при створенні форми)
    public Master? Master { get; set; }
}