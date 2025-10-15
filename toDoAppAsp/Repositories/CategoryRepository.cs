using Microsoft.EntityFrameworkCore;
using toDoAppAsp.Data;
using toDoAppAsp.Interfaces;
using toDoAppAsp.Models;

namespace toDoAppAsp.Repositories;

public class CategoryRepository(ToDoAppDbContext dbContext) : ICategoryRepository
{
    public async Task<IEnumerable<Category>> GetCategoriesAsync() => await dbContext.Categories.ToListAsync();
}
