using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BeautySalon.Pages.Masters
{
    public class InfoModel : PageModel
    {
        public string? MasterName { get; private set; }

        public void OnGet(string? name)
        {
            MasterName = name;
        }
    }
}