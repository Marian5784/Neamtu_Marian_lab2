
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Neamtu_Marian_lab2.Models;

namespace Neamtu_Marian_lab2.Pages.Borrowings;

public class CreateModel : PageModel
{
    private readonly Neamtu_Marian_lab2Context _context;

    public CreateModel(Neamtu_Marian_lab2Context context)
    {
        _context = context;
    }

    [BindProperty]
    public Borrowing Borrowing { get; set; } = default!;

    public IActionResult OnGet()
    {
        LoadDropdownLists();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            LoadDropdownLists();
            return Page();
        }

        _context.Borrowing.Add(Borrowing);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }

    private void LoadDropdownLists()
    {
        var bookList = _context.Book
            .Include(b => b.Authors)
            .Select(b => new
            {
                b.ID,
                BookFullName = b.Title + " - " +
                    (b.Authors != null
                        ? b.Authors.LastName + " " + b.Authors.FirstName
                        : "Autor necunoscut")
            })
            .ToList();

        var memberList = _context.Member
            .Select(m => new
            {
                m.ID,
                FullName = m.FirstName + " " + m.LastName
            })
            .ToList();

        ViewData["BookID"] = new SelectList(
            bookList, "ID", "BookFullName");

        ViewData["MemberID"] = new SelectList(
            memberList, "ID", "FullName");
    }
}
