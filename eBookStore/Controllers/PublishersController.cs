using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using eBookStore.Models;

namespace eBookStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublishersController : ControllerBase
    {
        private readonly eBookStoreContext _context;

        public PublishersController(eBookStoreContext context)
        {
            _context = context;
        }

        // GET: api/Publishers (Dùng để đổ dữ liệu vào Dropdown)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Publisher>>> GetPublishers()
        {
            return await _context.Publishers.ToListAsync();
        }

        // POST: api/Publishers (Dùng khi ấn nút Lưu NXB trên Modal)
        [HttpPost]
        public async Task<ActionResult<Publisher>> PostPublisher(Publisher publisher)
        {
            publisher.state = publisher.state ?? "";
            _context.Publishers.Add(publisher);
            await _context.SaveChangesAsync();
            return Ok(publisher);
        }
    }
}