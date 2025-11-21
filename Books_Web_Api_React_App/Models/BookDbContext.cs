using Microsoft.EntityFrameworkCore;
namespace Books_Web_Api_React_App.Models
{
    public class BookDbContext:DbContext
    {
        public BookDbContext(DbContextOptions<BookDbContext> options) : base(options) { }
        public DbSet<Book> Books { get; set; }
    }
}
