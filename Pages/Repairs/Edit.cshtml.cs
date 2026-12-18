using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;
using StudentRecords.Models;

namespace StudentRecords.Pages.Repairs;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly AppDbContext _context;

    public EditModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Repair Repair { get; set; } = new();

    public SelectList MechanicsSelectList { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var repair = await _context.Repairs.FirstOrDefaultAsync(r => r.Id == id);
        if (repair == null)
        {
            return NotFound();
        }

        Repair = repair;
        await LoadMechanicsAsync(Repair.MechanicId);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadMechanicsAsync(Repair.MechanicId);
            return Page();
        }

        _context.Attach(Repair).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }

    private async Task LoadMechanicsAsync(int? selectedId)
    {
        var mechanics = await _context.Mechanics
            .AsNoTracking()
            .GroupBy(m => m.FullName)
            .Select(g => g.OrderBy(m => m.Id).First())
            .OrderBy(m => m.FullName)
            .ToListAsync();

        MechanicsSelectList = new SelectList(mechanics, "Id", "FullName", selectedId);
    }
}