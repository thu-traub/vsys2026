using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace razor_form.Pages;

public class IndexModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public Person Person { get; set; } = new Person();
    public void OnGet()
    {
    }
}

public class Person
{
    public string Name { get; set; } = "";
    public string Vorname { get; set; } = "";
}