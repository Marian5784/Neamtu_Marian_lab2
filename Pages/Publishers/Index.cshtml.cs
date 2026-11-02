using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Neamtu_Marian_lab2.Models;
using Neamtu_Marian_lab2.ViewModels;

namespace Neamtu_Marian_lab2.Pages.PublisherPages
{
    public class IndexModel : PageModel
    {
        private readonly Neamtu_Marian_lab2Context _context;

        public IndexModel(Neamtu_Marian_lab2Context context)
        {
            _context = context;
        }

        public IList<Publisher> Publisher { get; set; } = new List<Publisher>();

        public PublisherIndexData PublisherData { get; set; }
            = new PublisherIndexData();

        public int PublisherID { get; set; }

        public int BookID { get; set; }

        public async Task OnGetAsync(int? id, int? bookID)
        {
            PublisherData.Publishers = await _context.Publisher
                .Include(p => p.Books)
                    .ThenInclude(b => b.Authors)
                .OrderBy(p => p.PublisherName)
                .ToListAsync();

            Publisher = PublisherData.Publishers.ToList();

            if (id != null)
            {
                PublisherID = id.Value;

                Publisher? publisher = PublisherData.Publishers
                    .SingleOrDefault(p => p.ID == id.Value);

                if (publisher != null)
                {
                    PublisherData.Books = publisher.Books
                        ?? new List<Book>();
                }
            }
        }
    }
}