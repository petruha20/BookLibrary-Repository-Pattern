using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using BookLibrary.Core.Models;
using BookLibrary.Core.Repositories;

namespace BookLibrary.Data.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;

        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public Book GetById(int id)
        {
            return _context.Books
                .Include(b => b.Author)
                .FirstOrDefault(b => b.Id == id);
        }

        public IEnumerable<Book> GetAll()
        {
            return _context.Books
                .Include(b => b.Author)
                .ToList();
        }

        public void Add(Book entity)
        {
            _context.Books.Add(entity);
            _context.SaveChanges();
        }

        public void Update(Book entity)
        {
            _context.Books.Update(entity);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var bookToDelete = _context.Books.FirstOrDefault(b => b.Id == id);
            if (bookToDelete != null)
            {
                _context.Books.Remove(bookToDelete);
                _context.SaveChanges();
            }
        }

        public IEnumerable<Book> GetBooksByTitle(string titleFragment)
        {
            return _context.Books
                .Include(b => b.Author)
                .Where(b => b.Title != null && b.Title.Contains(titleFragment))
                .ToList();
        }
    }
}