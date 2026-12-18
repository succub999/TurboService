using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;
using StudentRecords.Models;

namespace StudentRecords.Pages.Repairs;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public IList<Repair> Repairs { get; set; } = new List<Repair>();

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? WorkTypeFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SortBy { get; set; }

    public List<string> WorkTypeOptions { get; set; } = new();

    public async Task OnGetAsync()
    {
        WorkTypeOptions = await _context.Repairs
            .AsNoTracking()
            .Where(r => !string.IsNullOrWhiteSpace(r.WorkType))
            .Select(r => r.WorkType!)
            .Distinct()
            .OrderBy(w => w)
            .ToListAsync();

        var q = _context.Repairs
            .AsNoTracking()
            .Include(r => r.Mechanic)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            var term = SearchTerm.Trim();
            q = q.Where(r => r.PlateNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(WorkTypeFilter))
        {
            q = q.Where(r => r.WorkType == WorkTypeFilter);
        }

        q = SortBy switch
        {
            "date_asc" => q.OrderBy(r => r.RepairDate).ThenBy(r => r.Id),
            "date_desc" => q.OrderByDescending(r => r.RepairDate).ThenByDescending(r => r.Id),
            "cost_asc" => q.OrderBy(r => r.Cost).ThenBy(r => r.Id),
            "cost_desc" => q.OrderByDescending(r => r.Cost).ThenByDescending(r => r.Id),
            _ => q.OrderByDescending(r => r.Id)
        };

        Repairs = await q.ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var repair = await _context.Repairs.FindAsync(id);
        if (repair != null)
        {
            _context.Repairs.Remove(repair);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}