using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Neamtu_Marian_lab2.Models;

namespace Neamtu_Marian_lab2.Pages.Categories;

public class IndexModel : PageModel
{
    private readonly Neamtu_Marian_lab2Context _context;

    public IndexModel(Neamtu_Marian_lab2Context context)
    {
        _context = context;
    }

    public IList<Category> Category { get; set; } = new List<Category>();

    public IList<Book> Books { get; set; } = new List<Book>();

    public int? SelectedCategoryID { get; set; }

    public async Task OnGetAsync(int? id)
    {
        Category = await _context.Category
            .OrderBy(c => c.CategoryName)
            .ToListAsync();

        if (id != null)
        {
            SelectedCategoryID = id;

            Books = await _context.Book
                .Include(b => b.Authors)
                .Include(b => b.Publisher)
                .Where(b => b.BookCategories != null &&
                            b.BookCategories.Any(bc => bc.CategoryID == id))
                .OrderBy(b => b.Title)
                .ToListAsync();
        }
    }
}