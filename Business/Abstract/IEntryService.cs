using Entity.Concrete;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IEntryService
    {
        Task<List<Entry>> GetAllAsync();
        Task<Entry> GetByIdAsync(int id);
        Task AddAsync(Entry entry);
        Task UpdateAsync(Entry entry);
        Task DeleteAsync(int id);
        Task<List<Entry>> GetByMonthAsync(int year, int month);
    }
}
