using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace razor.Pages;

public class IndexModel : PageModel
{
    private readonly ITime time;
    private readonly ILogger<IndexModel> logger;

    public String Message { get; private set; } = "";
    public IndexModel(ITime time, ILogger<IndexModel> logger)
    {
        this.time = time;
        this.logger = logger;
    }
    public void OnGet()
    {
        Message = time.GetTime();
        logger.LogInformation("OnGet called: " + Message);
    }
}
