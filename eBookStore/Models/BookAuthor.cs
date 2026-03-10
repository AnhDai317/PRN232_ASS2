using System.ComponentModel.DataAnnotations.Schema;

namespace eBookStore.Models
{
    public class BookAuthor
    {
        public int author_id { get; set; }
        [ForeignKey("author_id")]
        public virtual Author Author { get; set; }

        public int book_id { get; set; }
        [ForeignKey("book_id")]
        public virtual Book Book { get; set; }

        public int author_order { get; set; }

        public int royalty_percentage { get; set; }
    }
}