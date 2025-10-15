using toDoAppAsp.Interfaces;
using toDoAppAsp.Models;

namespace toDoAppAsp.Services;

public class CategoryService(ICategoryRepository repository) : ICategoryService
{
    public async Task<IEnumerable<Category>> GetCategoriesAsync() => await repository.GetCategoriesAsync();
}
