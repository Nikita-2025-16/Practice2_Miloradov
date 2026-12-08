// Підключаємо простір імен для стандартних атрибутів Data Annotations
using System.ComponentModel.DataAnnotations;
// Підключаємо власні атрибути перевірки (WorkingHours, NotInPast)
using BeautySalon.Validation;

// Простір імен моделей проєкту
namespace BeautySalon.Models;

// Клас моделі, що описує один запис клієнта до салону краси
public class Appointment
{
    // Унікальний ідентифікатор запису
    public int Id { get; set; }

    // Назва поля для підписів і повідомлень про помилки
    [Display(Name = "ПІБ клієнта")]
    // Обов'язкове для заповнення поле
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    // Обмеження довжини рядка від 2 до 100 символів
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Поле «{0}» має містити від {2} до {1} символів.")]
    // Регулярний вираз: дозволені лише українські літери, пробіли, апостроф і дефіс
    [RegularExpression(@"^[А-ЯІЇЄҐа-яіїєґ'’\-\s]+$", ErrorMessage = "Поле «{0}» має містити лише українські літери, пробіли, апостроф або дефіс.")]
    public string ClientName { get; set; } = "";

    // Назва поля телефону
    [Display(Name = "Телефон")]
    // Обов'язкове поле
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    // Регулярний вираз для перевірки формату +380 та 9 цифр після нього
    [RegularExpression(@"^\+380\d{9}$", ErrorMessage = "Поле «{0}» має бути у форматі +380XXXXXXXXX (наприклад, +380501112233).")]
    public string Phone { get; set; } = "";

    // Назва поля послуги
    [Display(Name = "Послуга")]
    // Перевірка, що послугу обрано зі списку
    [Required(ErrorMessage = "Оберіть значення для поля «{0}» зі списку.")]
    public string ServiceName { get; set; } = "";

    // Назва поля майстра
    [Display(Name = "Майстер")]
    // Перевірка, що майстра обрано зі списку
    [Required(ErrorMessage = "Оберіть значення для поля «{0}» зі списку.")]
    public string MasterName { get; set; } = "";

    // Назва поля дати та часу візиту
    [Display(Name = "Дата та час візиту")]
    // Обов'язкове поле
    [Required(ErrorMessage = "Поле «{0}» обов'язкове.")]
    // Власний атрибут: дата та час не можуть бути в минулому
    [NotInPast]
    // Власний атрибут: час візиту має бути в межах 09:00–20:00
    [WorkingHours(9, 20)]
    public DateTime VisitTime { get; set; } = DateTime.Today.AddDays(1).AddHours(10);

    // Назва поля вартості послуги
    [Display(Name = "Вартість (грн)")]
    // Допустимий діапазон ціни від 50 до 20 000 грн
    [Range(typeof(decimal), "50", "20000", ErrorMessage = "Поле «{0}» має бути в межах від {1} до {2} грн.")]
    public decimal Price { get; set; }

    // Назва необов'язкового поля примітки
    [Display(Name = "Примітка")]
    // Максимальна довжина примітки — 200 символів
    [StringLength(200, ErrorMessage = "Поле «{0}» не може перевищувати {1} символів.")]
    // Тип string? означає, що поле може бути порожнім (null)
    public string? Notes { get; set; }

    // Назва прапорця статусу підтвердження
    [Display(Name = "Запис підтверджено")]
    // Булева властивість: true — підтверджено, false — очікує
    public bool IsConfirmed { get; set; }
}