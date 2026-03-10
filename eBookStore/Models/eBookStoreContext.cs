using Microsoft.EntityFrameworkCore;

namespace eBookStore.Models
{
    public class eBookStoreContext : DbContext
    {
        public eBookStoreContext(DbContextOptions<eBookStoreContext> options) : base(options) { }

        // Đăng ký các DbSet tương ứng với các bảng trong Database
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Cấu hình Khóa chính kép (Composite Primary Key) cho bảng BookAuthor
            modelBuilder.Entity<BookAuthor>()
                .HasKey(ba => new { ba.author_id, ba.book_id });

            // 2. Cấu hình rõ ràng mối quan hệ n-n (Optional nhưng rất khuyên dùng để tránh lỗi mapping)
            modelBuilder.Entity<BookAuthor>()
                .HasOne(ba => ba.Author)
                .WithMany(a => a.BookAuthors)
                .HasForeignKey(ba => ba.author_id);

            modelBuilder.Entity<BookAuthor>()
                .HasOne(ba => ba.Book)
                .WithMany(b => b.BookAuthors)
                .HasForeignKey(ba => ba.book_id);

            base.OnModelCreating(modelBuilder);
        }
    }
}