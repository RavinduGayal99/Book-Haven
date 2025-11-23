using BookHaven.DAL.Models;
using System.Data.Entity;

namespace BookHaven.DAL
{
    public class BookHavenContext : DbContext
    {
        public BookHavenContext() : base("name=BookHavenDB") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Discount> Discounts { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }
        public DbSet<Supplier> Suppliers { get; set; } // ADD THIS LINE
    }
}