using Microsoft.EntityFrameworkCore;

namespace WebApplication2.Models
{
    public class BloggerDbContext : DbContext
    {

        public BloggerDbContext()
        {

        }

        public BloggerDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Blogger> Bloggers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySQL("server = localhost; database = blogger; user = root; password = ; SslMode = None");
        }

    }
}
