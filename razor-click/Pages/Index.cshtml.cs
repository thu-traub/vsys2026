using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace razor_click.Pages;

public class IndexModel : PageModel
{
    public int ClickCount { get; set; }
    const string SessionKey = "cnt"; 
    public void OnGet()
    {
    }

    public void OnPost(int click)
    {
        var cnt = HttpContext.Session.GetInt32(SessionKey);
        if (cnt == null) cnt = 0;
        ClickCount = cnt.Value+1;
        HttpContext.Session.SetInt32(SessionKey, ClickCount);
    }
}
