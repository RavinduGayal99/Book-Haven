using BookHaven.DAL;
using BookHaven.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace BookHaven.BLL.Services
{
    public class SupplierService
    {
        public List<Supplier> GetAllSuppliers()
        {
            using (var context = new BookHavenContext())
            {
                return context.Suppliers.ToList();
            }
        }

        public void AddSupplier(Supplier supplier)
        {
            using (var context = new BookHavenContext())
            {
                context.Suppliers.Add(supplier);
                context.SaveChanges();
            }
        }

        public void UpdateSupplier(Supplier supplier)
        {
            using (var context = new BookHavenContext())
            {
                context.Entry(supplier).State = System.Data.Entity.EntityState.Modified;
                context.SaveChanges();
            }
        }

        public void DeleteSupplier(int supplierId)
        {
            using (var context = new BookHavenContext())
            {
                // Note: In a real app, you'd check for dependencies (e.g., Purchase Orders) before deleting.
                var supplier = context.Suppliers.Find(supplierId);
                if (supplier != null)
                {
                    context.Suppliers.Remove(supplier);
                    context.SaveChanges();
                }
            }
        }
    }
}