using toDoAppAsp.Models;

namespace toDoAppAsp.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<Category>> GetCategoriesAsync();
}
