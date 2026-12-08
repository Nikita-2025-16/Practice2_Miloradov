// Підключаємо простір імен, де міститься базовий клас ValidationAttribute
using System.ComponentModel.DataAnnotations;

// Оголошуємо простір імен для власних правил валідації
namespace BeautySalon.Validation;

// Створюємо клас власного атрибута, успадкований від ValidationAttribute
public class WorkingHoursAttribute : ValidationAttribute
{
    // Поле для збереження часу початку робочого дня
    private readonly TimeSpan _start;
    // Поле для збереження часу завершення робочого дня
    private readonly TimeSpan _end;

    // Конструктор атрибута з параметрами за замовчуванням: з 9:00 до 20:00
    public WorkingHoursAttribute(int startHour = 9, int endHour = 20)
    {
        // Перетворюємо годину початку на інтервал часу TimeSpan
        _start = TimeSpan.FromHours(startHour);
        // Перетворюємо годину завершення на інтервал часу TimeSpan
        _end = TimeSpan.FromHours(endHour);
        // Задаємо шаблон повідомлення про помилку ({0} підставить назву поля з [Display])
        ErrorMessage = $"Поле «{{0}}» має бути в межах робочих годин ({startHour:D2}:00–{endHour:D2}:00).";
    }

    // Перевизначаємо метод перевірки коректності значення
    public override bool IsValid(object? value)
    {
        // Якщо значення не є датою/часом (наприклад, порожнє), пропускаємо (це перевірить [Required])
        if (value is not DateTime dt) return true;

        // Отримуємо лише час (години та хвилини) із переданої дати
        var time = dt.TimeOfDay;
        // Повертаємо true, якщо час потрапляє в інтервал від _start до _end включно
        return time >= _start && time <= _end;
    }
}