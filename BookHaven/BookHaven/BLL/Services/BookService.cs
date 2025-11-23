using BookHaven.DAL;
using BookHaven.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace BookHaven.BLL.Services
{
    public class BookService
    {
        public List<Book> GetAllBooks()
        {
            using (var context = new BookHavenContext()) { return context.Books.AsNoTracking().ToList(); }
        }
        public void AddBook(Book book)
        {
            using (var context = new BookHavenContext()) { context.Books.Add(book); context.SaveChanges(); }
        }
        public void UpdateBook(Book book)
        {
            using (var context = new BookHavenContext()) { context.Entry(book).State = System.Data.Entity.EntityState.Modified; context.SaveChanges(); }
        }
        public void DeleteBook(int bookId)
        {
            using (var context = new BookHavenContext())
            {
                var book = context.Books.Find(bookId);
                if (book != null) { context.Books.Remove(book); context.SaveChanges(); }
            }
        }
    }
}