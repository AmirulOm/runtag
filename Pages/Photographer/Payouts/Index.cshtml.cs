using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Runtag.Pages.Photographer.Payouts;

[Authorize(Roles = "Photographer")]
public class IndexModel : PageModel
{
    public void OnGet()
    {
    }
}
