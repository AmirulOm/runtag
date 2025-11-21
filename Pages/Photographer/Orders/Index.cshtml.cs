using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Runtag.Pages.Photographer.Orders;

[Authorize(Roles = "Photographer")]
public class IndexModel : PageModel
{
    public void OnGet()
    {
    }
}
