using Business.Abstract;
using DataAccess.Abstract;
using Entity.Concrete;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class EntryService : IEntryService
    {
        private readonly IEntryRepository _repository;

        public EntryService(IEntryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Entry>> GetAllAsync()
        {
            return await _repository.GetAllWithCategoriesAsync();
        }

        public async Task<Entry> GetByIdAsync(int id)
        {
            return await _repository.GetWithCategoriesByIdAsync(id);
        }

        public async Task AddAsync(Entry entry)
        {
            await _repository.AddAsync(entry);
        }

        public async Task UpdateAsync(Entry entry)
        {
            await _repository.UpdateAsync(entry);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<List<Entry>> GetByMonthAsync(int year, int month)
        {
            var all = await _repository.GetAllWithCategoriesAsync();
            return all.Where(e => e.Date.Year == year && e.Date.Month == month).ToList();
        }
    }
}
