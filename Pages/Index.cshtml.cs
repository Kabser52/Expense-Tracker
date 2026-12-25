using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Pages.Expenses;

public class IndexModel : PageModel
{
    public readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;
    public List<Expense> Expenses { get; set; } = new();
    public async Task OnGetAsync()
    {
        Expenses = await _db.Expenses.OrderByDescending(e => e.date).ToListAsync();
    }
}
