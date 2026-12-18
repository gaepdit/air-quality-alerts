using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Repositories.Alerts;
using Services.Repositories.Pagination;

namespace WebApp.Pages;

public class MessageLogModel : PageModel
{
    private const int PageSize = 20;

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    public PaginatedResult<AlertMessageRecord> Result { get; private set; }
        = new([], 0, new PaginatedRequest(1, PageSize));

    public async Task<IActionResult> OnGetAsync(
        [FromServices] IAlertRepository repository,
        CancellationToken token)
    {
        PageNumber = Math.Clamp(
            PageNumber, 1, int.MaxValue / PageSize);

        var paging = new PaginatedRequest(PageNumber, PageSize);

        Result = await repository.ListAsync(paging, token);

        if (PageNumber > Math.Max(1, Result.TotalPages))
        {
            return RedirectToPage(new
            {
                pageNumber = Math.Max(1, Result.TotalPages)
            });
        }

        return Page();
    }
}