using Business.Abstract;
using DataAccess.Abstract;
using Entity.Concrete;

namespace Business.Concrete;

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
        await _categoryDal.AddAsync(category);
    }

    public async Task UpdateAsync(Category category)
    {
        await _categoryDal.UpdateAsync(category);
    }

    public async Task DeleteAsync(int id)
    {
        var category = await _categoryDal.GetByIdAsync(id);
        if (category != null)
        {
            await _categoryDal.DeleteAsync(category);
        }
    }

}
