using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace YourNamespace.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // Unregistered, Registered, Moderator
    }

    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }

    public class Product
    {
       

        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }
        public int ViewCount { get; set; }
       
    }

    public class Order
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }

    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        
        public virtual Order Order { get; set; }
        public virtual Product Product { get; set; }
    }

    public class ProductDBContext : DbContext
    {
        public ProductDBContext(DbContextOptions<ProductDBContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; } // Add this line

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; } // Add this line
        public DbSet<Order> Orders { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed data for Category table
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "auto" },
                new Category { CategoryId = 2, CategoryName = "imbracaminte" },
                new Category { CategoryId = 3, CategoryName = "haine" }
            );
        }
    }


}
