using BookManagementApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace BookManagementApplication.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Book> Books { get; set; }
    }
}
