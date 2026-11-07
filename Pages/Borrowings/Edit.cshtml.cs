
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Neamtu_Marian_lab2.Models;

namespace Neamtu_Marian_lab2.Pages.Borrowings;

public class EditModel : PageModel
{
    private readonly Neamtu_Marian_lab2Context _context;

    public EditModel(Neamtu_Marian_lab2Context context)
    {
        _context = context;
    }

    [BindProperty]
    public Borrowing Borrowing { get; set; } = default!;

    public SelectList MemberList { get; set; } = default!;
    public SelectList BookList { get; set; } = default!;

    private async Task LoadDropdownsAsync()
    {
        var members = await _context.Member
            .OrderBy(m => m.LastName)
            .ThenBy(m => m.FirstName)
            .ToListAsync();

        MemberList = new SelectList(
            members.Select(m => new
            {
                m.ID,
                Name = string.IsNullOrWhiteSpace(m.FullName)
                    ? m.Email
                    : m.FullName
            }),
            "ID",
            "Name");

        var books = await _context.Book
            .Include(b => b.Authors)
            .OrderBy(b => b.Title)
            .ToListAsync();

        BookList = new SelectList(
            books.Select(b => new
            {
                b.ID,
                Description = b.Title + " - " +
                    (b.Authors != null
                        ? b.Authors.LastName + " " + b.Authors.FirstName
                        : "Autor necunoscut")
            }),
            "ID",
            "Description");
    }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var borrowing = await _context.Borrowing
            .FirstOrDefaultAsync(m => m.ID == id);

        if (borrowing is null)
        {
            return NotFound();
        }

        Borrowing = borrowing;

        await LoadDropdownsAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync();
            return Page();
        }

        _context.Attach(Borrowing).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!BorrowingExists(Borrowing.ID))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool BorrowingExists(int id)
    {
        return _context.Borrowing.Any(e => e.ID == id);
    }
}
