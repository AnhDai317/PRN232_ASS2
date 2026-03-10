using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using eBookStore.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eBookStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly eBookStoreContext _context;

        public BooksController(eBookStoreContext context)
        {
            _context = context;
        }

        // 1. GET: api/Books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
        {
            return await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .ToListAsync();
        }

        // 2. GET: api/Books/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBook(int id)
        {
            var book = await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .FirstOrDefaultAsync(b => b.book_id == id);

            if (book == null) return NotFound();
            return book;
        }

        // 3. GET: api/Books/Search?query=abc
        [HttpGet("Search")]
        public async Task<ActionResult<IEnumerable<Book>>> SearchBooks([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return await GetBooks();

            query = query.ToLower();

            return await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .Where(b => b.title.ToLower().Contains(query) ||
                            b.BookAuthors.Any(ba => ba.Author.email_address.ToLower().Contains(query)))
                .ToListAsync();
        }

        // 4. POST: api/Books
        [HttpPost]
        public async Task<ActionResult<Book>> PostBook([FromBody] BookCreateDTO dto)
        {
            var book = new Book
            {
                title = dto.title,
                type = dto.type,
                pub_id = dto.pub_id,
                price = dto.price,
                advance = dto.advance,
                royalty = dto.royalty,
                ytd_sales = dto.ytd_sales,
                notes = dto.notes ?? "",
                published_date = dto.published_date
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            if (dto.author_ids != null && dto.author_ids.Any())
            {
                foreach (var authorId in dto.author_ids)
                {
                    _context.BookAuthors.Add(new BookAuthor
                    {
                        book_id = book.book_id,
                        author_id = authorId,
                        author_order = 1,
                        royalty_percentage = dto.author_ids.Count > 0
                                                ? 100 / dto.author_ids.Count
                                                : 100
                    });
                }
                await _context.SaveChangesAsync();
            }

            return Ok(book);
        }

        // 5. PUT: api/Books/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(int id, [FromBody] BookCreateDTO dto)
        {
            if (id != dto.book_id) return BadRequest();

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            book.title = dto.title;
            book.type = dto.type;
            book.pub_id = dto.pub_id;
            book.price = dto.price;
            book.advance = dto.advance;
            book.royalty = dto.royalty;
            book.ytd_sales = dto.ytd_sales;
            book.notes = dto.notes ?? "";
            book.published_date = dto.published_date;

            // Xóa tác giả cũ, thêm lại tác giả mới
            var oldAuthors = _context.BookAuthors.Where(ba => ba.book_id == id);
            _context.BookAuthors.RemoveRange(oldAuthors);

            if (dto.author_ids != null && dto.author_ids.Any())
            {
                foreach (var authorId in dto.author_ids)
                {
                    _context.BookAuthors.Add(new BookAuthor
                    {
                        book_id = id,
                        author_id = authorId,
                        author_order = 1,
                        royalty_percentage = dto.author_ids.Count > 0
                                                ? 100 / dto.author_ids.Count
                                                : 100
                    });
                }
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE: api/Books/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool BookExists(int id)
        {
            return _context.Books.Any(e => e.book_id == id);
        }
    }
}