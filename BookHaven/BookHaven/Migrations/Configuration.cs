namespace BookHaven.Migrations
{
    using BookHaven.DAL.Models;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<BookHaven.DAL.BookHavenContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true; // Enable automatic migrations
            AutomaticMigrationDataLossAllowed = true; // Use with caution in production
        }

        protected override void Seed(BookHaven.DAL.BookHavenContext context)
        {
            // This method will be called after migrating to the latest version.
            // Use the AddOrUpdate helper extension method to avoid creating duplicate data.

            // Seed Roles
            context.Roles.AddOrUpdate(r => r.RoleName,
                new Role { RoleName = "Admin" },
                new Role { RoleName = "Sales Clerk" }
            );
            context.SaveChanges(); // Save to get RoleIDs

            var adminRole = context.Roles.Single(r => r.RoleName == "Admin");
            var clerkRole = context.Roles.Single(r => r.RoleName == "Sales Clerk");

            context.Users.AddOrUpdate(u => u.Username,
                new User { Username = "admin", Password = "password123", RoleID = adminRole.RoleID },
                new User { Username = "clerk", Password = "password123", RoleID = clerkRole.RoleID }
            );

            // Seed Roles
            context.Roles.AddOrUpdate(r => r.RoleName,
                new Role { RoleName = "Admin" },
                new Role { RoleName = "Sales Clerk" }
            );
            context.SaveChanges();

            // Seed Customers
            context.Customers.AddOrUpdate(c => c.Name,
                new Customer { Name = "John Doe", ContactInfo = "john.doe@email.com" },
                new Customer { Name = "Jane Smith", ContactInfo = "555-1234" }
            );

            // Seed Discounts
            context.Discounts.AddOrUpdate(d => d.DiscountName,
                new Discount { DiscountName = "No Discount", Percentage = 0.00m, IsActive = true },
                new Discount { DiscountName = "Staff Discount", Percentage = 10.00m, IsActive = true },
                new Discount { DiscountName = "Holiday Sale", Percentage = 15.00m, IsActive = false }
            );
        }
    }
}