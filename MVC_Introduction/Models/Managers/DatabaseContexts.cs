using Microsoft.EntityFrameworkCore;
using MVC_Introduction.Models.Entities;

namespace MVC_Introduction.Models.Managers
{
    public class DatabaseContexts:DbContext
    {
        public DatabaseContexts(DbContextOptions<DatabaseContexts> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { ID = 1, CategoryName = "teknoloji"},
                new Category { ID = 2, CategoryName = "ev aletleri"},
                new Category { ID = 3, CategoryName = "egitim"}
            );
        }


    }
}
