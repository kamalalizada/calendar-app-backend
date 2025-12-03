using Business.Abstract;
using DataAccess.Abstract;
using Entity.Concrete;

namespace Business.Concrete
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryDal _categoryDal;

        public CategoryService(ICategoryDal categoryDal)
        {
            _categoryDal = categoryDal;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _categoryDal.GetAllAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _categoryDal.GetByIdAsync(id);
        }

        public async Task AddAsync(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
                throw new ArgumentException("Category name cannot be empty.");

            await _categoryDal.AddAsync(category);
        }

        public async Task UpdateAsync(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
                throw new ArgumentException("Category name cannot be empty.");

            var existing = await _categoryDal.GetByIdAsync(category.Id)
                           ?? throw new KeyNotFoundException($"Category with id {category.Id} not found.");

            existing.Name = category.Name;
            existing.Type = category.Type;

            await _categoryDal.UpdateAsync(existing);
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _categoryDal.GetByIdAsync(id)
                           ?? throw new KeyNotFoundException($"Category with id {id} not found.");

            await _categoryDal.DeleteAsync(category);
        }
    }
}
