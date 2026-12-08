using Microsoft.EntityFrameworkCore;
using WebAPI2.Entities;

namespace WebAPI2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        protected ApplicationDbContext()
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Person>(entity =>
            {
                entity.HasData(new Person { Id = 1, Name = "Felipe" }, new Person { Id = 2, Name = "Claudia" });
            });
        }

        public DbSet<Person> People { get; set; }
    }
}
