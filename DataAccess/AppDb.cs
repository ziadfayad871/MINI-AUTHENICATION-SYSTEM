using Microsoft.EntityFrameworkCore;
using MINI_AUTHENICATION_SYSTEM.Models; // Only keep this if Category is defined here.
using System.Linq;

namespace DataAccess
{
    public class AppDb : DbContext
    {
      
            public AppDb(DbContextOptions<AppDb> options) : base(options)
            {}
            public DbSet<Category> Categories_1 { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Seed data for Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "ahmed",Last_Name = "hady", PasswordHash = "1475" },
                new Category { Id = 2, Name = "ziad", Last_Name = "youssef", PasswordHash = "1547" },
                new Category { Id = 3, Name = "hamada", Last_Name = "hamdy", PasswordHash = "1477" }
            );






        }
    }
}
