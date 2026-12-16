using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NorthgateTeamNotes.Pages;

[Authorize]
public class MyNoteModel(IDataProtectionProvider protection) : PageModel
{
    [BindProperty]
    public bool ConfirmDelete { get; set; }
    public string? Note { get; private set; }

    public async Task<IActionResult> OnGetAsync()
    {
        if (!TryGetUserId(out var id)) return Forbid();
        await LoadNoteAsync(id);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!TryGetUserId(out var id)) return Forbid();
        if (!ConfirmDelete)
            ModelState.AddModelError(nameof(ConfirmDelete), "Check the box to confirm.");
        if (!ModelState.IsValid)
        {
            await LoadNoteAsync(id);
            return Page();
        }

        System.IO.File.Delete(NotePath(id));
        return RedirectToPage();
    }

    private bool TryGetUserId(out Guid id) =>
        Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out id);

    private static string NotePath(Guid id) => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "NorthgateTeamNotes", $"{id:N}.note");

    private async Task LoadNoteAsync(Guid id)
    {
        var path = NotePath(id);
        if (!System.IO.File.Exists(path)) return;
        var protector = protection.CreateProtector("NorthgateTeamNotes.Note.v1", id.ToString("N"));
        Note = protector.Unprotect(await System.IO.File.ReadAllTextAsync(path));
    }
}
