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

    public PaginatedResult<AlertMessageRecord> Result { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(
        [FromServices] IAlertRepository repository,
        CancellationToken token)
    {
        var pageNumber = Math.Clamp(PageNumber, 1, int.MaxValue / PageSize);
        if (pageNumber != PageNumber) return RedirectToPage(new { pageNumber });

        var paging = new PaginatedRequest(PageNumber, PageSize);
        Result = await repository.ListAsync(paging, token);

        pageNumber = Math.Max(1, Result.TotalPages);
        if (pageNumber < PageNumber) return RedirectToPage(new { pageNumber });

        return Page();
    }
}
