using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace WebApp.Pages;

public class ParserTestModel : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Please enter a sample email.")]
    public string EmailContent { get; set; } = string.Empty;

    public string? ParsedResult { get; private set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // TODO: Integrate with Mail Parser Service.
        //ParsedResult = EmailContent;

        // TODO: Replace sample output with Mail Parser Service.
        ParsedResult = """
            Subject: Air Quality Monitor Alert

            Location: Cumming
            County: Forsyth
            Monitor ID: GA-001
            Pollutant: Ozone
            AQI: 125
            Concentration: 0.085
            Unit: ppm
            Alert Level: Orange
            Monitoring Date: December 9, 2026, 2:00 PM -05:00
            """;

        return Page();
    }
}