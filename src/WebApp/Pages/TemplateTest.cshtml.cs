using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.MailParserService;
using Services.MessageDeliveryService;
using System.ComponentModel.DataAnnotations;

namespace WebApp.Pages;

public class TemplateTestModel : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Please enter a sample email.")]
    public string EmailContent { get; set; } = string.Empty;

    public OutgoingMessage? ParsedResult { get; private set; }

    public IActionResult OnPost([FromServices] IMailParserService parserService)
    {
        if (!ModelState.IsValid) return Page();

        ParsedResult = parserService.ParseMail(EmailContent);

        return Page();
    }
}
