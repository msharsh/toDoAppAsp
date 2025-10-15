using toDoAppAsp.Models;

namespace toDoAppAsp.Interfaces;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetCategoriesAsync();
}
