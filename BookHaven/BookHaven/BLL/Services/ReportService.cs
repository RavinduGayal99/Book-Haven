using BookHaven.DAL;
using System.Linq;
using System;
using System.Collections.Generic;

namespace BookHaven.BLL.Services
{
    public class ReportService
    {
        public decimal GetTotalSales(DateTime start, DateTime end)
        {
            using (var context = new BookHavenContext())
            {
                return context.Sales
                    .Where(s => s.SaleDate >= start && s.SaleDate <= end)
                    .Sum(s => (decimal?)s.FinalTotal) ?? 0;
            }
        }

        public int GetTotalBooksSold(DateTime start, DateTime end)
        {
            using (var context = new BookHavenContext())
            {
                return context.SaleItems
                    .Where(si => si.Sale.SaleDate >= start && si.Sale.SaleDate <= end)
                    .Sum(si => (int?)si.Quantity) ?? 0;
            }
        }

        public object GetBestSellingBooks(DateTime start, DateTime end, int topN)
        {
            using (var context = new BookHavenContext())
            {
                return context.SaleItems
                    .Where(si => si.Sale.SaleDate >= start && si.Sale.SaleDate <= end)
                    .GroupBy(si => new { si.Book.Title, si.Book.Author })
                    .Select(g => new
                    {
                        Title = g.Key.Title,
                        Author = g.Key.Author,
                        UnitsSold = g.Sum(si => si.Quantity)
                    })
                    .OrderByDescending(b => b.UnitsSold)
                    .Take(topN)
                    .ToList();
            }
        }

        public object GetLowStockItems(int threshold)
        {
            using (var context = new BookHavenContext())
            {
                return context.Books
                    .Where(b => b.StockQuantity <= threshold)
                    .Select(b => new
                    {
                        b.Title,
                        b.ISBN,
                        b.StockQuantity
                    })
                    .OrderBy(b => b.StockQuantity)
                    .ToList();
            }
        }
    }
}