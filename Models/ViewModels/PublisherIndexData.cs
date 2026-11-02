using Neamtu_Marian_lab2.Models;

namespace Neamtu_Marian_lab2.ViewModels
{
    public class PublisherIndexData
    {
        public IEnumerable<Publisher> Publishers { get; set; }
            = new List<Publisher>();

        public IEnumerable<Book> Books { get; set; }
            = new List<Book>();
    }
}