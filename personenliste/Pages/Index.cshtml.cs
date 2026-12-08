using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace personenliste.Pages;

public class IndexModel : PageModel
{
    public List<Person> Personen { get; set; }
    public IndexModel(IPersDb persDb)
    {
        Personen = persDb.GetAll();
    }
    public void OnGet()
    {
    }
}
