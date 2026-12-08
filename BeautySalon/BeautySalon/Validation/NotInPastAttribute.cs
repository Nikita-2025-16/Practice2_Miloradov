// Підключаємо простір імен для роботи з атрибутами валідації
using System.ComponentModel.DataAnnotations;

// Оголошуємо простір імен проєкту для правил перевірки
namespace BeautySalon.Validation;

// Створюємо атрибут перевірки, що дата не перебуває в минулому
public class NotInPastAttribute : ValidationAttribute
{
    // Конструктор атрибута без параметрів
    public NotInPastAttribute()
    {
        // Встановлюємо текст помилки українською мовою
        ErrorMessage = "Поле «{0}» не може бути в минулому.";
    }

    // Метод, який виконує перевірку переданого значення
    public override bool IsValid(object? value)
    {
        // Якщо значення не є типом DateTime, повертаємо true
        if (value is not DateTime dt) return true;

        // Перевіряємо, що обрані дата і час не менші за поточний момент
        return dt >= DateTime.Now;
    }
}