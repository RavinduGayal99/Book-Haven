using BookHaven.DAL;
using BookHaven.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace BookHaven.BLL.Services
{
    public class DiscountService
    {
        public List<Discount> GetAllDiscounts()
        {
            using (var context = new BookHavenContext())
            {
                return context.Discounts.ToList();
            }
        }

        public void AddDiscount(Discount discount)
        {
            using (var context = new BookHavenContext())
            {
                context.Discounts.Add(discount);
                context.SaveChanges();
            }
        }

        public void UpdateDiscount(Discount discount)
        {
            using (var context = new BookHavenContext())
            {
                context.Entry(discount).State = System.Data.Entity.EntityState.Modified;
                context.SaveChanges();
            }
        }

        public void DeleteDiscount(int discountId)
        {
            using (var context = new BookHavenContext())
            {
                var discount = context.Discounts.Find(discountId);
                if (discount != null)
                {
                    context.Discounts.Remove(discount);
                    context.SaveChanges();
                }
            }
        }
    }
}