using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace razor.Pages;

public class IndexModel : PageModel
{
    private readonly ITime time;

    public String Message { get; private set; } = "";
    public IndexModel(ITime time)
    {
        this.time = time;
    }
    public void OnGet()
    {
        Message = time.GetTime();
    }
}
