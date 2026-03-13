using ApiEcommerce.Data;
using ApiEcommerce.Models;
using ApiEcommerce.Repository.IRepository;

namespace ApiEcommerce.Repository;

public class CategoryRepository : ICategoryRepository
{

    private readonly ApplicationDbContext _dbContext;

    public CategoryRepository(ApplicationDbContext context)
    {
        _dbContext = context;
    }

    public bool CategoryExists(int id)
    {
        return _dbContext.Categories.Any(category => category.Id == id);
    }

    public bool CategoryExists(string name)
    {
        return _dbContext.Categories.Any(category => category.Name.ToLower().Trim() == name.ToLower().Trim());
    }

    public bool CreateCategory(Category category)
    {
        category.CreationDate = DateTime.Now;
        _dbContext.Categories.Add(category);
        return Save();
    }

    public bool DeleteCategory(Category category)
    {
        _dbContext.Categories.Remove(category);
        return Save();
    }

    public ICollection<Category> GetCategories()
    {
        return _dbContext.Categories.OrderBy(category => category.Name).ToList();
    }

    public Category? GetCategory(int id)
    {
        return _dbContext.Categories.FirstOrDefault(category => category.Id == id);
    }

    public bool Save()
    {
        return _dbContext.SaveChanges() >= 0 ? true : false;
    }

    public bool UpdateCategory(Category category)
    {
        category.CreationDate = DateTime.Now;
        _dbContext.Categories.Update(category);
        return Save();
    }
}
