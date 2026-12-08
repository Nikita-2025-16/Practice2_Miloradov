// Підключаємо простір імен для базового класу PageModel
using Microsoft.AspNetCore.Mvc.RazorPages;

// Простір імен головних сторінок проєкту
namespace BeautySalon.Pages
{
    // Модель сторінки "Про нас"
    public class AboutModel : PageModel
    {
        // Властивість для зберігання відформатованого серверного часу
        public string ServerTime { get; private set; } = "";

        // Обробник GET-запиту (викликається при завантаженні сторінки)
        public void OnGet()
        {
            // Форматуємо поточний серверний час у рядок (день.місяць.рік години:хвилини:секунди)
            ServerTime = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }
    }
}