using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace razor_click.Pages;

public class IndexModel : PageModel
{
    public int ClickCount { get; set; }
    const string CookieName = "cnt";
    public void OnGet()
    {
    }

    public void OnPost(int click)
    {
        ClickCount = ++click;
    }
}
