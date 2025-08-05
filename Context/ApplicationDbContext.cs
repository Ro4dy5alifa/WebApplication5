using Microsoft.EntityFrameworkCore;
using WebApplication5.Models;

namespace WebApplication5.Context
{
    public class ApplicationDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;Database=Commerce;Trusted_Connection=True;TrustServerCertificate=true");
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Electronics", Description = "Electronic Devices" },
                new Category { CategoryId = 2, CategoryName = "Books", Description = "All kinds of books" },
                new Category { CategoryId = 3, CategoryName = "Clothing", Description = "Men and Women Clothing" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = 1,
                    Title = "Smartphone",
                    Description = "Latest Android Smartphone",
                    Price = 299.99m,
                    Quantity = 10,
                    ImagePath = "/images/smartphone.jpg",
                    CategoryId = 1
                },
                new Product
                {
                    ProductId = 2,
                    Title = "Novel",
                    Description = "Bestselling Fiction Novel",
                    Price = 15.99m,
                    Quantity = 50,
                    ImagePath = "/images/novel.jpg",
                    CategoryId = 2
                },
                new Product
                {
                    ProductId = 3,
                    Title = "T-Shirt",
                    Description = "100% Cotton T-Shirt",
                    Price = 9.99m,
                    Quantity = 100,
                    ImagePath = "/images/tshirt.jpg",
                    CategoryId = 3
                }
            );
        }
    }
}
