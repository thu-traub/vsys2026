using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace razor.Pages;

public class IndexModel : PageModel
{
    public DateTime CurrentTime { get; set; } = DateTime.Now;
    public void OnGet()
    {
        CurrentTime = DateTime.Now;
    }
}
