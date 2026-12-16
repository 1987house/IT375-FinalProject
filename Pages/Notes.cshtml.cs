using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NorthgateTeamNotes.Pages;

[Authorize]
public class NotesModel(IDataProtectionProvider protection) : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Enter a note.")]
    [StringLength(1000, ErrorMessage = "Use 1,000 characters or fewer.")]
    public string Note { get; set; } = string.Empty;

    [TempData]
    public bool Saved { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
            return Forbid();

        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NorthgateTeamNotes");
        Directory.CreateDirectory(folder);
        var protector = protection.CreateProtector("NorthgateTeamNotes.Note.v1", id.ToString("N"));
        var path = Path.Combine(folder, $"{id:N}.note");
        await System.IO.File.WriteAllTextAsync(path, protector.Protect(Note.Trim()));

        Saved = true;
        return RedirectToPage();
    }
}
