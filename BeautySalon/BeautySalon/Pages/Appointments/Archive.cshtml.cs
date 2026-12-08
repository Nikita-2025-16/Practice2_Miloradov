// Підключаємо базові класи для створення Razor Pages
using Microsoft.AspNetCore.Mvc.RazorPages;

// Оголошуємо простір імен для сторінок записів
namespace BeautySalon.Pages.Appointments
{
    // Клас моделі сторінки архіву
    public class ArchiveModel : PageModel
    {
        // Властивість для збереження року, доступна лише для читання ззовні
        public int Year { get; private set; }

        // Обробник GET-запиту, що приймає параметр year із маршруту
        public void OnGet(int year)
        {
            // Зберігаємо переданий рік у властивість моделі для виведення на сторінці
            Year = year;
        }
    }
}