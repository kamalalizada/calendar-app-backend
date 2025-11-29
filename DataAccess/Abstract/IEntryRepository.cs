using Entity.Concrete;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public interface IEntryRepository
    {
        Task<List<Entry>> GetAllWithCategoriesAsync();
        Task<Entry> GetWithCategoriesByIdAsync(int id);
        Task AddAsync(Entry entry);
        Task UpdateAsync(Entry entry);
        Task DeleteAsync(int id);
    }
}
