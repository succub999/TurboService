using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StudentRecords.Data;

namespace StudentRecords.Pages.Mechanics;

public record MechanicListItem(int Id, string FullName, string Qualification, string? Phone, int RepairsCount);

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<MechanicListItem> Mechanics { get; set; } = [];

    public async Task OnGetAsync()
    {
        Mechanics = await _context.Mechanics
            .OrderBy(m => m.Id)
            .Select(m => new MechanicListItem(
                m.Id,
                m.FullName,
                m.Qualification,
                m.Phone,
                m.Repairs.Count))
            .ToListAsync();
    }
}