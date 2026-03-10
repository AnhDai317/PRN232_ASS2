using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using eBookStore.Models;

namespace eBookStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly eBookStoreContext _context;

        public AuthorsController(eBookStoreContext context)
        {
            _context = context;
        }

        // GET: api/Authors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Author>>> GetAuthors()
        {
            return await _context.Authors.ToListAsync();
        }

        // POST: api/Authors
        [HttpPost]
        public async Task<ActionResult<Author>> PostAuthor(Author author)
        {
            // Gán giá trị mặc định cho các trường NOT NULL
            author.phone = author.phone ?? "N/A";
            author.address = author.address ?? "";
            author.city = author.city ?? "";
            author.state = author.state ?? "";
            author.zip = author.zip ?? "";

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
            return Ok(author);
        }
    }
}