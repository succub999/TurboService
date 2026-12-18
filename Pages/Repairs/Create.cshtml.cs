using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;
using StudentRecords.Models;

namespace StudentRecords.Pages.Repairs;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly AppDbContext _context;

    public CreateModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Repair Repair { get; set; } = new()
    {
        RepairDate = DateTime.Today,
        IsDone = false
    };

    public SelectList MechanicOptions { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync()
    {
        await LoadMechanicsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadMechanicsAsync(Repair.MechanicId);
            return Page();
        }

        _context.Repairs.Add(Repair);
        await _context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }

    private async Task LoadMechanicsAsync(int? selectedId = null)
    {
        var mechanics = await _context.Mechanics
            .OrderBy(m => m.FullName)
            .ToListAsync();
        MechanicOptions = new SelectList(mechanics, "Id", "FullName", selectedId);
    }
}