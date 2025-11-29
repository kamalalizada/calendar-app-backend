using DataAccess.Abstract;
using DataAccess.Concrete;
using Entity.Concrete;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DataAccess.Concrete.Ef
{
    public class EntryRepository : IEntryRepository
    {
        private readonly AppDbContext _context;

        public EntryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Entry>> GetAllWithCategoriesAsync()
        {
            return await _context.Entries
                .Include(e => e.EntryCategories)
                    .ThenInclude(ec => ec.Category)
                .ToListAsync();
        }

        public async Task<Entry> GetWithCategoriesByIdAsync(int id)
        {
            return await _context.Entries
                .Include(e => e.EntryCategories)
                    .ThenInclude(ec => ec.Category)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task AddAsync(Entry entry)
        {
            _context.Entries.Add(entry);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Entry entry)
        {
            _context.Entries.Update(entry);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entry = await _context.Entries.FindAsync(id);
            if (entry != null)
            {
                _context.Entries.Remove(entry);
                await _context.SaveChangesAsync();
            }
        }
    }
}
