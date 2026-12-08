// Підключення інструментів Razor Pages
using Microsoft.AspNetCore.Mvc.RazorPages;

// Простір імен головних сторінок
namespace BeautySalon.Pages
{
    // Модель сторінки контактів
    public class ContactsModel : PageModel
    {
        // Обробник GET-запиту, залишений порожнім, бо сторінка виводить лише статику
        public void OnGet()
        {
        }
    }
}