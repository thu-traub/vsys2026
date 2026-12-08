using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace personenliste.Pages;

public class IndexModel : PageModel
{
    public List<Person> Personen { get; set; } = new List<Person>();
    public void OnGet()
    {
    }
}
