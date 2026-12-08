// Підключаємо простір імен для використання класу PageModel
using Microsoft.AspNetCore.Mvc.RazorPages;

// Оголошуємо простір імен для сторінок майстрів
namespace BeautySalon.Pages.Masters
{
    // Клас моделі сторінки інформації про майстра
    public class InfoModel : PageModel
    {
        // Необов'язкова властивість (з типом string?), яка зберігає ім'я майстра
        public string? MasterName { get; private set; }

        // Обробник GET-запиту, що приймає необов'язковий параметр name
        public void OnGet(string? name)
        {
            // Зберігаємо значення параметра у властивість моделі
            MasterName = name;
        }
    }
}