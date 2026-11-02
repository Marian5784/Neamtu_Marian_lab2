using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Neamtu_Marian_lab2.Models;

namespace Neamtu_Marian_lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Neamtu_Marian_lab2Context _context;

        public IndexModel(Neamtu_Marian_lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = new List<Book>();

        public string TitleSort { get; set; } = "";
        public string AuthorSort { get; set; } = "";
        public string CurrentFilter { get; set; } = "";

        public async Task OnGetAsync(string sortOrder, string searchString)
        {
            TitleSort = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            AuthorSort = sortOrder == "author" ? "author_desc" : "author";
            CurrentFilter = searchString ?? "";

            var books = _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Authors)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                books = books.Where(b =>
                    b.Title.Contains(searchString) ||
                    (b.Authors != null &&
                     (b.Authors.FirstName.Contains(searchString) ||
                      b.Authors.LastName.Contains(searchString))));
            }

            switch (sortOrder)
            {
                case "title_desc":
                    books = books.OrderByDescending(b => b.Title);
                    break;

                case "author":
                    books = books.OrderBy(b => b.Authors!.LastName)
                                 .ThenBy(b => b.Authors!.FirstName);
                    break;

                case "author_desc":
                    books = books.OrderByDescending(b => b.Authors!.LastName)
                                 .ThenByDescending(b => b.Authors!.FirstName);
                    break;

                default:
                    books = books.OrderBy(b => b.Title);
                    break;
            }

            Book = await books.ToListAsync();
        }
    }
}