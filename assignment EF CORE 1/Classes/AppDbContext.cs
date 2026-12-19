using Microsoft.EntityFrameworkCore;

namespace assignment_EF_CORE_1.Classes
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=EFCoreG01;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}