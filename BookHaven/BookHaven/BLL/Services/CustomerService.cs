using BookHaven.DAL;
using BookHaven.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookHaven.BLL.Services
{
    public class CustomerService
    {
        public List<Customer> GetAllCustomers()
        {
            using (var context = new BookHavenContext())
            {
                return context.Customers.ToList();
            }
        }

        public void AddCustomer(Customer customer)
        {
            using (var context = new BookHavenContext())
            {
                context.Customers.Add(customer);
                context.SaveChanges();
            }
        }

        public void UpdateCustomer(Customer customer)
        {
            using (var context = new BookHavenContext())
            {
                context.Entry(customer).State = System.Data.Entity.EntityState.Modified;
                context.SaveChanges();
            }
        }

        public void DeleteCustomer(int customerId)
        {
            using (var context = new BookHavenContext())
            {
                // In a real app, you'd check for dependencies (e.g., existing Sales) before deleting.
                // For this project, a direct delete is acceptable.
                var customer = context.Customers.Find(customerId);
                if (customer != null)
                {
                    context.Customers.Remove(customer);
                    context.SaveChanges();
                }
            }
        }
    }
}