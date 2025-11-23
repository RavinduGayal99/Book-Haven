using BookHaven.DAL;
using BookHaven.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookHaven.BLL.Services
{
    public class SaleService
    {
        public List<Discount> GetActiveDiscounts()
        {
            using (var context = new BookHavenContext())
            {
                return context.Discounts.Where(d => d.IsActive).ToList();
            }
        }

        public void ProcessSale(Sale sale)
        {
            using (var context = new BookHavenContext())
            {
                using (var transaction = context.Database.BeginTransaction())
                {
                    try
                    {
                        sale.SaleDate = DateTime.Now;
                        sale.SubTotal = sale.SaleItems.Sum(item => item.Quantity * item.PriceAtTimeOfSale);
                        decimal discountAmount = 0;
                        if (sale.DiscountID.HasValue)
                        {
                            var discount = context.Discounts.Find(sale.DiscountID.Value);
                            if (discount != null)
                            {
                                discountAmount = sale.SubTotal * (discount.Percentage / 100);
                            }
                        }
                        sale.FinalTotal = sale.SubTotal - discountAmount;

                        context.Sales.Add(sale);

                        foreach (var item in sale.SaleItems)
                        {
                            var book = context.Books.Find(item.BookID);
                            if (book == null || book.StockQuantity < item.Quantity)
                            {
                                throw new Exception($"Not enough stock for '{book?.Title ?? "Unknown Book"}'.");
                            }
                            book.StockQuantity -= item.Quantity;
                        }

                        context.SaveChanges();
                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}