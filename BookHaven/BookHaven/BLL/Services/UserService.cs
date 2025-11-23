using BookHaven.DAL;
using BookHaven.DAL.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace BookHaven.BLL.Services
{
    public class UserService
    {
        // Login validation (plain text version)
        public User ValidateUser(string username, string password)
        {
            using (var context = new BookHavenContext())
            {
                var user = context.Users.Include(u => u.Role)
                                  .SingleOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

                if (user != null && user.Password == password)
                {
                    return user;
                }
                return null;
            }
        }

        // --- CRUD Methods for User Management ---

        public List<User> GetAllUsers()
        {
            using (var context = new BookHavenContext())
            {
                // Eagerly load the Role navigation property
                return context.Users.Include(u => u.Role).ToList();
            }
        }

        public List<Role> GetAllRoles()
        {
            using (var context = new BookHavenContext())
            {
                return context.Roles.ToList();
            }
        }

        public void AddUser(User user)
        {
            using (var context = new BookHavenContext())
            {
                context.Users.Add(user);
                context.SaveChanges();
            }
        }

        public void UpdateUser(User user)
        {
            using (var context = new BookHavenContext())
            {
                var existingUser = context.Users.Find(user.UserID);
                if (existingUser != null)
                {
                    existingUser.Username = user.Username;
                    existingUser.RoleID = user.RoleID;
                    // Only update password if a new one is provided
                    if (!string.IsNullOrWhiteSpace(user.Password))
                    {
                        existingUser.Password = user.Password;
                    }
                    context.SaveChanges();
                }
            }
        }

        public void DeleteUser(int userId)
        {
            using (var context = new BookHavenContext())
            {
                var user = context.Users.Find(userId);
                if (user != null)
                {
                    // Prevent deleting the last admin user
                    if (user.Role.RoleName == "Admin" && context.Users.Count(u => u.Role.RoleName == "Admin") <= 1)
                    {
                        throw new Exception("Cannot delete the last administrator.");
                    }
                    context.Users.Remove(user);
                    context.SaveChanges();
                }
            }
        }
    }
}