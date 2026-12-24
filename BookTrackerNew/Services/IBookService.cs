
using BookTracker.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookTrackerNew.Services
{
    public interface IBookService
    {
        Task<List<Book>> GetAllAsync();

        Task<Book?> GetByIdAsync(int id);

        Task AddAsync(Book book);

        Task UpdateAsync(Book book);

        Task DeleteAsync(int id);
    }
}
