using System.Collections.Generic;
using BookLibrary.Core.Models;

namespace BookLibrary.Core.Repositories
{
    public interface IBookRepository : IRepository<Book>
    {
        IEnumerable<Book> GetBooksByTitle(string titleFragment);
    }
}