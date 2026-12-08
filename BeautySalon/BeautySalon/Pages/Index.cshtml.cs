// Підключаємо простори імен для роботи з MVC та Razor Pages
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

// Простір імен головних сторінок проєкту
namespace BeautySalon.Pages
{
    // Клас моделі стартової сторінки застосунку
    public class IndexModel : PageModel
    {
        // Обробник GET-запиту залишається порожнім, бо головна сторінка статична
        public void OnGet()
        {
        }
    }
}